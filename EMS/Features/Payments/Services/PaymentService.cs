using EMS.Features.Payments.Models;
using EMS.Features.Payments.Repositories;

namespace EMS.Features.Payments.Services;

public class PaymentService
{
    private readonly PaymentRepository _repository = new PaymentRepository();
    public List<Payment> GetAllPayments()
    {
        return _repository.GetAll();
    }
}
