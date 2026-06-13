using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using EMS.Infrastructure.Database;
using EMS.Features.Events.Models;
using EMS.Features.Bookings.Models;
using EMS.Features.Payments.Models;
using EMS.Features.Refunds.Models;
using EMS.Features.AuditLogs.Services;

namespace EMS.Features.Admin.Services;

public class AdminService
{
    // ─────────────────────────────────────────────
    //  EVENT TYPE MANAGEMENT
    // ─────────────────────────────────────────────

    public void AddEventType(string name, string description, decimal hourlyPrice, decimal gstPercentage)
    {
        DataStore.EventCategories.Add(new EventCategory
        {
            EventCategoryId = DataStore.EventCategories.Count + 1,
            EventType       = name,
            Description     = description,
            HourlyPrice     = hourlyPrice,
            GstPercentage   = gstPercentage
        });
        AddLog("Event Type Added: " + name);
    }

    public void EditEventType(int id, string name, string description, decimal hourlyPrice, decimal gstPercentage)
    {
        for (int i = 0; i < DataStore.EventCategories.Count; i++)
        {
            if (DataStore.EventCategories[i].EventCategoryId == id)
            {
                DataStore.EventCategories[i].EventType     = name;
                DataStore.EventCategories[i].Description   = description;
                DataStore.EventCategories[i].HourlyPrice   = hourlyPrice;
                DataStore.EventCategories[i].GstPercentage = gstPercentage;
                AddLog("Event Type Updated: " + name);
                return;
            }
        }
    }

    public void DeleteEventType(int id)
    {
        for (int i = 0; i < DataStore.EventCategories.Count; i++)
        {
            if (DataStore.EventCategories[i].EventCategoryId == id)
            {
                AddLog("Event Type Deleted: " + DataStore.EventCategories[i].EventType);
                DataStore.EventCategories.RemoveAt(i);
                return;
            }
        }
    }

    // ─────────────────────────────────────────────
    //  BOOKING STATUS
    // ─────────────────────────────────────────────

    public string UpdateBookingStatus(int id, string newStatus)
    {
        for (int i = 0; i < DataStore.Bookings.Count; i++)
        {
            if (DataStore.Bookings[i].BookingId == id)
            {
                // Guard: Cannot mark Completed unless fully paid
                if (newStatus == "Completed" && DataStore.Bookings[i].PaymentStatus != "Fully Paid")
                    return "Cannot mark as Completed – Full Payment has not been received yet.";

                DataStore.Bookings[i].Status = newStatus;

                // Automation: Advance Payment received → Confirmed (Advance Payment Paid)
                // Already handled in ClientService, but guard here too
                AddLog("Booking Status Updated to: " + newStatus);
                return string.Empty;
            }
        }
        return "Booking not found.";
    }

    // ─────────────────────────────────────────────
    //  PAYMENT STATUS
    // ─────────────────────────────────────────────

    public void UpdatePaymentStatus(int id, string status)
    {
        for (int i = 0; i < DataStore.Payments.Count; i++)
        {
            if (DataStore.Payments[i].PaymentId == id)
            {
                DataStore.Payments[i].Status = status;
                AddLog("Payment Updated");
                return;
            }
        }
    }

    // ─────────────────────────────────────────────
    //  REFUND
    // ─────────────────────────────────────────────

    public void ProcessRefund(int id, string status)
    {
        for (int i = 0; i < DataStore.Refunds.Count; i++)
        {
            if (DataStore.Refunds[i].RefundId == id)
            {
                DataStore.Refunds[i].Status = status;
                AddLog("Refund " + status);
                return;
            }
        }
    }

    // ─────────────────────────────────────────────
    //  REPORTS
    // ─────────────────────────────────────────────

    public decimal TotalRevenue() { decimal total = 0; for (int i = 0; i < DataStore.Payments.Count; i++) if (DataStore.Payments[i].Status == "Paid") total += DataStore.Payments[i].Amount; return total; }
    public decimal TotalRefund()  { decimal total = 0; for (int i = 0; i < DataStore.Refunds.Count; i++)  if (DataStore.Refunds[i].Status  == "Approved") total += DataStore.Refunds[i].RefundAmount; return total; }

