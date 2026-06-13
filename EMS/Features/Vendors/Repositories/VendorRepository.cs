using EMS.Features.Vendors.Models;
using EMS.Infrastructure.Database;
using EMS.Infrastructure.StoredProcedures;

namespace EMS.Features.Vendors.Repositories;

public class VendorRepository
{
    private readonly VendorStoredProcedureRepository _storedProcedures = new VendorStoredProcedureRepository();

    public async Task<List<Vendor>> GetAllAsync()
    {
        try
        {
            return await _storedProcedures.GetAllVendorsAsync();
        }
        catch
        {
            return DataStore.Vendors;
        }
    }

    public List<Vendor> GetAll()
    {
        return GetAllAsync().GetAwaiter().GetResult();
    }
}
