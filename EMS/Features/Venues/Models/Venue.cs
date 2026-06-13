namespace EMS.Features.Venues.Models;

public class Venue
{
    public int VenueId { get; set; }
    public string VenueName { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string Location { get; set; } = string.Empty;   // Address / Location
    public string BookingStatus { get; set; } = "Available"; // "Available" | "Booked"
    public string AssignedEvent { get; set; } = string.Empty;
    public DateTime AssignedEventDate { get; set; }
    public DateTime? BookedDate { get; set; }  // Date on which the venue is booked
    public decimal PricePerHour { get; set; }
}