    public string DownloadRevenueReport(string mode)
    {
        Directory.CreateDirectory(Path.Combine("Assets", "Exports", "ReportExporters"));
        string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
        string file;

        if (mode.Equals("DOC", StringComparison.OrdinalIgnoreCase))
        {
            file = Path.Combine("Assets", "Exports", "ReportExporters", "RevenueReport_" + timestamp + ".doc");
            decimal total   = TotalRevenue();
            decimal refund  = TotalRefund();
            decimal net     = total - refund;
            string  genDate = DateTime.Now.ToString("dd-MM-yyyy hh:mm tt");

            var sb = new StringBuilder();
            sb.AppendLine("<html><head><meta charset='utf-8'>");
            sb.AppendLine("<style>body{font-family:Calibri,sans-serif;margin:40px;}h1{color:#2E4057;}h2{color:#3A7CA5;}table{border-collapse:collapse;width:100%;}th{background:#2E4057;color:#fff;padding:8px 12px;text-align:left;}td{padding:7px 12px;border:1px solid #ccc;}tr:nth-child(even){background:#f2f2f2;}.total{font-weight:bold;color:#1B5E20;font-size:1.1em;}</style>");
            sb.AppendLine("</head><body>");
            sb.AppendLine("<h1>&#128200; CEMS Revenue Report</h1>");
            sb.AppendLine($"<p><strong>Generated On:</strong> {genDate} &nbsp;|&nbsp; <strong>Prepared By:</strong> Admin</p><hr/>");
            sb.AppendLine("<h2>Summary</h2>");
            sb.AppendLine("<table><tr><th>Description</th><th>Amount (&#8377;)</th></tr>");
            sb.AppendLine($"<tr><td>Total Revenue Collected</td><td>&#8377; {total:N2}</td></tr>");
            sb.AppendLine($"<tr><td>Total Refunds Issued</td><td>&#8377; {refund:N2}</td></tr>");
            sb.AppendLine($"<tr class='total'><td><strong>Net Revenue</strong></td><td><strong>&#8377; {net:N2}</strong></td></tr>");
            sb.AppendLine("</table>");
            sb.AppendLine("<h2>Payment Breakdown</h2>");
            sb.AppendLine("<table><tr><th>Payment ID</th><th>Booking ID</th><th>Client</th><th>Event</th><th>Amount (&#8377;)</th><th>Date</th><th>Status</th></tr>");
            for (int i = 0; i < DataStore.Payments.Count; i++)
            {
                var p = DataStore.Payments[i];
                sb.AppendLine($"<tr><td>P{p.PaymentId}</td><td>B{p.BookingId}</td><td>{p.ClientName}</td><td>{p.EventName}</td><td>&#8377; {p.Amount:N2}</td><td>{p.PaymentDate:dd-MM-yyyy}</td><td>{p.Status}</td></tr>");
            }
            sb.AppendLine("</table>");
            sb.AppendLine("<h2>Refund Breakdown</h2>");
            sb.AppendLine("<table><tr><th>Refund ID</th><th>Booking ID</th><th>Client</th><th>Event</th><th>Amount (&#8377;)</th><th>Reason</th><th>Status</th></tr>");
            for (int i = 0; i < DataStore.Refunds.Count; i++)
            {
                var r = DataStore.Refunds[i];
                sb.AppendLine($"<tr><td>R{r.RefundId}</td><td>B{r.BookingId}</td><td>{r.ClientName}</td><td>{r.EventName}</td><td>&#8377; {r.RefundAmount:N2}</td><td>{r.Reason}</td><td>{r.Status}</td></tr>");
            }
            sb.AppendLine("</table>");
            sb.AppendLine("<hr/><p style='color:grey;font-size:0.85em;'>This report was auto-generated by the Corporate Event Management System (CEMS).</p>");
            sb.AppendLine("</body></html>");
            File.WriteAllText(file, sb.ToString(), Encoding.UTF8);
        }
        else if (mode.Equals("CSV", StringComparison.OrdinalIgnoreCase))
        {
            file = Path.Combine("Assets", "Exports", "ReportExporters", "RevenueReport_" + timestamp + ".csv");
            var lines = new List<string> { "Description,Amount" };
            lines.Add("Total Revenue," + TotalRevenue());
            lines.Add("Total Refund," + TotalRefund());
            lines.Add("Net Revenue," + (TotalRevenue() - TotalRefund()));
            File.WriteAllLines(file, lines, Encoding.UTF8);
        }
        else
        {
            file = Path.Combine("Assets", "Exports", "ReportExporters", "RevenueReport_" + timestamp + ".txt");
            File.WriteAllLines(file, new[]
            {
                "===== CEMS REVENUE REPORT =====",
                "Generated : " + DateTime.Now.ToString("dd-MM-yyyy hh:mm tt"),
                "",
                "Total Revenue : " + TotalRevenue().ToString("N2"),
                "Total Refund  : " + TotalRefund().ToString("N2"),
                "Net Revenue   : " + (TotalRevenue() - TotalRefund()).ToString("N2")
            }, Encoding.UTF8);
        }

        AddLog("Revenue Report Downloaded – Format: " + mode.ToUpper());
        OpenInExplorer(file);
        return file;
    }

