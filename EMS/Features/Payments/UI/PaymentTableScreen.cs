using EMS.Features.Payments.Services;
using EMS.Utilities;

namespace EMS.Features.Payments.UI;

public class PaymentTableScreen
{
    private readonly PaymentService _service = new PaymentService();
    public void Show()
    {
        List<string[]> rows = new List<string[]>();
        var payments = _service.GetAllPayments();
        for (int i = 0; i < payments.Count; i++) rows.Add(new[] { payments[i].ClientName, payments[i].EventName, payments[i].Amount.ToString(), payments[i].Status });
        ConsoleScreen.Table("Payments", new[] { "Client", "Event", "Amount", "Status" }, rows);
    }
}
