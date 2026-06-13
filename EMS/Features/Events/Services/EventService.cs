using EMS.Features.Events.Models;
using EMS.Features.Events.Repositories;

namespace EMS.Features.Events.Services;

public class EventService
{
    private readonly EventRepository _repository = new EventRepository();
    public List<EventItem> GetAllEvents()
    {
        return _repository.GetAll();
    }
}
