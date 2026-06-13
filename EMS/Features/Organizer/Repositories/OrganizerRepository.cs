using EMS.Features.Events.Models;
using EMS.Infrastructure.Database;
using EMS.Infrastructure.StoredProcedures;

namespace EMS.Features.Organizer.Repositories;

public class OrganizerRepository
{
    private readonly EventStoredProcedureRepository _storedProcedures = new EventStoredProcedureRepository();

    public async Task<List<EventItem>> GetEventsAsync()
    {
        try
        {
            return await _storedProcedures.GetAllEventsAsync();
        }
        catch
        {
            return DataStore.Events;
        }
    }

    public List<EventItem> GetEvents()
    {
        return GetEventsAsync().GetAwaiter().GetResult();
    }
}
