using EMS.Infrastructure.Database;

namespace EMS.Utilities;

public static class ReportGenerator
{
    public static string ExportRevenueReport()
    {
        decimal total = 0;
        for (int i = 0; i < DataStore.Payments.Count; i++) if (DataStore.Payments[i].Status == "Paid") total += DataStore.Payments[i].Amount;
        return FileHelper.SaveLines(Path.Combine("Assets", "Exports", "ReportExporters"), "RevenueReport.txt", new[] { "Revenue Report", "Total Revenue: " + total });
    }
}
