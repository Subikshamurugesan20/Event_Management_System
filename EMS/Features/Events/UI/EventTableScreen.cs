using EMS.Features.Events.Services;
using EMS.Utilities;

namespace EMS.Features.Events.UI;

public class EventTableScreen
{
    private readonly EventService _service = new EventService();
    public void Show()
    {
        List<string[]> rows = new List<string[]>();
        var events = _service.GetAllEvents();
        for (int i = 0; i < events.Count; i++) rows.Add(new[] { events[i].EventName, events[i].Category, events[i].EventDate.ToString("dd-MM-yyyy"), events[i].Status });
        ConsoleScreen.Table("Events", new[] { "Event Name", "Category", "Date", "Status" }, rows);
    }
}
