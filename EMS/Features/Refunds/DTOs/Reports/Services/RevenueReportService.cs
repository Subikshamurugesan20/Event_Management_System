using EMS.Infrastructure.Database;
using EMS.Utilities;

namespace EMS.Features.Reports.Services;

public class RevenueReportService
{
    public decimal CalculateRevenue()
    {
        decimal total = 0;
        for (int i = 0; i < DataStore.Payments.Count; i++) if (DataStore.Payments[i].Status == "Paid") total += DataStore.Payments[i].Amount;
        return total;
    }

    public string Download()
    {
        return ReportGenerator.ExportRevenueReport();
    }
}
