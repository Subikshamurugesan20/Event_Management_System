using EMS.Features.Refunds.Models;
using EMS.Infrastructure.Database;
using EMS.Infrastructure.StoredProcedures;

namespace EMS.Features.Refunds.Repositories;

public class RefundRepository
{
    private readonly RefundStoredProcedureRepository _storedProcedures = new RefundStoredProcedureRepository();

    public async Task<List<RefundRequest>> GetAllAsync()
    {
        try
        {
            return await _storedProcedures.GetAllRefundsAsync();
        }
        catch
        {
            return DataStore.Refunds;
        }
    }

    public List<RefundRequest> GetAll()
    {
        return GetAllAsync().GetAwaiter().GetResult();
    }
}
