using System;
using System.Collections.Generic;
namespace EMS.Features.Bookings.DTOs;

public class BookingDto
{
    public string ClientName { get; set; } = string.Empty;
    public string EventName { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
}