    public string DownloadAuditLogs(string mode)
    {
        Directory.CreateDirectory(Path.Combine("Assets", "Exports", "AuditLogs"));
        string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
        string file;

        if (mode.Equals("DOC", StringComparison.OrdinalIgnoreCase))
        {
            file = Path.Combine("Assets", "Exports", "AuditLogs", "AuditLogs_" + timestamp + ".doc");
            string genDate = DateTime.Now.ToString("dd-MM-yyyy hh:mm tt");
            var sb = new StringBuilder();
            sb.AppendLine("<html><head><meta charset='utf-8'>");
            sb.AppendLine("<style>body{font-family:Calibri,sans-serif;margin:40px;}h1{color:#2E4057;}h2{color:#3A7CA5;}table{border-collapse:collapse;width:100%;}th{background:#2E4057;color:#fff;padding:8px 12px;text-align:left;}td{padding:7px 12px;border:1px solid #ccc;}tr:nth-child(even){background:#f2f2f2;}</style>");
            sb.AppendLine("</head><body>");
            sb.AppendLine("<h1>&#128196; CEMS Audit Log Report</h1>");
            sb.AppendLine($"<p><strong>Generated On:</strong> {genDate} &nbsp;|&nbsp; <strong>Prepared By:</strong> Admin</p><hr/>");
            sb.AppendLine("<table><tr><th>Log ID</th><th>User</th><th>Action</th><th>Date &amp; Time</th></tr>");
            for (int i = 0; i < DataStore.AuditLogs.Count; i++)
            {
                var l = DataStore.AuditLogs[i];
                sb.AppendLine($"<tr><td>L{l.LogId:000}</td><td>{l.User}</td><td>{l.Action}</td><td>{l.DateTime:dd-MM-yyyy hh:mm tt}</td></tr>");
            }
            sb.AppendLine("</table>");
            sb.AppendLine("<hr/><p style='color:grey;font-size:0.85em;'>Auto-generated by CEMS Audit System.</p>");
            sb.AppendLine("</body></html>");
            File.WriteAllText(file, sb.ToString(), Encoding.UTF8);
        }
        else if (mode.Equals("CSV", StringComparison.OrdinalIgnoreCase))
        {
            file = Path.Combine("Assets", "Exports", "AuditLogs", "AuditLogs_" + timestamp + ".csv");
            var lines = new List<string> { "LogID,User,Action,DateTime" };
            for (int i = 0; i < DataStore.AuditLogs.Count; i++)
                lines.Add($"L{DataStore.AuditLogs[i].LogId:000},{DataStore.AuditLogs[i].User},{DataStore.AuditLogs[i].Action},{DataStore.AuditLogs[i].DateTime:dd-MM-yyyy hh:mm tt}");
            File.WriteAllLines(file, lines, Encoding.UTF8);
        }
        else
        {
            file = Path.Combine("Assets", "Exports", "AuditLogs", "AuditLogs_" + timestamp + ".txt");
            var lines = new List<string> { "===== CEMS AUDIT LOGS =====", "Generated: " + DateTime.Now.ToString("dd-MM-yyyy hh:mm tt"), "" };
            for (int i = 0; i < DataStore.AuditLogs.Count; i++)
                lines.Add($"[L{DataStore.AuditLogs[i].LogId:000}] {DataStore.AuditLogs[i].User,-15} | {DataStore.AuditLogs[i].Action,-40} | {DataStore.AuditLogs[i].DateTime:dd-MM-yyyy hh:mm tt}");
            File.WriteAllLines(file, lines, Encoding.UTF8);
        }

        AddLog("Audit Logs Downloaded – Format: " + mode.ToUpper());
        OpenInExplorer(file);
        return file;
    }

    /// <summary>Opens File Explorer and selects (highlights) the generated file.</summary>
    private static void OpenInExplorer(string filePath)
    {
        try
        {
            string fullPath = Path.GetFullPath(filePath);
            Process.Start(new ProcessStartInfo
            {
                FileName        = "explorer.exe",
                Arguments       = $"/select,\"{fullPath}\"",
                UseShellExecute = true
            });
        }
        catch { /* Silently ignore if explorer unavailable */ }
    }

    private void AddLog(string action)
        => DataStore.AuditLogs.Add(new AuditLogEntry { LogId = DataStore.AuditLogs.Count + 1, User = "Admin", Action = action, DateTime = DateTime.Now });

    // ─────────────────────────────────────────────
    //  POLICY MANAGEMENT
    // ─────────────────────────────────────────────

    public void AddPolicy(string policyType, int ruleNumber, string ruleText)
    {
        int newId = DataStore.Policies.Count > 0 ? DataStore.Policies[DataStore.Policies.Count - 1].PolicyId + 1 : 1;
        DataStore.Policies.Add(new EMS.Features.Admin.Models.PolicyRule
        {
            PolicyId   = newId,
            PolicyType = policyType,
            RuleNumber = ruleNumber,
            RuleText   = ruleText
        });
        AddLog($"Policy Added: [{policyType}] Rule {ruleNumber}");
    }

    public void EditPolicy(int id, int ruleNumber, string ruleText)
    {
        for (int i = 0; i < DataStore.Policies.Count; i++)
        {
            if (DataStore.Policies[i].PolicyId == id)
            {
                DataStore.Policies[i].RuleNumber = ruleNumber;
                DataStore.Policies[i].RuleText   = ruleText;
                AddLog($"Policy Updated: ID {id}");
                return;
            }
        }
    }

    public void DeletePolicy(int id)
    {
        for (int i = 0; i < DataStore.Policies.Count; i++)
        {
            if (DataStore.Policies[i].PolicyId == id)
            {
                AddLog($"Policy Deleted: ID {id} [{DataStore.Policies[i].PolicyType}] Rule {DataStore.Policies[i].RuleNumber}");
                DataStore.Policies.RemoveAt(i);
                return;
            }
        }
    }
}

