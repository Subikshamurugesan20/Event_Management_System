using EMS.Features.Organizer.Services;
using EMS.Infrastructure.Database;
using EMS.Shared.Common;
using EMS.Shared.Helpers;
using EMS.Utilities;
using Spectre.Console;
using System;
using System.Collections.Generic;

namespace EMS.Features.Organizer.UI;

public class OrganizerDashboard
{
    private readonly OrganizerService _service = new OrganizerService();
    private readonly string _username;

    public OrganizerDashboard(string username) => _username = username;

    private static void ShowInputNote()
        => AnsiConsole.MarkupLine("[grey]NOTE: Enter [bold]0[/] at any time to return to the previous menu.[/]\n");

    public void Show()
    {
        bool logout = false;
        while (!logout)
        {
            ConsoleScreen.Header("ORGANIZER DASHBOARD");
            AnsiConsole.Write(new Panel($"[bold yellow]Welcome, {Markup.Escape(_username)}![/]")
            { Border = BoxBorder.Rounded, Padding = new Padding(2, 0) });
            AnsiConsole.WriteLine();
            DashboardStats();

            string choice = ConsoleScreen.Menu(
                "Manage events, vendors, venues, and booking approvals.",
                new[] { "1. Event Management", "2. Vendor Management", "3. Venue Management", "4. Booking Approvals", "0. Logout" });

            switch (choice)
            {
                case "1": EventManagement();    break;
                case "2": VendorManagement();   break;
                case "3": VenueManagement();    break;
                case "4": BookingApprovals();   break;
                case "0": logout = ConsoleScreen.Confirm("Are You Sure To Logout?"); break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void DashboardStats()
    {
        int pending  = 0;
        int approved = 0;
        for (int i = 0; i < DataStore.Bookings.Count; i++)
        {
            if (DataStore.Bookings[i].Status == "Pending Approval") pending++;
            if (DataStore.Bookings[i].Status == "Approved")         approved++;
        }
        ConsoleScreen.Table("ORGANIZER DASHBOARD SUMMARY",
            new[] { "Username", "Total Events", "Total Venues", "Total Vendors", "Total Bookings", "Pending Approval", "Approved" },
            new List<string[]> { new[] { _username, DataStore.Events.Count.ToString(), DataStore.Venues.Count.ToString(), DataStore.Vendors.Count.ToString(), DataStore.Bookings.Count.ToString(), pending.ToString(), approved.ToString() } });
    }

    // ─────────────────────────────────────────────
    //  EVENT MANAGEMENT
    // ─────────────────────────────────────────────

    private void EventManagement()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("EVENT MANAGEMENT");
            string choice = ConsoleScreen.Menu("EVENT MANAGEMENT",
                new[] { "1. Create Event", "2. View Events", "3. Delete Event", "0. Back" });
            switch (choice)
            {
                case "1": CreateEvent(); break;
                case "2": TableEvents("ALL EVENTS", string.Empty); ConsoleScreen.Pause(); break;
                case "3": DeleteEvent(); break;
                case "0": back = true;   break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void CreateEvent()
    {
        try
        {
            ConsoleScreen.Header("CREATE EVENT");
            ShowInputNote();

            string   name         = "";
            string   category     = "";
            DateTime date         = DateTime.Today;
            string   venue        = "";
            int      participants = 0;
            decimal  price        = 0;
            bool     collected    = false;

            while (true)
            {
                if (!collected)
                {
                    name         = ConsoleScreen.ReadRequired("Event Name",            "Annual Conference 2026");
                    category     = ConsoleScreen.ReadRequired("Event Category",        "Corporate Event");
                    date         = ConsoleScreen.ReadDate("Event Date (dd/MM/yyyy)");
                    venue        = ConsoleScreen.ReadRequired("Venue Name",            "Chennai Trade Centre");
                    participants = ConsoleScreen.ReadInt("Maximum Participants");
                    price        = ConsoleScreen.ReadAmount("Base Price (₹)");
                    collected    = true;
                }

                // Auto-status preview
                string autoStatus = date.Date >= DateTime.Today ? "Upcoming" : "Completed";

                AnsiConsole.Clear();
                ConsoleScreen.Header("EVENT CREATION PREVIEW");
                AnsiConsole.Write(new Panel(
                    $"[bold cyan]Event Name    :[/] {Markup.Escape(name)}\n" +
                    $"[bold cyan]Category      :[/] {Markup.Escape(category)}\n" +
                    $"[bold cyan]Event Date    :[/] {date:dd/MM/yyyy}\n" +
                    $"[bold cyan]Venue         :[/] {Markup.Escape(venue)}\n" +
                    $"[bold cyan]Participants  :[/] {participants}\n" +
                    $"[bold cyan]Base Price    :[/] {FormattingHelper.Currency(price)}\n" +
                    $"[bold yellow]Auto Status   :[/] {autoStatus} (derived from event date)"
                ) { Header = new PanelHeader("[yellow]Event Details[/]"), Border = BoxBorder.Rounded });

                string pc = ConsoleScreen.Menu("Event Creation Options",
                    new[] { "1. Confirm Event Creation", "2. Edit Details", "0. Cancel" });

                if (pc == "1")
                {
                    _service.CreateEvent(name, category, date, venue, participants, price);
                    ConsoleScreen.Success("Event Created Successfully.");
                    TableEvents("UPDATED EVENTS", string.Empty);
                    ConsoleScreen.Pause();
                    return;
                }
                else if (pc == "2") { collected = false; }
                else if (pc == "0") { ConsoleScreen.Warning("Operation Cancelled."); ConsoleScreen.Pause(); return; }
                else { ConsoleScreen.Error("Invalid Choice."); ConsoleScreen.Pause(); }
            }
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    private void DeleteEvent()
    {
        try
        {
            ConsoleScreen.Header("DELETE EVENT");
            ShowInputNote();
            TableEvents("EVENTS", string.Empty);
            int eventId = ConsoleScreen.ReadInt("Enter Event ID");
            bool exists = false;
            Features.Events.Models.EventItem? evt = null;
            for (int i = 0; i < DataStore.Events.Count; i++)
                if (DataStore.Events[i].EventId == eventId) { exists = true; evt = DataStore.Events[i]; break; }

            if (!exists) { ConsoleScreen.Error("Event ID not found."); ConsoleScreen.Pause(); return; }

            ConsoleScreen.Table("DELETE EVENT PREVIEW",
                new[] { "Event ID", "Event Name", "Category", "Event Date", "Status" },
                new List<string[]> { new[] { "EVT" + evt!.EventId, evt.EventName, evt.Category, evt.EventDate.ToString("dd-MM-yyyy"), evt.Status } });

            if (ConsoleScreen.Confirm("Are You Sure To Delete this Event?"))
            {
                _service.DeleteEvent(eventId);
                ConsoleScreen.Success("Event Deleted Successfully.");
            }
            else ConsoleScreen.Warning("Operation Cancelled");
            ConsoleScreen.Pause();
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    // ─────────────────────────────────────────────
    //  BOOKING APPROVALS
    // ─────────────────────────────────────────────

    private void BookingApprovals()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("BOOKING APPROVALS");
            string choice = ConsoleScreen.Menu("BOOKING APPROVALS",
                new[] { "1. View Pending Bookings", "2. Approve / Reject Booking", "3. View All Bookings", "0. Back" });
            switch (choice)
            {
                case "1": PagedBookings("PENDING BOOKINGS", "Pending Approval"); break;
                case "2": ApproveRejectBooking(); break;
                case "3": PagedBookings("ALL BOOKINGS", string.Empty); break;
                case "0": back = true; break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void ApproveRejectBooking()
    {
        try
        {
            ConsoleScreen.Header("APPROVE / REJECT BOOKING");
            ShowInputNote();
            TableBookings("PENDING BOOKINGS", "Pending Approval", false);

            int id = ConsoleScreen.ReadInt("Enter Booking ID");

            Features.Bookings.Models.Booking? bk = null;
            for (int i = 0; i < DataStore.Bookings.Count; i++)
                if (DataStore.Bookings[i].BookingId == id) { bk = DataStore.Bookings[i]; break; }

            if (bk == null) { ConsoleScreen.Error("Booking ID not found."); ConsoleScreen.Pause(); return; }
            if (bk.Status != "Pending Approval")
            {
                ConsoleScreen.Error($"Booking is already in '{bk.Status}' status. Only 'Pending Approval' bookings can be actioned.");
                ConsoleScreen.Pause();
                return;
            }

            // ── Approval Preview ────────────────────────────────────────────
            ConsoleScreen.Header("BOOKING APPROVAL PREVIEW");
            AnsiConsole.Write(new Panel(
                $"[bold cyan]Booking ID      :[/] B{bk.BookingId}\n" +
                $"[bold cyan]Client Name     :[/] {Markup.Escape(bk.ClientName)}\n" +
                $"[bold cyan]Event Name      :[/] {Markup.Escape(bk.EventName)}\n" +
                $"[bold cyan]Event Category  :[/] {Markup.Escape(bk.EventCategory)}\n" +
                $"[bold cyan]Venue           :[/] {Markup.Escape(bk.VenueName)}\n" +
                $"[bold cyan]Event Date      :[/] {bk.EventDate:dd-MM-yyyy}\n" +
                $"[bold cyan]Hours           :[/] {bk.Hours} hr(s)\n" +
                $"[bold cyan]Expected Guests :[/] {bk.Guests}\n" +
                $"[bold cyan]Base Amount     :[/] {FormattingHelper.Currency(bk.BaseAmount)}\n" +
                $"[bold cyan]GST ({bk.GstPercentage}%)      :[/] {FormattingHelper.Currency(bk.GstAmount)}\n" +
                $"[bold green]Grand Total     :[/] {FormattingHelper.Currency(bk.GrandTotal)}\n" +
                $"[bold cyan]Payment Status  :[/] {bk.PaymentStatus}\n" +
                $"[bold cyan]Current Status  :[/] {bk.Status}"
            ) { Header = new PanelHeader("[yellow]Booking Details[/]"), Border = BoxBorder.Rounded });

            string choice = ConsoleScreen.Menu("Approval Action",
                new[] { "1. Approve Booking", "2. Reject Booking", "0. Back" });

            if (choice == "0") return;

            if (choice == "1")
            {
                // Check venue conflict before approval
                string error = _service.ApproveBooking(id);
                if (!string.IsNullOrEmpty(error))
                {
                    ConsoleScreen.Error(error);
                    ConsoleScreen.Pause();
                    return;
                }
                ConsoleScreen.Success($"Booking B{id} Approved Successfully.\nClient '{bk.ClientName}' can now make payment.\nVenue '{bk.VenueName}' has been locked for this booking.");
            }
            else if (choice == "2")
            {
                string reason = ConsoleScreen.ReadRequired("Reason for Rejection", "Venue Unavailable");
                AnsiConsole.Write(new Panel(
                    $"[bold cyan]Booking ID  :[/] B{bk.BookingId}\n" +
                    $"[bold cyan]Client Name :[/] {Markup.Escape(bk.ClientName)}\n" +
                    $"[bold yellow]Action      :[/] Reject\n" +
                    $"[bold cyan]Reason      :[/] {Markup.Escape(reason)}"
                ) { Header = new PanelHeader("[yellow]Rejection Preview[/]"), Border = BoxBorder.Rounded });

                if (ConsoleScreen.Confirm("Are you sure you want to Reject this booking?"))
                {
                    _service.RejectBooking(id, reason);
                    ConsoleScreen.Success($"Booking B{id} Rejected.");
                }
                else ConsoleScreen.Warning("Operation Cancelled");
            }
            else
            {
                ConsoleScreen.Error("Invalid Choice.");
            }
            ConsoleScreen.Pause();
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    // ─────────────────────────────────────────────
    //  VENDOR MANAGEMENT
    // ─────────────────────────────────────────────

    private void VendorManagement()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("VENDOR MANAGEMENT");
            string choice = ConsoleScreen.Menu("VENDOR MANAGEMENT",
                new[] { "1. View Vendors", "2. Assign Vendor", "3. View Assigned Vendors", "0. Back" });
            switch (choice)
            {
                case "1": TableVendors("AVAILABLE VENDORS", false); break;
                case "2": AssignVendor(); break;
                case "3": TableVendors("ASSIGNED VENDORS", true); break;
                case "0": back = true; break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void AssignVendor()
    {
        try
        {
            ConsoleScreen.Header("ASSIGN VENDOR");
            ShowInputNote();
            TableEvents("EVENTS", string.Empty);
            TableVendors("AVAILABLE VENDORS", false);
            int eventId = ConsoleScreen.ReadInt("Event ID");
            bool eventExists = false;
            for (int i = 0; i < DataStore.Events.Count; i++) if (DataStore.Events[i].EventId == eventId) eventExists = true;
            if (!eventExists) { ConsoleScreen.Error("Event ID not found."); ConsoleScreen.Pause(); return; }

            int vendorId = ConsoleScreen.ReadInt("Vendor ID");
            bool vendorExists = false;
            for (int i = 0; i < DataStore.Vendors.Count; i++) if (DataStore.Vendors[i].VendorId == vendorId) vendorExists = true;
            if (!vendorExists) { ConsoleScreen.Error("Vendor ID not found."); ConsoleScreen.Pause(); return; }

            if (ConsoleScreen.Confirm("Are You Sure To Assign This Vendor?"))
            {
                _service.AssignVendor(eventId, vendorId);
                ConsoleScreen.Success("Vendor Assigned Successfully.");
            }
            else ConsoleScreen.Warning("Operation Cancelled");
            ConsoleScreen.Pause();
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    // ─────────────────────────────────────────────
    //  VENUE MANAGEMENT  (View + Manage submenu)
    // ─────────────────────────────────────────────

    private void VenueManagement()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("VENUE MANAGEMENT");
            string choice = ConsoleScreen.Menu("VENUE MANAGEMENT",
                new[] { "1. View Venues", "2. Manage Venues", "0. Back" });
            switch (choice)
            {
                case "1": ViewVenues(); break;
                case "2": ManageVenues(); break;
                case "0": back = true;   break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void ViewVenues()
    {
        ConsoleScreen.Header("VIEW VENUES");
        var rows = new List<string[]>();
        for (int i = 0; i < DataStore.Venues.Count; i++)
        {
            var v = DataStore.Venues[i];
            rows.Add(new[] { "VN" + v.VenueId, v.VenueName, v.Capacity.ToString(), v.Location, FormattingHelper.Currency(v.PricePerHour), v.BookingStatus, v.AssignedEvent, v.AssignedEventDate == DateTime.MinValue ? "-" : v.AssignedEventDate.ToString("dd-MM-yyyy") });
        }
        ConsoleScreen.PaginatedTable("ALL VENUES",
            new[] { "Venue ID", "Venue Name", "Capacity", "Address / Location", "Price/Hour", "Status", "Assigned Event", "Event Date" },
            rows);
    }

    private void ManageVenues()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("MANAGE VENUES");
            TableVenues("CURRENT VENUES", false);   // show compact list
            string choice = ConsoleScreen.Menu("MANAGE VENUES",
                new[] { "1. Add Venue", "2. Edit Venue", "3. Delete Venue", "0. Back" });
            switch (choice)
            {
                case "1": AddVenue();    break;
                case "2": EditVenue();   break;
                case "3": DeleteVenue(); break;
                case "0": back = true;   break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void AddVenue()
    {
        try
        {
            ConsoleScreen.Header("ADD VENUE");
            ShowInputNote();
            string name     = ConsoleScreen.ReadRequired("Venue Name",         "Grand Ballroom");
            int    capacity = ConsoleScreen.ReadInt("Capacity (max persons)");
            string location = ConsoleScreen.ReadRequired("Address / Location",  "Anna Salai, Chennai");

            ConsoleScreen.Table("ADD VENUE PREVIEW",
                new[] { "Venue Name", "Capacity", "Address / Location", "Status" },
                new List<string[]> { new[] { name, capacity.ToString(), location, "Available" } });

            if (ConsoleScreen.Confirm("Are you sure you want to add this venue?"))
            {
                int newId = _service.AddVenue(name, capacity, location);
                ConsoleScreen.Success($"Venue Added Successfully. Venue ID: VN{newId}");
                TableVenues("UPDATED VENUES");
            }
            else ConsoleScreen.Warning("Operation Cancelled");
            ConsoleScreen.Pause();
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    private void EditVenue()
    {
        try
        {
            ConsoleScreen.Header("EDIT VENUE");
            ShowInputNote();
            TableVenues("VENUES", false);
            int id = ConsoleScreen.ReadInt("Enter Venue ID to Edit");

            Features.Venues.Models.Venue? venue = null;
            for (int i = 0; i < DataStore.Venues.Count; i++)
                if (DataStore.Venues[i].VenueId == id) { venue = DataStore.Venues[i]; break; }

            if (venue == null) { ConsoleScreen.Error("Venue ID not found."); ConsoleScreen.Pause(); return; }

            AnsiConsole.Write(new Panel(
                $"[bold cyan]Venue Name    :[/] {Markup.Escape(venue.VenueName)}\n" +
                $"[bold cyan]Capacity      :[/] {venue.Capacity}\n" +
                $"[bold cyan]Address       :[/] {Markup.Escape(venue.Location)}\n" +
                $"[bold cyan]Status        :[/] {venue.BookingStatus}"
            ) { Header = new PanelHeader("[yellow]Current Venue Details[/]"), Border = BoxBorder.Rounded });

            string name     = ConsoleScreen.ReadRequired("New Venue Name",     venue.VenueName);
            int    capacity = ConsoleScreen.ReadInt("New Capacity");
            string location = ConsoleScreen.ReadRequired("New Address / Location", venue.Location);

            ConsoleScreen.Table("EDIT VENUE PREVIEW",
                new[] { "Field", "Old Value", "New Value" },
                new List<string[]>
                {
                    new[] { "Venue Name", venue.VenueName,            name },
                    new[] { "Capacity",   venue.Capacity.ToString(),  capacity.ToString() },
                    new[] { "Address",    venue.Location,             location }
                });

            if (ConsoleScreen.Confirm("Are you sure you want to update this venue?"))
            {
                string err = _service.EditVenue(id, name, capacity, location);
                if (!string.IsNullOrEmpty(err)) ConsoleScreen.Error(err);
                else ConsoleScreen.Success("Venue Updated Successfully.");
            }
            else ConsoleScreen.Warning("Operation Cancelled");
            ConsoleScreen.Pause();
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    private void DeleteVenue()
    {
        try
        {
            ConsoleScreen.Header("DELETE VENUE");
            ShowInputNote();
            TableVenues("VENUES", false);
            int id = ConsoleScreen.ReadInt("Enter Venue ID to Delete");

            Features.Venues.Models.Venue? venue = null;
            for (int i = 0; i < DataStore.Venues.Count; i++)
                if (DataStore.Venues[i].VenueId == id) { venue = DataStore.Venues[i]; break; }

            if (venue == null) { ConsoleScreen.Error("Venue ID not found."); ConsoleScreen.Pause(); return; }

            ConsoleScreen.Table("DELETE VENUE PREVIEW",
                new[] { "Venue ID", "Venue Name", "Capacity", "Address / Location", "Status" },
                new List<string[]> { new[] { "VN" + venue.VenueId, venue.VenueName, venue.Capacity.ToString(), venue.Location, venue.BookingStatus } });

            if (ConsoleScreen.Confirm("Are you sure you want to DELETE this venue?"))
            {
                string err = _service.DeleteVenue(id);
                if (!string.IsNullOrEmpty(err)) ConsoleScreen.Error(err);
                else ConsoleScreen.Success("Venue Deleted Successfully.");
            }
            else ConsoleScreen.Warning("Operation Cancelled");
            ConsoleScreen.Pause();
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    // ─────────────────────────────────────────────
    //  TABLE HELPERS
    // ─────────────────────────────────────────────

    private static void TableEvents(string title, string status)
    {
        List<string[]> rows = new List<string[]>();
        for (int i = 0; i < DataStore.Events.Count; i++)
        {
            var e = DataStore.Events[i];
            if (status == string.Empty || e.Status == status)
                rows.Add(new[] { "EVT" + e.EventId, e.EventName, e.Category, e.EventDate.ToString("dd-MM-yyyy"), e.VenueName, e.VendorName, FormattingHelper.Currency(e.BasePrice), e.AvailableSlots.ToString(), e.Status });
        }
        ConsoleScreen.Table(title, new[] { "Event ID", "Event Name", "Category", "Event Date", "Venue", "Vendor", "Base Price", "Slots", "Status" }, rows);
    }

    private void PagedBookings(string title, string status)
    {
        var rows = new List<string[]>();
        for (int i = 0; i < DataStore.Bookings.Count; i++)
        {
            var b = DataStore.Bookings[i];
            if (status == string.Empty || b.Status == status)
                rows.Add(new[] { "B" + b.BookingId, b.ClientName, b.EventName, b.EventCategory, b.EventDate.ToString("dd-MM-yyyy"), b.VenueName, b.Hours + " hr(s)", FormattingHelper.Currency(b.GrandTotal), b.PaymentStatus, b.Status });
        }
        ConsoleScreen.PaginatedTable(title, new[] { "Booking ID", "Client", "Event Name", "Category", "Date", "Venue", "Hours", "Grand Total", "Payment", "Status" }, rows);
    }

    private static void TableBookings(string title, string status) { TableBookings(title, status, true); }
    private static void TableBookings(string title, string status, bool pause)
    {
        List<string[]> rows = new List<string[]>();
        for (int i = 0; i < DataStore.Bookings.Count; i++)
        {
            var b = DataStore.Bookings[i];
            if (status == string.Empty || b.Status == status)
                rows.Add(new[] { "B" + b.BookingId, b.ClientName, b.EventName, b.EventCategory, b.EventDate.ToString("dd-MM-yyyy"), b.VenueName, b.Hours + " hr(s)", FormattingHelper.Currency(b.GrandTotal), b.PaymentStatus, b.Status });
        }
        ConsoleScreen.Table(title, new[] { "Booking ID", "Client", "Event Name", "Category", "Date", "Venue", "Hours", "Grand Total", "Payment", "Status" }, rows);
        if (pause) ConsoleScreen.Pause();
    }

    private static void TableVendors(string title, bool assignedOnly)
    {
        List<string[]> rows = new List<string[]>();
        for (int i = 0; i < DataStore.Vendors.Count; i++)
        {
            if (!assignedOnly || DataStore.Vendors[i].AvailabilityStatus == "Assigned")
                rows.Add(new[] { "V" + DataStore.Vendors[i].VendorId.ToString("000"), DataStore.Vendors[i].VendorName, DataStore.Vendors[i].ServiceType, DataStore.Vendors[i].ContactNumber, FormattingHelper.Currency(DataStore.Vendors[i].Charge), DataStore.Vendors[i].AvailabilityStatus, DataStore.Vendors[i].AssignedEvent });
        }
        ConsoleScreen.Table(title, new[] { "Vendor ID", "Vendor Name", "Service Type", "Contact", "Charge", "Availability", "Assigned Event" }, rows);
        ConsoleScreen.Pause();
    }

    /// <summary>Full venue table with address column.</summary>
    private static void TableVenues(string title)
    {
        List<string[]> rows = new List<string[]>();
        for (int i = 0; i < DataStore.Venues.Count; i++)
        {
            var v = DataStore.Venues[i];
            rows.Add(new[] { "VN" + v.VenueId, v.VenueName, v.Capacity.ToString(), v.Location, v.BookingStatus, v.AssignedEvent, v.AssignedEventDate == DateTime.MinValue ? "-" : v.AssignedEventDate.ToString("dd-MM-yyyy") });
        }
        ConsoleScreen.Table(title, new[] { "Venue ID", "Venue Name", "Capacity", "Address / Location", "Status", "Assigned Event", "Event Date" }, rows);
    }

    /// <summary>Compact venue table without event assignment columns (for manage operations).</summary>
    private static void TableVenues(string title, bool fullDetails)
    {
        List<string[]> rows = new List<string[]>();
        for (int i = 0; i < DataStore.Venues.Count; i++)
        {
            var v = DataStore.Venues[i];
            if (fullDetails)
                rows.Add(new[] { "VN" + v.VenueId, v.VenueName, v.Capacity.ToString(), v.Location, v.BookingStatus, v.AssignedEvent });
            else
                rows.Add(new[] { "VN" + v.VenueId, v.VenueName, v.Capacity.ToString(), v.Location, v.BookingStatus });
        }
        string[] headers = fullDetails
            ? new[] { "Venue ID", "Venue Name", "Capacity", "Address / Location", "Status", "Assigned Event" }
            : new[] { "Venue ID", "Venue Name", "Capacity", "Address / Location", "Status" };
        ConsoleScreen.Table(title, headers, rows);
    }

    private static void TableClients()
    {
        List<string[]> rows = new List<string[]>();
        for (int i = 0; i < DataStore.Clients.Count; i++)
            rows.Add(new[] { "C" + DataStore.Clients[i].ClientId, DataStore.Clients[i].Name, DataStore.Clients[i].CompanyName, DataStore.Clients[i].Email, DataStore.Clients[i].Mobile, DataStore.Clients[i].City });
        ConsoleScreen.Table("CLIENT DETAILS", new[] { "Client ID", "Client Name", "Company Name", "Email", "Mobile", "City" }, rows);
        ConsoleScreen.Pause();
    }
}
