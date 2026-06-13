namespace EMS.Features.Events.Models;

public class EventItem
{
    public int EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string VenueName { get; set; } = string.Empty;
    public string VendorName { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public int AvailableSlots { get; set; }

    // Status is auto-derived from EventDate; stored for caching only
    public string Status
    {
        get => EventDate.Date >= DateTime.Today ? "Upcoming" : "Completed";
        set { /* intentionally ignored – status is automatic */ }
    }
}

public class EventCategory
{
    public int EventCategoryId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal HourlyPrice { get; set; }
    public decimal GstPercentage { get; set; } = 5m;

    // Legacy – base price is now hourly price alias for display
    public decimal BasePrice
    {
        get => HourlyPrice;
        set => HourlyPrice = value;
    }
}
