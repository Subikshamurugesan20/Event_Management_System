using System;
using System.Collections.Generic;
using EMS.Features.Bookings.Models;
using EMS.Features.Client.DTOs;
using EMS.Features.Client.Repositories;
using EMS.Features.Client.Services;
using EMS.Features.Venues.Models;
using EMS.Infrastructure.Database;
using EMS.Shared.Common;
using EMS.Shared.Helpers;
using EMS.Utilities;
using Spectre.Console;

namespace EMS.Features.Client.UI;

public class ClientDashboard
{
    private readonly ClientService _service = new ClientService();
    private readonly int    _clientId;
    private readonly string _username;

    // ─── note shown before every input ────────────────────────────────────────
    private static void ShowInputNote()
        => AnsiConsole.MarkupLine("[grey]NOTE: Enter [bold]0[/] at any time to return to the previous menu.[/]\n");

    public ClientDashboard(int clientId, string username)
    {
        _clientId = clientId;
        _username = username;
    }

    public void Show()
    {
        bool logout = false;
        while (!logout)
        {
            ConsoleScreen.Header("CLIENT DASHBOARD");

            // Welcome banner
            AnsiConsole.Write(new Panel($"[bold yellow]Welcome, {Markup.Escape(_username)}![/]")
            {
                Border = BoxBorder.Rounded,
                Padding = new Padding(2, 0)
            });
            AnsiConsole.WriteLine();

            DashboardStats();

            string choice = ConsoleScreen.Menu(
                $"Client Menu – {_username}",
                new[] { "1. Manage Profile", "2. Book An Event", "3. My Bookings", "4. Make a Payment", "5. Request Refund", "6. Event History", "0. Logout" });

            switch (choice)
            {
                case "1": ProfileManagement(); break;
                case "2": EventBooking();      break;
                case "3": MyBookings();        break;
                case "4": PaymentManagement(); break;
                case "5": RefundManagement();  break;
                case "6": EventHistory();      break;
                case "0": logout = ConsoleScreen.Confirm("Are You Sure To Logout?"); break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void DashboardStats()
    {
        int bookings = 0, payments = 0, refunds = 0;
        string clientName = FindClientName();
        for (int i = 0; i < DataStore.Bookings.Count; i++) if (DataStore.Bookings[i].ClientId == _clientId) bookings++;
        for (int i = 0; i < DataStore.Payments.Count; i++) if (DataStore.Payments[i].ClientName == clientName) payments++;
        for (int i = 0; i < DataStore.Refunds.Count;  i++) if (DataStore.Refunds[i].ClientName  == clientName) refunds++;
        ConsoleScreen.Table("CLIENT DASHBOARD SUMMARY",
            new[] { "Username", "My Bookings", "My Payments", "My Refund Requests" },
            new List<string[]> { new[] { _username, bookings.ToString(), payments.ToString(), refunds.ToString() } });
    }

    // ─────────────────────────────────────────────
    //  PROFILE MANAGEMENT
    // ─────────────────────────────────────────────

    private void ProfileManagement()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("PROFILE MANAGEMENT");
            string choice = ConsoleScreen.Menu("Manage Profile", new[] { "1. View Profile", "2. Edit Profile", "0. Back" });
            switch (choice)
            {
                case "1": ViewProfile(); break;
                case "2": EditProfile(); break;
                case "0": back = true;   break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void ViewProfile()
    {
        ConsoleScreen.Header("VIEW PROFILE");
        ClientProfile? client = GetClientProfile();
        if (client != null)
        {
            ConsoleScreen.Table("CLIENT PROFILE",
                new[] { "Client ID", "Name", "Company", "Email", "Mobile", "Username", "City" },
                new List<string[]> { new[] { client.ClientId.ToString(), client.Name, client.CompanyName, client.Email, client.Mobile, client.Username, client.City } });
        }
        else ConsoleScreen.Error("Profile not found.");
        ConsoleScreen.Pause();
    }

    private void EditProfile()
    {
        try
        {
            ConsoleScreen.Header("EDIT PROFILE");
            ClientProfile? client = GetClientProfile();
            if (client == null) { ConsoleScreen.Error("Profile not found."); ConsoleScreen.Pause(); return; }

            ShowInputNote();
            AnsiConsole.Write(new Panel(
                $"[bold cyan]Username      :[/] {Markup.Escape(client.Username)}\n" +
                $"[bold cyan]Company Name  :[/] {Markup.Escape(client.CompanyName)}\n\n" +
                $"[grey]Current Email    : {Markup.Escape(client.Email)}[/]\n" +
                $"[grey]Current Phone No : {Markup.Escape(client.Mobile)}[/]")
            { Header = new PanelHeader("[yellow]EDIT PROFILE[/]"), Border = BoxBorder.Rounded });

            string email  = ConsoleScreen.ReadEmail("Enter New Email");
            string mobile = ConsoleScreen.ReadMobile("Enter New Phone No");

            ConsoleScreen.Table("CONFIRM UPDATE",
                new[] { "Field", "New Value" },
                new List<string[]> { new[] { "New Email", email }, new[] { "New Phone No", mobile } });

            if (ConsoleScreen.Confirm("Are you sure you want to update your profile?"))
            {
                _service.UpdateProfile(_clientId, email, mobile);
                ConsoleScreen.Success("Profile Updated Successfully.");
            }
            else ConsoleScreen.Warning("Profile Update Cancelled.\nNo changes were made.");
            ConsoleScreen.Pause();
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    // ─────────────────────────────────────────────
    //  EVENT BOOKING
    // ─────────────────────────────────────────────

    private void EventBooking()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("EVENT BOOKING");
            string choice = ConsoleScreen.Menu("EVENT BOOKING", new[] { "1. View Event Types", "2. Create New Booking", "0. Back" });
            switch (choice)
            {
                case "1": TableEventTypes(true); break;
                case "2": CreateBooking(); break;
                case "0": back = true; break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void CreateBooking()
    {
        try
        {
            ShowBookingPolicy();
            if (!ConsoleScreen.Confirm("Do you accept the Booking Policy?"))
            {
                ConsoleScreen.Warning("Booking Cancelled By User."); ConsoleScreen.Pause(); return;
            }

            ShowInputNote();

            // ── collect inputs ─────────────────────────────────────────────
            string  eventCategory = "";
            string  eventName     = "";
            DateTime eventDate    = DateTime.Today;
            int     guests        = 0;
            int     hours         = 0;
            int     venueId       = 0;
            string  venueName     = "";
            string  specialRequest = "";
            decimal hourlyRate    = 0;
            decimal gstPct        = 5;
            decimal venuePricePerHour = 0;
            bool collected = false;

            while (true)
            {
                if (!collected)
                {
                    // 1. Event Type selection
                    TableEventTypes(false);
                    AnsiConsole.MarkupLine("[grey]Enter Event Category ID (e.g. 1, 2...) or 0 to go back[/]");
                    string catInput = ConsoleScreen.ReadRequired("Select Event Category ID", "1");
                    bool catFound = false;
                    for (int i = 0; i < DataStore.EventCategories.Count; i++)
                    {
                        if (DataStore.EventCategories[i].EventCategoryId.ToString() == catInput)
                        {
                            eventCategory = DataStore.EventCategories[i].EventType;
                            hourlyRate    = DataStore.EventCategories[i].HourlyPrice;
                            gstPct        = DataStore.EventCategories[i].GstPercentage;
                            catFound      = true;
                            break;
                        }
                    }
                    if (!catFound) { ConsoleScreen.Error("Invalid Event Category ID."); ConsoleScreen.Pause(); continue; }

                    // 2. Event Name
                    eventName = ConsoleScreen.ReadRequired("Event Name", "Annual AI Summit 2026");

                    // 3. Event Date
                    eventDate = ConsoleScreen.ReadDate("Event Date (dd/MM/yyyy)");

                    // 4. Number of Hours (min 1)
                    while (true)
                    {
                        ShowInputNote();
                        hours = ConsoleScreen.ReadInt("Number of Hours (min 1)");
                        if (hours >= 1) break;
                        ConsoleScreen.Error("Minimum 1 hour required.");
                    }

                    // 5. Expected Guests (min 15)
                    while (true)
                    {
                        ShowInputNote();
                        guests = ConsoleScreen.ReadInt("Expected Guests (min 15)");
                        if (guests >= 15) break;
                        ConsoleScreen.Error("Minimum 15 guests required.");
                    }

                    // 6. Venue selection (only Available venues)
                    TableAvailableVenues();
                    AnsiConsole.MarkupLine("[grey]Enter Venue ID from the list above (or 0 to go back)[/]");
                    string venueInput = ConsoleScreen.ReadRequired("Select Venue ID", "101");
                    bool venueFound = false;
                    for (int i = 0; i < DataStore.Venues.Count; i++)
                    {
                        if (DataStore.Venues[i].VenueId.ToString() == venueInput && DataStore.Venues[i].BookingStatus == "Available")
                        {
                            venueId           = DataStore.Venues[i].VenueId;
                            venueName         = DataStore.Venues[i].VenueName;
                            venuePricePerHour = DataStore.Venues[i].PricePerHour;
                            venueFound        = true;
                            break;
                        }
                    }
                    if (!venueFound) { ConsoleScreen.Error("Invalid or unavailable Venue ID."); ConsoleScreen.Pause(); continue; }

                    // 7. Special Request (optional)
                    string srChoice = ConsoleScreen.Menu(
                        "Special Request (Optional – enter 0 to skip)",
                        new[] { "1. Catering", "2. Projector", "3. Decoration", "4. Photography", "5. Sound System", "6. Other", "0. Skip" });
                    specialRequest = srChoice switch
                    {
                        "1" => "Catering",
                        "2" => "Projector",
                        "3" => "Decoration",
                        "4" => "Photography",
                        "5" => "Sound System",
                        "6" => ConsoleScreen.ReadRequired("Describe your special request", "LED Wall"),
                        _   => "None"
                    };

                    collected = true;
                }

                // ── Auto-calculate pricing (matches ClientService.CreateBooking logic) ─────
                decimal baseAmount   = hourlyRate * hours;
                decimal gstAmount    = Math.Round(baseAmount * gstPct / 100m, 2);
                decimal venueCharges = venuePricePerHour * hours;
                decimal grandTotal   = baseAmount + gstAmount + venueCharges;
                decimal advance30    = Math.Round(grandTotal * 0.30m, 2);

                // ── Booking Preview ────────────────────────────────────────────────────────
                AnsiConsole.Clear();
                ConsoleScreen.Header("BOOKING PREVIEW");
                AnsiConsole.Write(new Panel(
                    $"[bold cyan]Client Name       :[/] {Markup.Escape(FindClientName())}\n" +
                    $"[bold cyan]Event Name        :[/] {Markup.Escape(eventName)}\n" +
                    $"[bold cyan]Event Category    :[/] {Markup.Escape(eventCategory)}\n" +
                    $"[bold cyan]Event Date        :[/] {eventDate:dd/MM/yyyy}\n" +
                    $"[bold cyan]Venue             :[/] {Markup.Escape(venueName)}\n" +
                    $"[bold cyan]Expected Guests   :[/] {guests}\n" +
                    $"[bold cyan]Number of Hours   :[/] {hours}\n" +
                    $"[bold cyan]Special Request   :[/] {Markup.Escape(specialRequest)}\n" +
                    $"[bold yellow]─────────────── PRICING ───────────────[/]\n" +
                    $"[bold cyan]Hourly Rate       :[/] {FormattingHelper.Currency(hourlyRate)} / hr\n" +
                    $"[bold cyan]Base Amount       :[/] {FormattingHelper.Currency(baseAmount)}  ({FormattingHelper.Currency(hourlyRate)} × {hours} hrs)\n" +
                    $"[bold cyan]GST ({gstPct}%)        :[/] {FormattingHelper.Currency(gstAmount)}\n" +
                    $"[bold cyan]Venue Charges     :[/] {FormattingHelper.Currency(venueCharges)}  ({FormattingHelper.Currency(venuePricePerHour)} × {hours} hrs)\n" +
                    $"[bold green]Grand Total       :[/] {FormattingHelper.Currency(grandTotal)}\n" +
                    $"[bold yellow]───────────────────────────────────────[/]\n" +
                    $"[bold magenta]Min Advance (30%) :[/] {FormattingHelper.Currency(advance30)}\n" +
                    $"[grey]Status after booking: Pending Organizer Approval[/]"
                ) { Header = new PanelHeader("[yellow]Booking Details[/]"), Border = BoxBorder.Rounded });

                string previewChoice = ConsoleScreen.Menu(
                    "Booking Preview Options",
                    new[] { "1. Confirm Booking", "2. Edit Details", "0. Cancel" });

                if (previewChoice == "1")
                {
                    int id = _service.CreateBooking(_clientId, eventName, eventCategory, eventDate, guests, hours, venueId, venueName, hourlyRate, gstPct, specialRequest);
                    ConsoleScreen.Success(
                        $"Booking Created Successfully!\n" +
                        $"Booking ID        : B{id}\n" +
                        $"Status            : Pending Organizer Approval\n" +
                        $"Grand Total       : {FormattingHelper.Currency(grandTotal)}\n" +
                        $"Min Advance (30%) : {FormattingHelper.Currency(advance30)}\n" +
                        $"Payment will be enabled after Organizer approves your booking.");
                    ConsoleScreen.Pause();
                    return;
                }
                else if (previewChoice == "2") { collected = false; }
                else if (previewChoice == "0") { ConsoleScreen.Warning("Booking Cancelled."); ConsoleScreen.Pause(); return; }
                else { ConsoleScreen.Error("Invalid Choice."); ConsoleScreen.Pause(); }
            }
        }
        catch (GoBackException) { ConsoleScreen.Warning("Booking Cancelled."); ConsoleScreen.Pause(); }
    }

    // ─────────────────────────────────────────────
    //  MY BOOKINGS
    // ─────────────────────────────────────────────

    private void MyBookings()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("MY BOOKINGS");
            string choice = ConsoleScreen.Menu("MY BOOKINGS", new[] { "1. View All Bookings", "2. Cancel Booking", "3. View Booking History", "0. Back" });
            switch (choice)
            {
                case "1": ConsoleScreen.Header("VIEW ALL BOOKINGS"); TableBookings("VIEW ALL BOOKINGS", string.Empty); break;
                case "2": CancelBooking(); break;
                case "3": ConsoleScreen.Header("BOOKING HISTORY"); TableBookings("BOOKING HISTORY", string.Empty); break;
                case "0": back = true; break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void CancelBooking()
    {
        try
        {
            ShowCancellationPolicy();
            if (!ConsoleScreen.Confirm("Do you accept the Cancellation Policy?"))
            {
                ConsoleScreen.Warning("Operation Cancelled."); ConsoleScreen.Pause(); return;
            }
            ShowInputNote();
            TableBookings("MY BOOKINGS", string.Empty, false);
            int bookingId = ConsoleScreen.ReadInt("Enter Booking ID");

            bool exists = false;
            for (int i = 0; i < DataStore.Bookings.Count; i++)
                if (DataStore.Bookings[i].BookingId == bookingId && DataStore.Bookings[i].ClientId == _clientId) { exists = true; break; }

            if (!exists) { ConsoleScreen.Error("Booking ID not found."); ConsoleScreen.Pause(); return; }

            string reason = ConsoleScreen.ReadRequired("Reason for Cancellation", "Schedule Change");
            if (ConsoleScreen.Confirm("Are You Sure To Cancel Booking?"))
            {
                _service.CancelBooking(_clientId, bookingId, reason);
                ConsoleScreen.Success("Booking Cancelled Successfully.");
            }
            else ConsoleScreen.Warning("Operation Cancelled");
            ConsoleScreen.Pause();
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    // ─────────────────────────────────────────────
    //  PAYMENT MANAGEMENT
    // ─────────────────────────────────────────────

    private void PaymentManagement()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("PAYMENT MANAGEMENT");
            string choice = ConsoleScreen.Menu("PAYMENT MANAGEMENT", new[] { "1. View Payments", "2. Make Payment", "3. Payment History", "0. Back" });
            switch (choice)
            {
                case "1": ConsoleScreen.Header("VIEW PAYMENTS"); TablePayments("VIEW PAYMENTS"); break;
                case "2": MakePayment(); break;
                case "3": ConsoleScreen.Header("PAYMENT HISTORY"); TablePayments("PAYMENT HISTORY"); break;
                case "0": back = true; break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void MakePayment()
    {
        try
        {
            ShowPaymentPolicy();
            if (!ConsoleScreen.Confirm("Do you accept the Payment Policy?"))
            {
                ConsoleScreen.Warning("Payment Cancelled By User."); ConsoleScreen.Pause(); return;
            }

            ShowInputNote();

            // Show only bookings eligible for payment (Approved or Advance Payment Paid)
            List<Booking> payableBookings = new List<Booking>();
            for (int i = 0; i < DataStore.Bookings.Count; i++)
            {
                var b = DataStore.Bookings[i];
                if (b.ClientId == _clientId &&
                    (b.Status == "Approved" || b.Status == "Advance Payment Paid"))
                    payableBookings.Add(b);
            }

            if (payableBookings.Count == 0)
            {
                ConsoleScreen.Warning("No bookings are currently eligible for payment.\nPayment is only enabled after the Organizer approves your booking.");
                ConsoleScreen.Pause();
                return;
            }

            // Show payable bookings table
            List<string[]> rows = new List<string[]>();
            foreach (var b in payableBookings)
                rows.Add(new[] { "B" + b.BookingId, b.EventName, b.EventDate.ToString("dd-MM-yyyy"), b.Status, FormattingHelper.Currency(b.GrandTotal), FormattingHelper.Currency(b.AdvancePaid), FormattingHelper.Currency(b.RemainingAmount) });
            ConsoleScreen.Table("PAYABLE BOOKINGS",
                new[] { "Booking ID", "Event Name", "Event Date", "Status", "Grand Total", "Advance Paid", "Remaining" },
                rows);

            int bookingId = 0;
            string method = "";
            string payType = "";
            bool collected = false;

            while (true)
            {
                if (!collected)
                {
                    bookingId = ConsoleScreen.ReadInt("Enter Booking ID");

                    // Gate check
                    string gateError = _service.CanMakePayment(_clientId, bookingId);
                    if (!string.IsNullOrEmpty(gateError)) { ConsoleScreen.Error(gateError); ConsoleScreen.Pause(); continue; }

                    // Find booking
                    Booking? targetBooking = null;
                    for (int i = 0; i < DataStore.Bookings.Count; i++)
                        if (DataStore.Bookings[i].BookingId == bookingId && DataStore.Bookings[i].ClientId == _clientId)
                        { targetBooking = DataStore.Bookings[i]; break; }

                    if (targetBooking == null) { ConsoleScreen.Error("Booking not found."); ConsoleScreen.Pause(); continue; }

                    // Show pricing breakdown
                    decimal advance50 = Math.Round(targetBooking.GrandTotal * 0.5m, 2);
                    bool    canAdvance = targetBooking.Status == "Approved"; // can only make advance if not already done

                    AnsiConsole.Write(new Panel(
                        $"[bold cyan]Booking ID      :[/] B{targetBooking.BookingId}\n" +
                        $"[bold cyan]Event Name      :[/] {Markup.Escape(targetBooking.EventName)}\n" +
                        $"[bold cyan]Base Amount     :[/] {FormattingHelper.Currency(targetBooking.BaseAmount)}\n" +
                        $"[bold cyan]GST ({targetBooking.GstPercentage}%)      :[/] {FormattingHelper.Currency(targetBooking.GstAmount)}\n" +
                        $"[bold green]Grand Total     :[/] {FormattingHelper.Currency(targetBooking.GrandTotal)}\n" +
                        $"[bold cyan]Advance Paid    :[/] {FormattingHelper.Currency(targetBooking.AdvancePaid)}\n" +
                        $"[bold yellow]Remaining       :[/] {FormattingHelper.Currency(targetBooking.RemainingAmount)}"
                    ) { Header = new PanelHeader("[yellow]Payment Breakdown[/]"), Border = BoxBorder.Rounded });

                    // Payment type menu
                    string[] ptOptions = canAdvance
                        ? new[] { $"1. Advance Payment (50%) – {FormattingHelper.Currency(advance50)}", $"2. Full Payment (100%) – {FormattingHelper.Currency(targetBooking.GrandTotal)}", "0. Back" }
                        : new[] { $"1. Pay Remaining Balance – {FormattingHelper.Currency(targetBooking.RemainingAmount)}", "0. Back" };

                    string ptChoice = ConsoleScreen.Menu("Select Payment Type", ptOptions);
                    if (ptChoice == "0") { ConsoleScreen.Warning("Payment Cancelled."); ConsoleScreen.Pause(); return; }

                    payType = canAdvance
                        ? (ptChoice == "1" ? "Advance" : ptChoice == "2" ? "Full" : "")
                        : (ptChoice == "1" ? "Full" : "");

                    if (string.IsNullOrEmpty(payType)) { ConsoleScreen.Error("Invalid Choice."); ConsoleScreen.Pause(); continue; }

                    // Payment method
                    string mChoice = ConsoleScreen.Menu("Payment Method", new[] { "1. UPI", "2. Credit Card", "3. Net Banking", "0. Back" });
                    if (mChoice == "0") throw new GoBackException();
                    method = mChoice == "1" ? "UPI" : mChoice == "2" ? "Credit Card" : mChoice == "3" ? "Net Banking" : "";
                    if (string.IsNullOrEmpty(method)) { ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); continue; }

                    collected = true;
                }

                // ── Payment Preview ─────────────────────────────────────────
                Booking? bk = null;
                for (int i = 0; i < DataStore.Bookings.Count; i++)
                    if (DataStore.Bookings[i].BookingId == bookingId && DataStore.Bookings[i].ClientId == _clientId)
                    { bk = DataStore.Bookings[i]; break; }

                if (bk == null) { ConsoleScreen.Error("Booking not found."); return; }

                decimal payNow = payType == "Advance" ? Math.Round(bk.GrandTotal * 0.5m, 2) : bk.RemainingAmount > 0 ? bk.RemainingAmount : bk.GrandTotal;

                AnsiConsole.Clear();
                ConsoleScreen.Header("PAYMENT PREVIEW");
                AnsiConsole.Write(new Panel(
                    $"[bold cyan]Booking ID      :[/] B{bookingId}\n" +
                    $"[bold cyan]Event Name      :[/] {Markup.Escape(bk.EventName)}\n" +
                    $"[bold cyan]Payment Type    :[/] {(payType == "Advance" ? "Advance Payment (50%)" : "Full Payment (100%)")}\n" +
                    $"[bold cyan]Payment Method  :[/] {Markup.Escape(method)}\n" +
                    $"[bold cyan]Base Amount     :[/] {FormattingHelper.Currency(bk.BaseAmount)}\n" +
                    $"[bold cyan]GST Amount      :[/] {FormattingHelper.Currency(bk.GstAmount)}\n" +
                    $"[bold green]Grand Total     :[/] {FormattingHelper.Currency(bk.GrandTotal)}\n" +
                    $"[bold yellow]Amount to Pay Now:[/] {FormattingHelper.Currency(payNow)}"
                ) { Header = new PanelHeader("[yellow]Payment Details[/]"), Border = BoxBorder.Rounded });

                string pChoice = ConsoleScreen.Menu("Payment Preview Options", new[] { "1. Confirm Payment", "2. Edit Details", "0. Cancel" });

                if (pChoice == "1")
                {
                    int paymentId = payType == "Advance"
                        ? _service.MakeAdvancePayment(_clientId, bookingId, method)
                        : _service.MakeFullPayment(_clientId, bookingId, method);

                    if (paymentId == 0) ConsoleScreen.Error("Payment Failed. Please try again.");
                    else
                    {
                        string newStatus = payType == "Advance" ? "Advance Payment Paid" : "Fully Paid";
                        ConsoleScreen.Success($"Payment Successful!\nPayment ID  : P{paymentId}\nAmount Paid : {FormattingHelper.Currency(payNow)}\nBooking Status: {newStatus}");
                    }
                    ConsoleScreen.Pause();
                    return;
                }
                else if (pChoice == "2") { collected = false; }
                else { ConsoleScreen.Warning("Payment Cancelled."); ConsoleScreen.Pause(); return; }
            }
        }
        catch (GoBackException) { ConsoleScreen.Warning("Payment Cancelled."); ConsoleScreen.Pause(); }
    }

    // ─────────────────────────────────────────────
    //  REFUND MANAGEMENT
    // ─────────────────────────────────────────────

    private void RefundManagement()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("REFUND MANAGEMENT");
            string choice = ConsoleScreen.Menu("REFUND MANAGEMENT", new[] { "1. Request Refund", "2. View Refund Status", "0. Back" });
            switch (choice)
            {
                case "1": RequestRefund(); break;
                case "2": ConsoleScreen.Header("VIEW REFUND STATUS"); TableRefunds("VIEW REFUND STATUS"); break;
                case "0": back = true; break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void RequestRefund()
    {
        try
        {
            ShowRefundPolicy();
            if (!ConsoleScreen.Confirm("Do you accept the Refund Policy?"))
            {
                ConsoleScreen.Warning("Refund request cancelled."); ConsoleScreen.Pause(); return;
            }
            ShowInputNote();
            TableBookings("REFUND ELIGIBLE BOOKINGS", string.Empty, false);

            int bookingId = 0;
            string reason = "";
            bool collected = false;

            while (true)
            {
                if (!collected)
                {
                    bookingId = ConsoleScreen.ReadInt("Booking ID");
                    Booking? target = null;
                    for (int i = 0; i < DataStore.Bookings.Count; i++)
                        if (DataStore.Bookings[i].BookingId == bookingId && DataStore.Bookings[i].ClientId == _clientId)
                        { target = DataStore.Bookings[i]; break; }

                    if (target == null) { ConsoleScreen.Error("Booking ID not found or not associated with your account."); ConsoleScreen.Pause(); continue; }
                    reason    = ConsoleScreen.ReadRequired("Reason for Refund", "Event Cancelled");
                    collected = true;
                }

                Booking? booking = null;
                for (int i = 0; i < DataStore.Bookings.Count; i++)
                    if (DataStore.Bookings[i].BookingId == bookingId) booking = DataStore.Bookings[i];

                decimal refundAmount = booking != null ? (booking.AdvancePaid > 0 ? booking.AdvancePaid / 2 : booking.GrandTotal / 2) : 0;

                AnsiConsole.Clear();
                ConsoleScreen.Header("REFUND PREVIEW");
                AnsiConsole.Write(new Panel(
                    $"[bold cyan]Booking ID    :[/] B{bookingId}\n" +
                    $"[bold cyan]Client Name   :[/] {Markup.Escape(FindClientName())}\n" +
                    $"[bold cyan]Event Name    :[/] {Markup.Escape(booking?.EventName ?? "")}\n" +
                    $"[bold cyan]Grand Total   :[/] {FormattingHelper.Currency(booking?.GrandTotal ?? 0)}\n" +
                    $"[bold cyan]Refund Amount :[/] {FormattingHelper.Currency(refundAmount)}\n" +
                    $"[bold cyan]Reason        :[/] {Markup.Escape(reason)}"
                ) { Header = new PanelHeader("[yellow]Refund Details[/]"), Border = BoxBorder.Rounded });

                string pChoice = ConsoleScreen.Menu("Refund Preview Options", new[] { "1. Confirm Refund Request", "2. Edit Details", "0. Cancel" });
                if (pChoice == "1")
                {
                    int id = _service.RequestRefund(_clientId, bookingId, reason);
                    if (id == 0) ConsoleScreen.Error("Booking Not Found");
                    else ConsoleScreen.Success("Refund Request Submitted Successfully. Refund ID : R" + id);
                    ConsoleScreen.Pause();
                    return;
                }
                else if (pChoice == "2") { collected = false; }
                else { ConsoleScreen.Warning("Refund Request Cancelled."); ConsoleScreen.Pause(); return; }
            }
        }
        catch (GoBackException) { ConsoleScreen.Warning("Refund Request Cancelled."); ConsoleScreen.Pause(); }
    }

    // ─────────────────────────────────────────────
    //  EVENT HISTORY  (only THIS client's bookings)
    // ─────────────────────────────────────────────

    private void EventHistory()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("MY EVENT HISTORY");
            string choice = ConsoleScreen.Menu("MY EVENT HISTORY", new[] { "1. My Upcoming Events", "2. My Completed Events", "3. All My Events", "0. Back" });
            switch (choice)
            {
                case "1":
                    ConsoleScreen.Header("MY UPCOMING EVENTS");
                    TableMyEvents("MY UPCOMING EVENTS", "Upcoming");
                    ConsoleScreen.Pause();
                    break;
                case "2":
                    ConsoleScreen.Header("MY COMPLETED EVENTS");
                    TableMyEvents("MY COMPLETED EVENTS", "Completed");
                    ConsoleScreen.Pause();
                    break;
                case "3":
                    ConsoleScreen.Header("ALL MY EVENTS");
                    TableBookings("ALL MY EVENTS", string.Empty);
                    break;
                case "0": back = true; break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    // ─────────────────────────────────────────────
    //  POLICY SCREENS  (dynamic from DataStore)
    // ─────────────────────────────────────────────

    private static void ShowPolicyByType(string policyType)
    {
        var rows = new List<string[]>();
        for (int i = 0; i < DataStore.Policies.Count; i++)
        {
            var p = DataStore.Policies[i];
            if (p.PolicyType == policyType)
                rows.Add(new[] { p.RuleNumber.ToString(), p.RuleText });
        }
        if (rows.Count == 0)
            ConsoleScreen.Warning("No policy rules defined for: " + policyType);
        else
            ConsoleScreen.Table(policyType.ToUpper() + " POLICY", new[] { "No.", "Policy" }, rows);
    }

    private static void ShowRefundPolicy()       => ShowPolicyByType("Refund");
    private static void ShowPaymentPolicy()      => ShowPolicyByType("Payment");
    private static void ShowCancellationPolicy() => ShowPolicyByType("Cancellation");
    private static void ShowBookingPolicy()      => ShowPolicyByType("Booking");

    // ─────────────────────────────────────────────
    //  TABLE HELPERS
    // ─────────────────────────────────────────────

    private static void TableEventTypes(bool pause)
    {
        List<string[]> rows = new List<string[]>();
        for (int i = 0; i < DataStore.EventCategories.Count; i++)
        {
            var c = DataStore.EventCategories[i];
            rows.Add(new[] { c.EventCategoryId.ToString(), c.EventType, c.Description, FormattingHelper.Currency(c.HourlyPrice), c.GstPercentage + "%" });
        }
        ConsoleScreen.Table("AVAILABLE EVENT TYPES", new[] { "ID", "Event Type", "Description", "Hourly Price", "GST %" }, rows);
        if (pause) ConsoleScreen.Pause();
    }

    private void TableAvailableVenues()
    {
        List<string[]> rows = new List<string[]>();
        for (int i = 0; i < DataStore.Venues.Count; i++)
        {
            var v = DataStore.Venues[i];
            if (v.BookingStatus == "Available")
                rows.Add(new[] { v.VenueId.ToString(), v.VenueName, v.Capacity.ToString(), v.Location, v.BookingStatus });
        }
        if (rows.Count == 0)
            ConsoleScreen.Warning("No venues are currently available.");
        else
            ConsoleScreen.Table("AVAILABLE VENUES", new[] { "Venue ID", "Venue Name", "Capacity", "Address / Location", "Status" }, rows);
    }

    private void TableBookings(string title, string status) { TableBookings(title, status, true); }
    private void TableBookings(string title, string status, bool pause)
    {
        List<string[]> rows = new List<string[]>();
        for (int i = 0; i < DataStore.Bookings.Count; i++)
        {
            var b = DataStore.Bookings[i];
            if (b.ClientId == _clientId && (status == string.Empty || b.Status == status))
                rows.Add(new[] { "B" + b.BookingId, b.EventName, b.EventCategory, b.EventDate.ToString("dd-MM-yyyy"), b.VenueName, b.Guests.ToString(), b.Hours + " hr(s)", FormattingHelper.Currency(b.GrandTotal), b.Status, b.PaymentStatus });
        }
        if (rows.Count == 0) { ConsoleScreen.Warning("No bookings found."); if (pause) ConsoleScreen.Pause(); return; }
        if (pause)
            ConsoleScreen.PaginatedTable(title, new[] { "Booking ID", "Event Name", "Category", "Event Date", "Venue", "Guests", "Hours", "Grand Total", "Booking Status", "Payment Status" }, rows);
        else
            ConsoleScreen.Table(title, new[] { "Booking ID", "Event Name", "Category", "Event Date", "Venue", "Guests", "Hours", "Grand Total", "Booking Status", "Payment Status" }, rows);
    }

    private void TablePayments(string title)
    {
        List<string[]> rows = new List<string[]>();
        string name = FindClientName();
        for (int i = 0; i < DataStore.Payments.Count; i++)
        {
            if (DataStore.Payments[i].ClientName == name)
                rows.Add(new[] { "P" + DataStore.Payments[i].PaymentId, "B" + DataStore.Payments[i].BookingId, DataStore.Payments[i].ClientName, DataStore.Payments[i].EventName, FormattingHelper.Currency(DataStore.Payments[i].Amount), DataStore.Payments[i].PaymentDate.ToString("dd-MM-yyyy"), DataStore.Payments[i].Status });
        }
        if (rows.Count == 0) { ConsoleScreen.Warning("No payment records found."); ConsoleScreen.Pause(); return; }
        ConsoleScreen.PaginatedTable(title, new[] { "Payment ID", "Booking ID", "Client Name", "Event Name", "Amount", "Payment Date", "Payment Status" }, rows);
    }

    private void TableRefunds(string title)
    {
        List<string[]> rows = new List<string[]>();
        string name = FindClientName();
        for (int i = 0; i < DataStore.Refunds.Count; i++)
        {
            if (DataStore.Refunds[i].ClientName == name)
                rows.Add(new[] { "R" + DataStore.Refunds[i].RefundId, "B" + DataStore.Refunds[i].BookingId, DataStore.Refunds[i].ClientName, DataStore.Refunds[i].EventName, FormattingHelper.Currency(DataStore.Refunds[i].RefundAmount), DataStore.Refunds[i].Reason, DataStore.Refunds[i].RequestDate.ToString("dd-MM-yyyy"), DataStore.Refunds[i].Status });
        }
        ConsoleScreen.Table(title, new[] { "Refund ID", "Booking ID", "Client Name", "Event Name", "Refund Amount", "Reason", "Request Date", "Status" }, rows);
        ConsoleScreen.Pause();
    }

    /// <summary>Shows client's own bookings filtered by the event date (Upcoming/Completed).</summary>
    private void TableMyEvents(string title, string filter)
    {
        List<string[]> rows = new List<string[]>();
        for (int i = 0; i < DataStore.Bookings.Count; i++)
        {
            var b = DataStore.Bookings[i];
            if (b.ClientId != _clientId) continue;
            bool isUpcoming  = b.EventDate.Date >= DateTime.Today;
            bool isCompleted = b.EventDate.Date < DateTime.Today;
            if ((filter == "Upcoming" && isUpcoming) || (filter == "Completed" && isCompleted))
                rows.Add(new[] { "B" + b.BookingId, b.EventName, b.EventCategory, b.EventDate.ToString("dd-MM-yyyy"), b.VenueName, b.Status, b.PaymentStatus });
        }
        if (rows.Count == 0) ConsoleScreen.Warning("No events found.");
        else ConsoleScreen.Table(title, new[] { "Booking ID", "Event Name", "Category", "Event Date", "Venue", "Booking Status", "Payment Status" }, rows);
    }

    // ─────────────────────────────────────────────
    //  HELPERS
    // ─────────────────────────────────────────────

    private ClientProfile? GetClientProfile()
    {
        try { return new ClientRepository().GetByUsername(_username); }
        catch { return null; }
    }

    private string FindClientName()
    {
        ClientProfile? client = GetClientProfile();
        return client?.Name ?? _username;
    }
}
