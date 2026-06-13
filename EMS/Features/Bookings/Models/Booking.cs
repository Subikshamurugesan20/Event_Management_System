using System;

namespace EMS.Features.Bookings.Models;

public class Booking
{
    public int BookingId { get; set; }
    public int ClientId { get; set; }
    public int EventId { get; set; }
    public int VenueId { get; set; }

    public string ClientName { get; set; } = string.Empty;
    public string EventName { get; set; } = string.Empty;
    public string EventCategory { get; set; } = string.Empty;

    public DateTime BookingDate { get; set; }
    public DateTime EventDate { get; set; }

    public string VenueName { get; set; } = string.Empty;
    public int Guests { get; set; }
    public int Hours { get; set; }

    // Pricing breakdown
    public decimal HourlyRate { get; set; }
    public decimal BaseAmount { get; set; }       // HourlyRate × Hours
    public decimal GstPercentage { get; set; }    // e.g. 5
    public decimal GstAmount { get; set; }        // BaseAmount × GstPercentage/100
    public decimal GrandTotal { get; set; }       // BaseAmount + GstAmount + VenueCharges + VendorCharges

    // Legacy: kept for refund calculations
    public decimal Amount
    {
        get => GrandTotal;
        set => GrandTotal = value;
    }

    // Payment tracking
    public decimal AdvancePaid { get; set; }
    public decimal RemainingAmount { get; set; }
    public string PaymentType { get; set; } = string.Empty; // "Advance Payment" | "Full Payment"

    public string SpecialRequest { get; set; } = string.Empty;

    // Status flow: Pending Approval → Approved → Advance Payment Paid → Fully Paid → Completed | Cancelled | Rejected
    public string Status { get; set; } = "Pending Approval";

    // Payment status: Pending | Advance Paid | Fully Paid
    public string PaymentStatus { get; set; } = "Pending";

    // Charges for venue and vendors
    public decimal VenueCharges { get; set; }
    public decimal VendorCharges { get; set; }
}
