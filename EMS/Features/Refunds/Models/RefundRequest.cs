namespace EMS.Features.Refunds.Models;
public class RefundRequest 
{ 
    public int RefundId { get; set; } 
    public int BookingId { get; set; } 
    public string ClientName { get; set; } = string.Empty;
    public string EventName { get; set; } = string.Empty; 
    public decimal RefundAmount { get; set; } 
    public string Reason { get; set; } = string.Empty; 
    public DateTime RequestDate { get; set; }
    public string Status { get; set; } = "Pending";
}
