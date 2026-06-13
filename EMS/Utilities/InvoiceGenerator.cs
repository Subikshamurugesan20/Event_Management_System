namespace EMS.Utilities;

public static class InvoiceGenerator
{
    public static string GenerateTextInvoice(string bookingId, string clientName, string eventName, decimal amount)
    {
        return FileHelper.SaveLines(Path.Combine("Assets", "Exports", "Invoices"), "Invoice_" + bookingId + ".txt", new[] { "Invoice", "Booking: " + bookingId, "Client: " + clientName, "Event: " + eventName, "Amount: " + amount });
    }
}
