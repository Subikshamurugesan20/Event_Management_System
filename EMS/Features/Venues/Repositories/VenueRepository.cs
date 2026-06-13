using EMS.Features.Venues.Models;
using EMS.Infrastructure.Database;
using EMS.Infrastructure.StoredProcedures;

namespace EMS.Features.Venues.Repositories;

public class VenueRepository
{
    private readonly VenueStoredProcedureRepository _storedProcedures = new VenueStoredProcedureRepository();

    public async Task<List<Venue>> GetAllAsync()
    {
        try
        {
            return await _storedProcedures.GetAllVenuesAsync();
        }
        catch
        {
            return DataStore.Venues;
        }
    }

    public List<Venue> GetAll()
    {
        return GetAllAsync().GetAwaiter().GetResult();
    }
}
