using System;
using System.Collections.Generic;
using EMS.Features.AuditLogs.Services;
using EMS.Features.Bookings.Models;
using EMS.Features.Payments.Models;
using EMS.Features.Refunds.Models;
using EMS.Infrastructure.Database;

namespace EMS.Features.Client.Services;

public class ClientService
{
    // ─────────────────────────────────────────────
    //  PROFILE
    // ─────────────────────────────────────────────

    public void UpdateProfile(int clientId, string email, string mobile)
    {
        for (int i = 0; i < DataStore.Clients.Count; i++)
        {
            if (DataStore.Clients[i].ClientId == clientId)
            {
                DataStore.Clients[i].Email  = email;
                DataStore.Clients[i].Mobile = mobile;
                AddLog(DataStore.Clients[i].Name, "Client Updated Profile");
                return;
            }
        }
    }

    // ─────────────────────────────────────────────
    //  BOOKING
    // ─────────────────────────────────────────────

    /// <summary>
    /// Creates a new booking with automatic pricing calculation.
    /// VenueCharges = Venue.PricePerHour × Hours are added to the grand total.
    /// Status is always "Pending Approval" – payment is not allowed until organizer approves.
    /// </summary>
    public int CreateBooking(
        int clientId,
        string eventName,
        string eventCategory,
        DateTime eventDate,
        int guests,
        int hours,
        int venueId,
        string venueName,
        decimal hourlyRate,
        decimal gstPercentage,
        string specialRequest)
    {
        string  clientName   = FindClientName(clientId);
        int     bookingId    = NextBookingId();
        decimal venueCharge  = GetVenuePricePerHour(venueId) * hours; // Venue hall cost

        decimal baseAmount   = hourlyRate * hours;                     // Event category cost
        decimal gstAmount    = Math.Round(baseAmount * gstPercentage / 100m, 2);
        decimal grandTotal   = baseAmount + gstAmount + venueCharge;   // Includes venue charges

        DataStore.Bookings.Add(new Booking
        {
            BookingId     = bookingId,
            ClientId      = clientId,
            EventId       = 0,
            VenueId       = venueId,
            ClientName    = clientName,
            EventName     = eventName,
            EventCategory = eventCategory,
            BookingDate   = DateTime.Today,
            EventDate     = eventDate,
            VenueName     = venueName,
            Guests        = guests,
            Hours         = hours,
            HourlyRate    = hourlyRate,
            GstPercentage = gstPercentage,
            BaseAmount    = baseAmount,
            GstAmount     = gstAmount,
            VenueCharges  = venueCharge,
            GrandTotal    = grandTotal,
            AdvancePaid   = 0,
            RemainingAmount = grandTotal,
            SpecialRequest  = specialRequest,
            Status        = "Pending Approval",
            PaymentStatus = "Pending"
        });

        AddLog(clientName, "Client Created Booking – Status: Pending Approval");
        return bookingId;
    }

    public void CancelBooking(int clientId, int bookingId, string reason)
    {
        for (int i = 0; i < DataStore.Bookings.Count; i++)
        {
            if (DataStore.Bookings[i].BookingId == bookingId && DataStore.Bookings[i].ClientId == clientId)
            {
                DataStore.Bookings[i].Status = "Cancelled";
                AddLog(DataStore.Bookings[i].ClientName, "Client Cancelled Booking: " + reason);
                return;
            }
        }
    }

    // ─────────────────────────────────────────────
    //  PAYMENT  (gated: only for Approved bookings)
    // ─────────────────────────────────────────────

    /// <summary>
    /// Returns an error message if payment is not allowed, or empty string if allowed.
    /// </summary>
    public string CanMakePayment(int clientId, int bookingId)
    {
        Booking? booking = FindBooking(clientId, bookingId);
        if (booking == null)           return "Booking not found.";
        if (booking.Status == "Pending Approval") return "Payment is not allowed yet. Booking is pending organizer approval.";
        if (booking.Status == "Rejected")  return "This booking was rejected. Payment not allowed.";
        if (booking.Status == "Cancelled") return "This booking is cancelled. Payment not allowed.";
        if (booking.Status == "Fully Paid" || booking.PaymentStatus == "Fully Paid") return "This booking is already fully paid.";
        if (booking.Status != "Approved" && booking.Status != "Advance Payment Paid")
            return $"Payment not allowed for bookings in '{booking.Status}' status.";
        return string.Empty;
    }

