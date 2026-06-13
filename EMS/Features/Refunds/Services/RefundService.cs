using EMS.Features.Refunds.Models;
using EMS.Features.Refunds.Repositories;

namespace EMS.Features.Refunds.Services;

public class RefundService
{
    private readonly RefundRepository _repository = new RefundRepository();
    public List<RefundRequest> GetAllRefunds()
    {
        return _repository.GetAll();
    }
}
