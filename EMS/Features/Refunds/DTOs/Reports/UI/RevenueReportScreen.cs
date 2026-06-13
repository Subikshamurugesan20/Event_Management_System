using EMS.Features.Reports.Services;
using EMS.Utilities;

namespace EMS.Features.Reports.UI;

public class RevenueReportScreen
{
    private readonly RevenueReportService _service = new RevenueReportService();
    public void Show()
    {
        ConsoleScreen.Table("Revenue Report", new[] { "Metric", "Amount" }, new List<string[]> { new[] { "Total Revenue", _service.CalculateRevenue().ToString() } });
    }
}
