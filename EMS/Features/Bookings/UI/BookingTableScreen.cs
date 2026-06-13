using System;
using System.Collections.Generic;
using EMS.Features.Bookings.Services;
using EMS.Utilities;

namespace EMS.Features.Bookings.UI;

public class BookingTableScreen
{
    private readonly BookingService _service = new BookingService();
    public void Show()
    {
        List<string[]> rows = new List<string[]>();
        var bookings = _service.GetAllBookings();
        for (int i = 0; i < bookings.Count; i++) rows.Add(new[] 
        {
            bookings[i].ClientName, bookings[i].EventName, bookings[i].VenueName, bookings[i].Status });
        ConsoleScreen.Table("Bookings", new[] 
        {
            "Client", "Event", "Venue", "Status" }, rows);
    }
}
