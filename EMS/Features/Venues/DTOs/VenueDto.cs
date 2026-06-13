namespace EMS.Features.Venues.DTOs;

public class VenueDto
{
    public string VenueName { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string Location { get; set; } = string.Empty;
}
