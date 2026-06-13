namespace EMS.Features.Payments.DTOs;

public class PaymentDto
{
    public int BookingId { get; set; }
    public decimal Amount { get; set; }
    public string Method { get; set; } = string.Empty;
}
