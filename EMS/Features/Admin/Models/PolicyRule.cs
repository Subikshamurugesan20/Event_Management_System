namespace EMS.Features.Admin.Models;

public class PolicyRule
{
    public int PolicyId { get; set; }
    public string PolicyType { get; set; } = string.Empty; // "Booking" | "Payment" | "Cancellation" | "Refund"
    public int RuleNumber { get; set; }
    public string RuleText { get; set; } = string.Empty;
}
