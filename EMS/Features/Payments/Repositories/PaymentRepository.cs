using EMS.Features.Payments.Models;
using EMS.Infrastructure.Database;
using EMS.Infrastructure.StoredProcedures;

namespace EMS.Features.Payments.Repositories;

public class PaymentRepository
{
    private readonly PaymentStoredProcedureRepository _storedProcedures = new PaymentStoredProcedureRepository();

    public async Task<List<Payment>> GetAllAsync()
    {
        try
        {
            return await _storedProcedures.GetAllPaymentsAsync();
        }
        catch
        {
            return DataStore.Payments;
        }
    }

    public List<Payment> GetAll()
    {
        return GetAllAsync().GetAwaiter().GetResult();
    }
}
