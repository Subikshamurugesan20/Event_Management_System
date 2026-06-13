namespace EMS.Features.Organizer.DTOs;

public class OrganizerEventDto
{
    public string EventName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Venue { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public int Participants { get; set; }
}