    /// <summary>
    /// Makes an advance (minimum 30%) payment. Only allowed for Approved bookings.
    /// </summary>
    public int MakeAdvancePayment(int clientId, int bookingId, string method)
    {
        Booking? booking = FindBooking(clientId, bookingId);
        if (booking == null) return 0;

        // Advance = 30% of grand total (minimum per policy)
        decimal advanceAmount = Math.Round(booking.GrandTotal * 0.30m, 2);
        int paymentId = NextPaymentId();

        DataStore.Payments.Add(new Payment
        {
            PaymentId     = paymentId,
            BookingId     = bookingId,
            ClientName    = booking.ClientName,
            EventName     = booking.EventName,
            Amount        = advanceAmount,
            Method        = method,
            TransactionId = "TXN" + paymentId.ToString("0000"),
            PaymentDate   = DateTime.Today,
            Status        = "Paid"
        });

        booking.AdvancePaid     = advanceAmount;
        booking.RemainingAmount = booking.GrandTotal - advanceAmount;
        booking.PaymentType     = "Advance Payment";
        booking.PaymentStatus   = "Advance Paid";
        booking.Status          = "Advance Payment Paid";

        AddLog(booking.ClientName, "Client Made Advance Payment (30%) – Payment ID: P" + paymentId);
        return paymentId;
    }

    /// <summary>
    /// Makes a full (100%) payment. Covers outstanding balance.
    /// </summary>
    public int MakeFullPayment(int clientId, int bookingId, string method)
    {
        Booking? booking = FindBooking(clientId, bookingId);
        if (booking == null) return 0;

        decimal payableNow = booking.RemainingAmount > 0 ? booking.RemainingAmount : booking.GrandTotal;
        int paymentId = NextPaymentId();

        DataStore.Payments.Add(new Payment
        {
            PaymentId     = paymentId,
            BookingId     = bookingId,
            ClientName    = booking.ClientName,
            EventName     = booking.EventName,
            Amount        = payableNow,
            Method        = method,
            TransactionId = "TXN" + paymentId.ToString("0000"),
            PaymentDate   = DateTime.Today,
            Status        = "Paid"
        });

        booking.AdvancePaid      = booking.GrandTotal;
        booking.RemainingAmount  = 0;
        booking.PaymentType      = "Full Payment";
        booking.PaymentStatus    = "Fully Paid";
        booking.Status           = "Fully Paid";

        AddLog(booking.ClientName, "Client Made Full Payment – Payment ID: P" + paymentId);
        return paymentId;
    }

    // ─────────────────────────────────────────────
    //  REFUND
    // ─────────────────────────────────────────────

    public int RequestRefund(int clientId, int bookingId, string reason)
    {
        Booking? booking = FindBooking(clientId, bookingId);
        if (booking == null) return 0;

        int refundId = NextRefundId();
        DataStore.Refunds.Add(new RefundRequest
        {
            RefundId     = refundId,
            BookingId    = bookingId,
            ClientName   = booking.ClientName,
            EventName    = booking.EventName,
            RefundAmount = booking.AdvancePaid > 0 ? booking.AdvancePaid / 2 : booking.GrandTotal / 2,
            Reason       = reason,
            RequestDate  = DateTime.Today,
            Status       = "Pending"
        });

        AddLog(booking.ClientName, "Client Requested Refund");
        return refundId;
    }

    // ─────────────────────────────────────────────
    //  HELPERS
    // ─────────────────────────────────────────────

    private static string FindClientName(int clientId)
    {
        for (int i = 0; i < DataStore.Clients.Count; i++)
            if (DataStore.Clients[i].ClientId == clientId) return DataStore.Clients[i].Name;
        return "Client";
    }

    private static Booking? FindBooking(int clientId, int bookingId)
    {
        for (int i = 0; i < DataStore.Bookings.Count; i++)
            if (DataStore.Bookings[i].ClientId == clientId && DataStore.Bookings[i].BookingId == bookingId)
                return DataStore.Bookings[i];
        return null;
    }

    private static int NextBookingId() { int max = 100; for (int i = 0; i < DataStore.Bookings.Count; i++) if (DataStore.Bookings[i].BookingId > max) max = DataStore.Bookings[i].BookingId; return max + 1; }
    private static int NextPaymentId() { int max = 100; for (int i = 0; i < DataStore.Payments.Count; i++) if (DataStore.Payments[i].PaymentId > max) max = DataStore.Payments[i].PaymentId; return max + 1; }
    private static int NextRefundId()  { int max = 100; for (int i = 0; i < DataStore.Refunds.Count; i++)  if (DataStore.Refunds[i].RefundId   > max) max = DataStore.Refunds[i].RefundId;  return max + 1; }

    private static decimal GetVenuePricePerHour(int venueId)
    {
        for (int i = 0; i < DataStore.Venues.Count; i++)
            if (DataStore.Venues[i].VenueId == venueId) return DataStore.Venues[i].PricePerHour;
        return 0m;
    }

    private static void AddLog(string user, string action)
        => DataStore.AuditLogs.Add(new AuditLogEntry { LogId = DataStore.AuditLogs.Count + 1, User = user, Action = action, DateTime = DateTime.Now });
}
