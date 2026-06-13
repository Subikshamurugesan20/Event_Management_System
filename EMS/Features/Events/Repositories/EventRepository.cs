using EMS.Features.Events.Models;
using EMS.Infrastructure.Database;
using EMS.Infrastructure.StoredProcedures;

namespace EMS.Features.Events.Repositories;

public class EventRepository
{
    private readonly EventStoredProcedureRepository _storedProcedures = new EventStoredProcedureRepository();

    public async Task<List<EventItem>> GetAllAsync()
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

    public List<EventItem> GetAll()
    {
        return GetAllAsync().GetAwaiter().GetResult();
    }
}
