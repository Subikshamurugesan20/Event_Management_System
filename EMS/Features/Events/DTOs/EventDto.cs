namespace EMS.Features.Events.DTOs;

public class EventDto
{
    public string EventName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
}
