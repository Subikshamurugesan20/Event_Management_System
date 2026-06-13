using EMS.Features.Vendors.Services;
using EMS.Utilities;

namespace EMS.Features.Vendors.UI;

public class VendorTableScreen
{
    private readonly VendorService _service = new VendorService();
    public void Show()
    {
        List<string[]> rows = new List<string[]>();
        var vendors = _service.GetAllVendors();
        for (int i = 0; i < vendors.Count; i++) rows.Add(new[] { vendors[i].VendorName, vendors[i].ServiceType, vendors[i].ContactNumber, vendors[i].Charge.ToString(), vendors[i].AvailabilityStatus });
        ConsoleScreen.Table("Vendors", new[] { "Vendor Name", "Service", "Contact", "Charge", "Status" }, rows);
    }
}
