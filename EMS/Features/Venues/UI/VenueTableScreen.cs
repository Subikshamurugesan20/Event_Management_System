using EMS.Features.Venues.Services;
using EMS.Utilities;

namespace EMS.Features.Venues.UI;

public class VenueTableScreen
{
    private readonly VenueService _service = new VenueService();
    public void Show()
    {
        List<string[]> rows = new List<string[]>();
        var venues = _service.GetAllVenues();
        for (int i = 0; i < venues.Count; i++) rows.Add(new[] { venues[i].VenueName, venues[i].Capacity.ToString(), venues[i].Location, venues[i].BookingStatus });
        ConsoleScreen.Table("Venues", new[] { "Venue Name", "Capacity", "Location", "Booking Status" }, rows);
    }
}
