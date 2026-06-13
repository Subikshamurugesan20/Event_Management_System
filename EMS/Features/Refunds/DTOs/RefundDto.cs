namespace EMS.Features.Refunds.DTOs;

public class RefundDto
{
    public int BookingId { get; set; }
    public string Reason { get; set; } = string.Empty;
}
