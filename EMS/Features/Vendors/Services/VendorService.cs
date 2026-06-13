using EMS.Features.Vendors.Models;
using EMS.Features.Vendors.Repositories;

namespace EMS.Features.Vendors.Services;

public class VendorService
{
    private readonly VendorRepository _repository = new VendorRepository();
    public List<Vendor> GetAllVendors()
    {
        return _repository.GetAll();
    }
}
