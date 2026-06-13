using EMS.Features.Admin.Models;
using EMS.Features.Admin.Services;
using EMS.Infrastructure.Database;
using EMS.Shared.Common;
using EMS.Shared.Helpers;
using EMS.Utilities;
using Spectre.Console;
using System;
using System.Collections.Generic;

namespace EMS.Features.Admin.UI;

public class AdminDashboard
{
    private readonly AdminService _service = new AdminService();
    private readonly string _username;

    public AdminDashboard(string username) => _username = username;

    private static void ShowInputNote()
        => AnsiConsole.MarkupLine("[grey]NOTE: Enter [bold]0[/] at any time to return to the previous menu.[/]\n");

    public void Show()
    {
        bool logout = false;
        while (!logout)
        {
            ConsoleScreen.Header("ADMIN DASHBOARD");
            AnsiConsole.Write(new Panel($"[bold yellow]Welcome, {Markup.Escape(_username)}![/]")
            { Border = BoxBorder.Rounded, Padding = new Padding(2, 0) });
            AnsiConsole.WriteLine();

            string choice = ConsoleScreen.Menu("ADMIN DASHBOARD",
                new[] { "1. View Profile", "2. Manage Events", "3. Monitor Bookings", "4. Manage Payments", "5. Manage Refunds", "6. Policy Management", "7. Reports", "0. Logout" });

            switch (choice)
            {
                case "1": ViewProfile();       break;
                case "2": EventManagement();   break;
                case "3": BookingMonitoring(); break;
                case "4": PaymentManagement(); break;
                case "5": RefundManagement();  break;
                case "6": PolicyManagement();  break;
                case "7": ReportsMenu();       break;
                case "0": logout = ConsoleScreen.Confirm("Are you sure you want to logout?"); break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    // ─────────────────────────────────────────────
    //  PROFILE
    // ─────────────────────────────────────────────

    private void ViewProfile()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("VIEW PROFILE");
            string choice = ConsoleScreen.Menu("View Profile", new[] { "1. View Clients", "2. View Organizer", "3. View Vendors", "0. Back" });
            switch (choice)
            {
                case "1": TableClientsPaged();  break;
                case "2":
                    ConsoleScreen.Table("Organizers",
                        new[] { "User", "Email", "Mobile", "Role" },
                        new List<string[]> { new[] { "Organizer", "organizer@ems.local", "9876543201", "Organizer" } });
                    ConsoleScreen.Pause();
                    break;
                case "3": TableVendorsPaged(); break;
                case "0": back = true;    break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    // ─────────────────────────────────────────────
    //  EVENT MANAGEMENT
    // ─────────────────────────────────────────────

    private void EventManagement()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("MANAGE EVENTS");
            TableEventTypes(false);
            string choice = ConsoleScreen.Menu("Manage Events",
                new[] { "1. Add Event Type", "2. Edit Event Type", "3. Delete Event Type", "0. Back" });
            switch (choice)
            {
                case "1": AddEventType();    break;
                case "2": EditEventType();   break;
                case "3": DeleteEventType(); break;
                case "0": back = true;       break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void AddEventType()
    {
        try
        {
            ConsoleScreen.Header("ADD EVENT TYPE");
            ShowInputNote();
            string  name          = ConsoleScreen.ReadRequired("Event Type Name", "Workshop");
            string  description   = ConsoleScreen.ReadRequired("Description",     "Workshop package");
            decimal hourlyPrice   = ConsoleScreen.ReadAmount("Hourly Price (₹ per hour)");
            decimal gstPercentage = ConsoleScreen.ReadAmount("GST Percentage (default 5)");

            decimal sample8hrs    = hourlyPrice * 8;
            decimal sampleGst     = sample8hrs * gstPercentage / 100m;
            ConsoleScreen.Table("EVENT TYPE PREVIEW",
                new[] { "Event Type", "Description", "Hourly Price", "GST %", "Sample (8 hrs)", "Sample GST", "Sample Total" },
                new List<string[]> { new[] { name, description, FormattingHelper.Currency(hourlyPrice), gstPercentage + "%", FormattingHelper.Currency(sample8hrs), FormattingHelper.Currency(sampleGst), FormattingHelper.Currency(sample8hrs + sampleGst) } });

            if (ConsoleScreen.Confirm("Are you sure you want to add this Event Type?"))
            {
                _service.AddEventType(name, description, hourlyPrice, gstPercentage);
                ConsoleScreen.Success("Event Type Added Successfully.");
                TableEventTypes(false);
            }
            else ConsoleScreen.Warning("Operation Cancelled");
            ConsoleScreen.Pause();
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    private void EditEventType()
    {
        try
        {
            ConsoleScreen.Header("EDIT EVENT TYPE");
            ShowInputNote();
            int id = ConsoleScreen.ReadInt("Select Event Type ID");

            Features.Events.Models.EventCategory? cat = null;
            for (int i = 0; i < DataStore.EventCategories.Count; i++)
                if (DataStore.EventCategories[i].EventCategoryId == id) { cat = DataStore.EventCategories[i]; break; }

            if (cat == null) { ConsoleScreen.Error("Event Type ID not found."); ConsoleScreen.Pause(); return; }

            AnsiConsole.Write(new Panel(
                $"[bold cyan]Current Name       :[/] {Markup.Escape(cat.EventType)}\n" +
                $"[bold cyan]Current Description:[/] {Markup.Escape(cat.Description)}\n" +
                $"[bold cyan]Current Hourly Price:[/] {FormattingHelper.Currency(cat.HourlyPrice)}\n" +
                $"[bold cyan]Current GST %      :[/] {cat.GstPercentage}%"
            ) { Header = new PanelHeader("[yellow]Current Values[/]"), Border = BoxBorder.Rounded });

            string  name          = ConsoleScreen.ReadRequired("New Event Type Name",   cat.EventType);
            string  description   = ConsoleScreen.ReadRequired("New Description",       cat.Description);
            decimal hourlyPrice   = ConsoleScreen.ReadAmount("New Hourly Price");
            decimal gstPercentage = ConsoleScreen.ReadAmount("New GST Percentage");

            ConsoleScreen.Table("EDIT PREVIEW",
                new[] { "Field", "Old Value", "New Value" },
                new List<string[]>
                {
                    new[] { "Name",         cat.EventType,                            name },
                    new[] { "Description",  cat.Description,                          description },
                    new[] { "Hourly Price", FormattingHelper.Currency(cat.HourlyPrice), FormattingHelper.Currency(hourlyPrice) },
                    new[] { "GST %",        cat.GstPercentage + "%",                 gstPercentage + "%" }
                });

            if (ConsoleScreen.Confirm("Are you sure you want to update this Event Type?"))
            {
                _service.EditEventType(id, name, description, hourlyPrice, gstPercentage);
                ConsoleScreen.Success("Event Type Updated Successfully.");
            }
            else ConsoleScreen.Warning("Operation Cancelled");
            ConsoleScreen.Pause();
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    private void DeleteEventType()
    {
        try
        {
            ConsoleScreen.Header("DELETE EVENT TYPE");
            ShowInputNote();
            int id = ConsoleScreen.ReadInt("Select Event Type ID");

            Features.Events.Models.EventCategory? cat = null;
            for (int i = 0; i < DataStore.EventCategories.Count; i++)
                if (DataStore.EventCategories[i].EventCategoryId == id) { cat = DataStore.EventCategories[i]; break; }

            if (cat == null) { ConsoleScreen.Error("Event Type ID not found."); ConsoleScreen.Pause(); return; }

            ConsoleScreen.Table("DELETE EVENT TYPE",
                new[] { "ID", "Event Type", "Hourly Price", "GST %" },
                new List<string[]> { new[] { id.ToString(), cat.EventType, FormattingHelper.Currency(cat.HourlyPrice), cat.GstPercentage + "%" } });

            if (ConsoleScreen.Confirm("Are you sure you want to DELETE this Event Type?"))
            {
                _service.DeleteEventType(id);
                ConsoleScreen.Success("Event Type Deleted Successfully.");
            }
            else ConsoleScreen.Warning("Operation Cancelled");
            ConsoleScreen.Pause();
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    // ─────────────────────────────────────────────
    //  BOOKING MONITORING
    // ─────────────────────────────────────────────

    private void BookingMonitoring()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("MONITOR BOOKINGS");
            string choice = ConsoleScreen.Menu("Monitor Bookings",
                new[] { "1. View All Bookings", "2. Update Booking Status", "3. View Pending Bookings", "0. Back" });
            switch (choice)
            {
                case "1": PagedBookings("ALL BOOKINGS", "");                  break;
                case "2": UpdateBookingStatus();                               break;
                case "3": PagedBookings("PENDING BOOKINGS", "Pending Approval"); break;
                case "0": back = true; break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void UpdateBookingStatus()
    {
        try
        {
            ConsoleScreen.Header("UPDATE BOOKING STATUS");
            ShowInputNote();
            TableBookings("ALL BOOKINGS", "", false);
            int id = ConsoleScreen.ReadInt("Enter Booking ID");

            Features.Bookings.Models.Booking? targetBooking = null;
            for (int i = 0; i < DataStore.Bookings.Count; i++)
                if (DataStore.Bookings[i].BookingId == id) { targetBooking = DataStore.Bookings[i]; break; }

            if (targetBooking == null) { ConsoleScreen.Error("Booking ID not found."); ConsoleScreen.Pause(); return; }

            ConsoleScreen.Header("BOOKING STATUS UPDATE PREVIEW");
            AnsiConsole.Write(new Panel(
                $"[bold cyan]Booking ID      :[/] B{targetBooking.BookingId}\n" +
                $"[bold cyan]Client Name     :[/] {Markup.Escape(targetBooking.ClientName)}\n" +
                $"[bold cyan]Event Name      :[/] {Markup.Escape(targetBooking.EventName)}\n" +
                $"[bold cyan]Venue           :[/] {Markup.Escape(targetBooking.VenueName)}\n" +
                $"[bold cyan]Event Date      :[/] {targetBooking.EventDate:dd-MM-yyyy}\n" +
                $"[bold cyan]Hours           :[/] {targetBooking.Hours} hr(s)\n" +
                $"[bold cyan]Base Price      :[/] {FormattingHelper.Currency(targetBooking.BaseAmount)}\n" +
                $"[bold cyan]GST Amount      :[/] {FormattingHelper.Currency(targetBooking.GstAmount)}\n" +
                $"[bold green]Grand Total     :[/] {FormattingHelper.Currency(targetBooking.GrandTotal)}\n" +
                $"[bold cyan]Payment Status  :[/] {targetBooking.PaymentStatus}\n" +
                $"[bold cyan]Current Status  :[/] {targetBooking.Status}"
            ) { Header = new PanelHeader("[yellow]Booking Details[/]"), Border = BoxBorder.Rounded });

            string choice = ConsoleScreen.Menu("Select New Status",
                new[] { "1. Confirmed", "2. Completed", "3. Cancelled", "0. Back" });
            if (choice == "0") return;

            string newStatus = choice switch { "2" => "Completed", "3" => "Cancelled", _ => "Confirmed" };

            AnsiConsole.Write(new Panel(
                $"[bold cyan]Booking ID   :[/] B{targetBooking.BookingId}\n" +
                $"[bold cyan]Client Name  :[/] {Markup.Escape(targetBooking.ClientName)}\n" +
                $"[bold cyan]Current Status:[/] {targetBooking.Status}\n" +
                $"[bold yellow]New Status   :[/] {newStatus}"
            ) { Header = new PanelHeader("[yellow]Confirm Status Change[/]"), Border = BoxBorder.Rounded });

            if (ConsoleScreen.Confirm("Are you sure you want to update this booking status?"))
            {
                string error = _service.UpdateBookingStatus(id, newStatus);
                if (!string.IsNullOrEmpty(error)) ConsoleScreen.Error(error);
                else ConsoleScreen.Success("Booking Status Updated Successfully.");
            }
            else ConsoleScreen.Warning("Operation Cancelled");
            ConsoleScreen.Pause();
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    // ─────────────────────────────────────────────
    //  PAYMENT MANAGEMENT  (enhanced)
    // ─────────────────────────────────────────────

    private void PaymentManagement()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("MANAGE PAYMENTS");
            string choice = ConsoleScreen.Menu("Manage Payments",
                new[] { "1. View All Payments", "2. Update Payment Status", "3. View Pending Payments", "0. Back" });
            switch (choice)
            {
                case "1": PagedPaymentsDetailed("ALL PAYMENTS", "");        break;
                case "2": UpdatePaymentStatus();                            break;
                case "3": ViewPendingPayments();                            break;
                case "0": back = true; break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    /// <summary>
    /// Enhanced View All Payments – shows Booking ID, Client Name, Event Name,
    /// Total Amount, Advance Amount Paid, Full Payment Amount, Payment Status, Payment Date.
    /// Differentiates Advance-only vs Fully Paid vs Pending entries.
    /// </summary>
    private void PagedPaymentsDetailed(string title, string filter)
    {
        var rows = new List<string[]>();

        for (int i = 0; i < DataStore.Bookings.Count; i++)
        {
            var b = DataStore.Bookings[i];
            if (!string.IsNullOrEmpty(filter) && b.PaymentStatus != filter) continue;

            // Derive payment-type display
            string advAmt  = b.AdvancePaid > 0 ? FormattingHelper.Currency(b.AdvancePaid) : "-";
            string fullAmt = b.PaymentStatus == "Fully Paid" ? FormattingHelper.Currency(b.GrandTotal) : "-";
            string status  = b.PaymentStatus switch
            {
                "Fully Paid"    => "[green]Fully Paid[/]",
                "Advance Paid"  => "[yellow]Advance Paid[/]",
                _               => "[red]Pending[/]"
            };

            // Find payment date from Payments list
            string payDate = "-";
            for (int j = 0; j < DataStore.Payments.Count; j++)
                if (DataStore.Payments[j].BookingId == b.BookingId)
                { payDate = DataStore.Payments[j].PaymentDate.ToString("dd-MM-yyyy"); break; }

            rows.Add(new[]
            {
                "B" + b.BookingId,
                b.ClientName,
                b.EventName,
                FormattingHelper.Currency(b.GrandTotal),
                advAmt,
                fullAmt,
                b.PaymentStatus,
                payDate
            });
        }

        ConsoleScreen.PaginatedTable(title,
            new[] { "Booking ID", "Client Name", "Event Name", "Total Amount", "Advance Paid", "Full Payment", "Payment Status", "Payment Date" },
            rows);
    }

    /// <summary>
    /// Pending Payments screen – Booking ID, Client Name, Event Name,
    /// Total Amount, Advance Paid, Remaining Balance, Due Status.
    /// </summary>
    private void ViewPendingPayments()
    {
        ConsoleScreen.Header("PENDING PAYMENTS");
        var rows = new List<string[]>();

        for (int i = 0; i < DataStore.Bookings.Count; i++)
        {
            var b = DataStore.Bookings[i];
            // Show if not fully paid
            if (b.PaymentStatus == "Fully Paid") continue;

            decimal remaining = b.GrandTotal - b.AdvancePaid;
            string dueStatus = b.PaymentStatus switch
            {
                "Advance Paid" => "Balance Due",
                _              => "Full Payment Due"
            };

            rows.Add(new[]
            {
                "B" + b.BookingId,
                b.ClientName,
                b.EventName,
                FormattingHelper.Currency(b.GrandTotal),
                FormattingHelper.Currency(b.AdvancePaid),
                FormattingHelper.Currency(remaining),
                dueStatus
            });
        }

        if (rows.Count == 0)
        {
            ConsoleScreen.Success("All bookings are fully paid. No pending payments.");
            ConsoleScreen.Pause();
            return;
        }

        ConsoleScreen.PaginatedTable("PENDING PAYMENTS",
            new[] { "Booking ID", "Client Name", "Event Name", "Total Amount", "Advance Paid", "Remaining Balance", "Due Status" },
            rows);
    }

    private void UpdatePaymentStatus()
    {
        try
        {
            ConsoleScreen.Header("UPDATE PAYMENT STATUS");
            ShowInputNote();
            TableBookings("ALL BOOKINGS", "", false);
            int id = ConsoleScreen.ReadInt("Enter Booking ID");
            bool exists = false;
            for (int i = 0; i < DataStore.Bookings.Count; i++)
                if (DataStore.Bookings[i].BookingId == id) { exists = true; break; }

            if (!exists) { ConsoleScreen.Error("Booking ID not found."); ConsoleScreen.Pause(); return; }

            string choice = ConsoleScreen.Menu("Update Payment Status", new[] { "1. Mark As Paid", "2. Mark As Failed", "0. Back" });
            if (choice == "0") return;
            string status = choice == "2" ? "Failed" : "Paid";

            ConsoleScreen.Table("PREVIEW", new[] { "Booking ID", "New Status" }, new List<string[]> { new[] { "B" + id, status } });
            if (ConsoleScreen.Confirm("Are you sure?"))
            {
                _service.UpdatePaymentStatus(id, status);
                ConsoleScreen.Success("Payment Status Updated Successfully.");
            }
            else ConsoleScreen.Warning("Operation Cancelled");
            ConsoleScreen.Pause();
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    // ─────────────────────────────────────────────
    //  REFUND MANAGEMENT
    // ─────────────────────────────────────────────

    private void RefundManagement()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("MANAGE REFUNDS");
            string choice = ConsoleScreen.Menu("Manage Refunds",
                new[] { "1. View Refund Requests", "2. Process Refund", "3. View Refund History", "0. Back" });
            switch (choice)
            {
                case "1": PagedRefunds("REFUND REQUESTS", "Pending"); break;
                case "2": ProcessRefund();  break;
                case "3": PagedRefunds("REFUND HISTORY", ""); break;
                case "0": back = true; break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void ProcessRefund()
    {
        try
        {
            ConsoleScreen.Header("PROCESS REFUND");
            TableRefunds("PENDING REFUND REQUESTS", "Pending", false);
            ShowInputNote();
            int id = ConsoleScreen.ReadInt("Enter Refund ID");

            Features.Refunds.Models.RefundRequest? targetRefund = null;
            for (int i = 0; i < DataStore.Refunds.Count; i++)
                if (DataStore.Refunds[i].RefundId == id) { targetRefund = DataStore.Refunds[i]; break; }

            if (targetRefund == null) { ConsoleScreen.Error("Refund ID not found."); ConsoleScreen.Pause(); return; }

            AnsiConsole.Write(new Panel(
                $"[bold cyan]Refund ID      :[/] R{targetRefund.RefundId}\n" +
                $"[bold cyan]Booking ID     :[/] B{targetRefund.BookingId}\n" +
                $"[bold cyan]Client Name    :[/] {Markup.Escape(targetRefund.ClientName)}\n" +
                $"[bold cyan]Event Name     :[/] {Markup.Escape(targetRefund.EventName)}\n" +
                $"[bold cyan]Refund Amount  :[/] {FormattingHelper.Currency(targetRefund.RefundAmount)}\n" +
                $"[bold cyan]Reason         :[/] {Markup.Escape(targetRefund.Reason)}\n" +
                $"[bold cyan]Request Date   :[/] {targetRefund.RequestDate:dd-MM-yyyy}\n" +
                $"[bold cyan]Current Status :[/] {targetRefund.Status}"
            ) { Header = new PanelHeader("[yellow]Refund Details[/]"), Border = BoxBorder.Rounded });

            string choice = ConsoleScreen.Menu("Process Refund", new[] { "1. Approve Refund", "2. Reject Refund", "0. Back" });
            if (choice == "0") return;
            string status = choice == "2" ? "Rejected" : "Approved";

            AnsiConsole.Write(new Panel(
                $"[bold cyan]Refund ID     :[/] R{targetRefund.RefundId}\n" +
                $"[bold cyan]Client Name   :[/] {Markup.Escape(targetRefund.ClientName)}\n" +
                $"[bold cyan]Refund Amount :[/] {FormattingHelper.Currency(targetRefund.RefundAmount)}\n" +
                $"[bold yellow]New Status    :[/] {status}"
            ) { Header = new PanelHeader("[yellow]Confirm Refund Action[/]"), Border = BoxBorder.Rounded });

            if (ConsoleScreen.Confirm("Are you sure you want to process this refund?"))
            {
                _service.ProcessRefund(id, status);
                ConsoleScreen.Success(status == "Approved" ? "Refund approved successfully." : "Refund rejected successfully.");
            }
            else ConsoleScreen.Warning("Operation Cancelled");
            ConsoleScreen.Pause();
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    // ─────────────────────────────────────────────
    //  POLICY MANAGEMENT
    // ─────────────────────────────────────────────

    private void PolicyManagement()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("POLICY MANAGEMENT");
            string choice = ConsoleScreen.Menu("POLICY MANAGEMENT",
                new[] { "1. View All Policies", "2. Add Policy Rule", "3. Edit Policy Rule", "4. Delete Policy Rule", "0. Back" });
            switch (choice)
            {
                case "1": ViewPolicies();   break;
                case "2": AddPolicy();      break;
                case "3": EditPolicy();     break;
                case "4": DeletePolicy();   break;
                case "0": back = true;      break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void ViewPolicies()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("VIEW POLICIES");
            string choice = ConsoleScreen.Menu("Select Policy Type",
                new[] { "1. Booking Policies", "2. Payment Policies", "3. Cancellation Policies", "4. Refund Policies", "5. All Policies", "0. Back" });
            switch (choice)
            {
                case "1": ShowPoliciesPaged("Booking");      break;
                case "2": ShowPoliciesPaged("Payment");      break;
                case "3": ShowPoliciesPaged("Cancellation"); break;
                case "4": ShowPoliciesPaged("Refund");       break;
                case "5": ShowPoliciesPaged("");             break;
                case "0": back = true; break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void ShowPoliciesPaged(string policyType)
    {
        var rows = new List<string[]>();
        for (int i = 0; i < DataStore.Policies.Count; i++)
        {
            var p = DataStore.Policies[i];
            if (!string.IsNullOrEmpty(policyType) && p.PolicyType != policyType) continue;
            rows.Add(new[] { p.PolicyId.ToString(), p.PolicyType, p.RuleNumber.ToString(), p.RuleText });
        }
        string title = string.IsNullOrEmpty(policyType) ? "ALL POLICIES" : policyType.ToUpper() + " POLICIES";
        ConsoleScreen.PaginatedTable(title, new[] { "Policy ID", "Policy Type", "Rule No.", "Rule" }, rows, 5);
    }

    private void AddPolicy()
    {
        try
        {
            ConsoleScreen.Header("ADD POLICY RULE");
            ShowInputNote();

            string typeChoice = ConsoleScreen.Menu("Select Policy Type",
                new[] { "1. Booking", "2. Payment", "3. Cancellation", "4. Refund", "0. Back" });
            if (typeChoice == "0") return;
            string policyType = typeChoice switch { "1" => "Booking", "2" => "Payment", "3" => "Cancellation", "4" => "Refund", _ => "" };
            if (string.IsNullOrEmpty(policyType)) { ConsoleScreen.Error("Invalid policy type."); ConsoleScreen.Pause(); return; }

            int ruleNum = ConsoleScreen.ReadInt("Rule Number");
            string ruleText = ConsoleScreen.ReadRequired("Rule Text", "Payment must be made within 7 days.");

            ConsoleScreen.Table("ADD POLICY PREVIEW",
                new[] { "Policy Type", "Rule No.", "Rule Text" },
                new List<string[]> { new[] { policyType, ruleNum.ToString(), ruleText } });

            if (ConsoleScreen.Confirm("Add this policy rule?"))
            {
                _service.AddPolicy(policyType, ruleNum, ruleText);
                ConsoleScreen.Success("Policy Rule Added Successfully.");
            }
            else ConsoleScreen.Warning("Operation Cancelled.");
            ConsoleScreen.Pause();
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    private void EditPolicy()
    {
        try
        {
            ConsoleScreen.Header("EDIT POLICY RULE");
            ShowPoliciesPaged("");
            ShowInputNote();
            int id = ConsoleScreen.ReadInt("Enter Policy ID to Edit");

            PolicyRule? target = null;
            for (int i = 0; i < DataStore.Policies.Count; i++)
                if (DataStore.Policies[i].PolicyId == id) { target = DataStore.Policies[i]; break; }

            if (target == null) { ConsoleScreen.Error("Policy ID not found."); ConsoleScreen.Pause(); return; }

            AnsiConsole.Write(new Panel(
                $"[bold cyan]Policy ID   :[/] {target.PolicyId}\n" +
                $"[bold cyan]Policy Type :[/] {target.PolicyType}\n" +
                $"[bold cyan]Rule No.    :[/] {target.RuleNumber}\n" +
                $"[bold cyan]Rule Text   :[/] {Markup.Escape(target.RuleText)}"
            ) { Header = new PanelHeader("[yellow]Current Policy[/]"), Border = BoxBorder.Rounded });

            int    newRuleNum  = ConsoleScreen.ReadInt("New Rule Number");
            string newRuleText = ConsoleScreen.ReadRequired("New Rule Text", target.RuleText);

            ConsoleScreen.Table("EDIT PREVIEW",
                new[] { "Field", "Old Value", "New Value" },
                new List<string[]>
                {
                    new[] { "Rule Number", target.RuleNumber.ToString(), newRuleNum.ToString() },
                    new[] { "Rule Text",   target.RuleText,              newRuleText }
                });

            if (ConsoleScreen.Confirm("Confirm update?"))
            {
                _service.EditPolicy(id, newRuleNum, newRuleText);
                ConsoleScreen.Success("Policy Rule Updated Successfully.");
            }
            else ConsoleScreen.Warning("Operation Cancelled.");
            ConsoleScreen.Pause();
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    private void DeletePolicy()
    {
        try
        {
            ConsoleScreen.Header("DELETE POLICY RULE");
            ShowPoliciesPaged("");
            ShowInputNote();
            int id = ConsoleScreen.ReadInt("Enter Policy ID to Delete");

            PolicyRule? target = null;
            for (int i = 0; i < DataStore.Policies.Count; i++)
                if (DataStore.Policies[i].PolicyId == id) { target = DataStore.Policies[i]; break; }

            if (target == null) { ConsoleScreen.Error("Policy ID not found."); ConsoleScreen.Pause(); return; }

            ConsoleScreen.Table("DELETE PREVIEW",
                new[] { "Policy ID", "Policy Type", "Rule No.", "Rule Text" },
                new List<string[]> { new[] { target.PolicyId.ToString(), target.PolicyType, target.RuleNumber.ToString(), target.RuleText } });

            if (ConsoleScreen.Confirm("Are you sure you want to DELETE this policy rule?"))
            {
                _service.DeletePolicy(id);
                ConsoleScreen.Success("Policy Rule Deleted Successfully.");
            }
            else ConsoleScreen.Warning("Operation Cancelled.");
            ConsoleScreen.Pause();
        }
        catch (GoBackException) { ConsoleScreen.Warning("Operation Cancelled"); ConsoleScreen.Pause(); }
    }

    // ─────────────────────────────────────────────
    //  REPORTS MENU  (Revenue Report + Audit Log)
    // ─────────────────────────────────────────────

    private void ReportsMenu()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("REPORTS");
            string choice = ConsoleScreen.Menu("REPORTS", new[] { "1. Revenue Report", "2. Audit Log", "0. Back" });
            switch (choice)
            {
                case "1": RevenueReport(); break;
                case "2": AuditLog();      break;
                case "0": back = true;     break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void RevenueReport()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("REVENUE REPORT");
            string choice = ConsoleScreen.Menu("REVENUE REPORT", new[] { "1. View Report", "2. Download Report", "0. Back" });
            switch (choice)
            {
                case "1":
                    decimal total  = _service.TotalRevenue();
                    decimal refund = _service.TotalRefund();
                    AnsiConsole.Write(new Panel(
                        $"[bold cyan]Total Revenue :[/] {FormattingHelper.Currency(total)}\n" +
                        $"[bold cyan]Total Refund  :[/] {FormattingHelper.Currency(refund)}\n" +
                        $"[bold green]Net Revenue   :[/] {FormattingHelper.Currency(total - refund)}"
                    ) { Header = new PanelHeader("[yellow]Revenue Summary[/]"), Border = BoxBorder.Rounded });
                    ConsoleScreen.Pause();
                    break;
                case "2":
                    string dc = ConsoleScreen.Menu("Download Revenue Report", new[] { "1. DOC (Word-compatible)", "2. CSV", "3. TXT", "0. Back" });
                    if (dc == "0") break;
                    string rMode = dc == "1" ? "DOC" : dc == "2" ? "CSV" : "TXT";
                    string rFile = _service.DownloadRevenueReport(rMode);
                    ConsoleScreen.Success($"Revenue Report Downloaded Successfully!\nFormat : {rMode}\nFile   : {rFile}\n\n[grey]File Explorer will open to show the saved file.[/]");
                    ConsoleScreen.Pause();
                    break;
                case "0": back = true; break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private void AuditLog()
    {
        bool back = false;
        while (!back)
        {
            ConsoleScreen.Header("AUDIT LOG");
            string choice = ConsoleScreen.Menu("AUDIT LOG", new[] { "1. View Audit Logs", "2. Download Audit Logs", "0. Back" });
            switch (choice)
            {
                case "1": PagedAuditLogs(); break;
                case "2":
                    string dc = ConsoleScreen.Menu("Download Audit Logs", new[] { "1. DOC (Word-compatible)", "2. CSV", "3. TXT", "0. Back" });
                    if (dc == "0") break;
                    string aMode = dc == "1" ? "DOC" : dc == "2" ? "CSV" : "TXT";
                    string aFile = _service.DownloadAuditLogs(aMode);
                    ConsoleScreen.Success($"Audit Log Downloaded Successfully!\nFormat : {aMode}\nFile   : {aFile}\n\n[grey]File Explorer will open to show the saved file.[/]");
                    ConsoleScreen.Pause();
                    break;
                case "0": back = true; break;
                default:  ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    // ─────────────────────────────────────────────
    //  PAGINATED TABLE WRAPPERS
    // ─────────────────────────────────────────────

    private void PagedBookings(string title, string filter)
    {
        var rows = new List<string[]>();
        for (int i = 0; i < DataStore.Bookings.Count; i++)
        {
            var b = DataStore.Bookings[i];
            if (filter == string.Empty || b.Status == filter)
                rows.Add(new[] { "B" + b.BookingId, b.ClientName, b.EventName, b.VenueName, b.EventDate.ToString("dd-MM-yyyy"), b.Hours + " hr(s)", FormattingHelper.Currency(b.GrandTotal), b.PaymentStatus, b.Status });
        }
        ConsoleScreen.PaginatedTable(title, new[] { "Booking ID", "Client Name", "Event Name", "Venue", "Event Date", "Hours", "Total", "Payment Status", "Booking Status" }, rows);
    }

    private void PagedRefunds(string title, string filter)
    {
        var rows = new List<string[]>();
        for (int i = 0; i < DataStore.Refunds.Count; i++)
            if (filter == string.Empty || DataStore.Refunds[i].Status == filter)
                rows.Add(new[] { "R" + DataStore.Refunds[i].RefundId, "B" + DataStore.Refunds[i].BookingId, DataStore.Refunds[i].ClientName, DataStore.Refunds[i].EventName, FormattingHelper.Currency(DataStore.Refunds[i].RefundAmount), DataStore.Refunds[i].Reason, DataStore.Refunds[i].RequestDate.ToString("dd-MM-yyyy"), DataStore.Refunds[i].Status });
        ConsoleScreen.PaginatedTable(title, new[] { "Refund ID", "Booking ID", "Client Name", "Event Name", "Amount", "Reason", "Request Date", "Status" }, rows);
    }

    private void PagedAuditLogs()
    {
        var rows = new List<string[]>();
        for (int i = 0; i < DataStore.AuditLogs.Count; i++)
            rows.Add(new[] { "L" + DataStore.AuditLogs[i].LogId.ToString("000"), DataStore.AuditLogs[i].User, DataStore.AuditLogs[i].Action, DataStore.AuditLogs[i].DateTime.ToString("dd-MM-yyyy hh:mm tt") });
        ConsoleScreen.PaginatedTable("AUDIT LOGS", new[] { "Log ID", "User", "Action", "Date & Time" }, rows);
    }

    // ─────────────────────────────────────────────
    //  TABLE HELPERS  (non-paged, used inline)
    // ─────────────────────────────────────────────

    private void TableClientsPaged()
    {
        List<string[]> rows = new List<string[]>();
        for (int i = 0; i < DataStore.Clients.Count; i++)
            rows.Add(new[] { DataStore.Clients[i].ClientId.ToString(), DataStore.Clients[i].Name, DataStore.Clients[i].CompanyName, DataStore.Clients[i].Email, DataStore.Clients[i].Mobile, DataStore.Clients[i].City });
        ConsoleScreen.PaginatedTable("CLIENT DETAILS", new[] { "Client ID", "Client Name", "Company Name", "Email", "Mobile", "City" }, rows);
    }

    private void TableVendorsPaged()
    {
        List<string[]> rows = new List<string[]>();
        for (int i = 0; i < DataStore.Vendors.Count; i++)
            rows.Add(new[] { "V" + DataStore.Vendors[i].VendorId.ToString("000"), DataStore.Vendors[i].VendorName, DataStore.Vendors[i].ServiceType, DataStore.Vendors[i].ContactNumber, FormattingHelper.Currency(DataStore.Vendors[i].Charge), DataStore.Vendors[i].AvailabilityStatus });
        ConsoleScreen.PaginatedTable("AVAILABLE VENDORS", new[] { "Vendor ID", "Vendor Name", "Service Type", "Contact Number", "Charge", "Availability" }, rows);
    }

    private void TableEventTypes(bool pause)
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

    private void TableBookings(string title, string filter, bool pause)
    {
        List<string[]> rows = new List<string[]>();
        for (int i = 0; i < DataStore.Bookings.Count; i++)
        {
            var b = DataStore.Bookings[i];
            if (filter == string.Empty || b.Status == filter)
                rows.Add(new[] { "B" + b.BookingId, b.ClientName, b.EventName, b.VenueName, b.EventDate.ToString("dd-MM-yyyy"), b.Hours + " hr(s)", FormattingHelper.Currency(b.BaseAmount), FormattingHelper.Currency(b.GstAmount), FormattingHelper.Currency(b.GrandTotal), b.PaymentStatus, b.Status });
        }
        ConsoleScreen.Table(title, new[] { "Booking ID", "Client Name", "Event Name", "Venue", "Event Date", "Hours", "Base Price", "GST", "Total", "Payment Status", "Booking Status" }, rows);
        if (pause) ConsoleScreen.Pause();
    }

    private void TableRefunds(string title, string filter, bool pause)
    {
        List<string[]> rows = new List<string[]>();
        for (int i = 0; i < DataStore.Refunds.Count; i++)
            if (filter == string.Empty || DataStore.Refunds[i].Status == filter)
                rows.Add(new[] { "R" + DataStore.Refunds[i].RefundId, "B" + DataStore.Refunds[i].BookingId, DataStore.Refunds[i].ClientName, DataStore.Refunds[i].EventName, FormattingHelper.Currency(DataStore.Refunds[i].RefundAmount), DataStore.Refunds[i].Reason, DataStore.Refunds[i].RequestDate.ToString("dd-MM-yyyy"), DataStore.Refunds[i].Status });
        ConsoleScreen.Table(title, new[] { "Refund ID", "Booking ID", "Client Name", "Event Name", "Amount", "Reason", "Request Date", "Status" }, rows);
        if (pause) ConsoleScreen.Pause();
    }
}
