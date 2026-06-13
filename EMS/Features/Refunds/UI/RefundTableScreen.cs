using EMS.Features.Refunds.Services;
using EMS.Utilities;

namespace EMS.Features.Refunds.UI;

public class RefundTableScreen
{
    private readonly RefundService _service = new RefundService();
    public void Show()
    {
        List<string[]> rows = new List<string[]>();
        var refunds = _service.GetAllRefunds();
        for (int i = 0; i < refunds.Count; i++) rows.Add(new[] { refunds[i].ClientName, refunds[i].EventName, refunds[i].RefundAmount.ToString(), refunds[i].Reason, refunds[i].Status });
        ConsoleScreen.Table("Refund Requests", new[] { "Client", "Event", "Amount", "Reason", "Status" }, rows);
    }
}
