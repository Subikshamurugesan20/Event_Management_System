using EMS.Features.AuditLogs.Services;
using EMS.Features.Events.Models;
using EMS.Features.Venues.Models;
using EMS.Infrastructure.Database;

namespace EMS.Features.Organizer.Services;

public class OrganizerService
{
    // ─────────────────────────────────────────────
    //  EVENT MANAGEMENT
    // ─────────────────────────────────────────────

    public void CreateEvent(string name, string category, DateTime date, string venue, int participants, decimal basePrice)
    {
        DataStore.Events.Add(new EventItem
        {
            EventId        = NextEventId(),
            EventName      = name,
            Category       = category,
            EventDate      = date,
            VenueName      = venue,
            VendorName     = "Not Assigned",
            BasePrice      = basePrice,
            AvailableSlots = participants
            // Status is auto-derived from EventDate; no manual assignment
        });
        AddLog("Organizer Created Event");
    }

    // Status is now AUTOMATIC – no UpdateEventStatus needed.
    // Kept for backward compatibility if called elsewhere.
    public void UpdateEventStatus(int eventId, string status)
    {
        // intentionally no-op – status auto-derived from EventDate
    }

    public void DeleteEvent(int eventId)
    {
        for (int i = 0; i < DataStore.Events.Count; i++)
        {
            if (DataStore.Events[i].EventId == eventId)
            {
                DataStore.Events.RemoveAt(i);
                AddLog("Organizer Deleted Event");
                return;
            }
        }
    }

    // ─────────────────────────────────────────────
    //  BOOKING APPROVAL / REJECTION
    // ─────────────────────────────────────────────

    /// <summary>
    /// Checks venue availability and date conflict, then approves the booking.
    /// Returns empty string on success, or an error message on conflict.
    /// </summary>
    public string ApproveBooking(int bookingId)
    {
        var booking = FindBooking(bookingId);
        if (booking == null) return "Booking not found.";

        if (booking.VenueId > 0)
        {
            // Check venue availability
            for (int i = 0; i < DataStore.Venues.Count; i++)
            {
                var venue = DataStore.Venues[i];
                if (venue.VenueId == booking.VenueId)
                {
                    if (venue.BookingStatus == "Booked")
                    {
                        // Date conflict check
                        if (venue.BookedDate.HasValue && venue.BookedDate.Value.Date == booking.EventDate.Date)
                            return $"Venue '{venue.VenueName}' is already booked on {booking.EventDate:dd-MM-yyyy}. Cannot approve.";
                        if (venue.BookingStatus == "Booked")
                            return $"Venue '{venue.VenueName}' is currently unavailable (Booked). Cannot approve.";
                    }
                    // Lock the venue
                    venue.BookingStatus       = "Booked";
                    venue.AssignedEvent       = booking.EventName;
                    venue.AssignedEventDate   = booking.EventDate;
                    venue.BookedDate          = booking.EventDate;
                    break;
                }
            }
        }

        booking.Status = "Approved";
        AddLog($"Organizer Approved Booking B{bookingId}");
        return string.Empty; // success
    }

    public void RejectBooking(int bookingId, string reason)
    {
        var booking = FindBooking(bookingId);
        if (booking == null) return;
        booking.Status = "Rejected";
        AddLog($"Organizer Rejected Booking B{bookingId}: {reason}");
    }

    // ─────────────────────────────────────────────
    //  VENDOR MANAGEMENT
    // ─────────────────────────────────────────────

    public void AssignVendor(int eventId, int vendorId)
    {
        string eventName  = FindEventName(eventId);
        DateTime eventDate = FindEventDate(eventId);
        string vendorName = string.Empty;

        for (int i = 0; i < DataStore.Vendors.Count; i++)
        {
            if (DataStore.Vendors[i].VendorId == vendorId)
            {
                DataStore.Vendors[i].AvailabilityStatus = "Assigned";
                DataStore.Vendors[i].AssignedEvent      = eventName;
                DataStore.Vendors[i].AssignedEventDate  = eventDate;
                vendorName = DataStore.Vendors[i].VendorName;
            }
        }
        for (int i = 0; i < DataStore.Events.Count; i++)
            if (DataStore.Events[i].EventId == eventId) DataStore.Events[i].VendorName = vendorName;

        AddLog("Organizer Assigned Vendor");
    }

    // ─────────────────────────────────────────────
    //  VENUE MANAGEMENT (CRUD)
    // ─────────────────────────────────────────────

    public void AssignVenue(int eventId, int venueId)
    {
        string eventName   = FindEventName(eventId);
        DateTime eventDate = FindEventDate(eventId);
        string venueName   = string.Empty;

        for (int i = 0; i < DataStore.Venues.Count; i++)
        {
            if (DataStore.Venues[i].VenueId == venueId)
            {
                DataStore.Venues[i].BookingStatus     = "Assigned";
                DataStore.Venues[i].AssignedEvent     = eventName;
                DataStore.Venues[i].AssignedEventDate = eventDate;
                venueName = DataStore.Venues[i].VenueName;
            }
        }
        for (int i = 0; i < DataStore.Events.Count; i++)
            if (DataStore.Events[i].EventId == eventId) DataStore.Events[i].VenueName = venueName;

        AddLog("Organizer Assigned Venue");
    }

    public int AddVenue(string name, int capacity, string location)
    {
        int newId = NextVenueId();
        DataStore.Venues.Add(new Venue
        {
            VenueId       = newId,
            VenueName     = name,
            Capacity      = capacity,
            Location      = location,
            BookingStatus = "Available"
        });
        AddLog($"Organizer Added Venue: {name}");
        return newId;
    }

    public string EditVenue(int venueId, string name, int capacity, string location)
    {
        for (int i = 0; i < DataStore.Venues.Count; i++)
        {
            if (DataStore.Venues[i].VenueId == venueId)
            {
                DataStore.Venues[i].VenueName = name;
                DataStore.Venues[i].Capacity  = capacity;
                DataStore.Venues[i].Location  = location;
                AddLog($"Organizer Edited Venue VN{venueId}");
                return string.Empty;
            }
        }
        return "Venue not found.";
    }

    public string DeleteVenue(int venueId)
    {
        for (int i = 0; i < DataStore.Venues.Count; i++)
        {
            if (DataStore.Venues[i].VenueId == venueId)
            {
                if (DataStore.Venues[i].BookingStatus == "Booked")
                    return "Cannot delete a venue that is currently Booked.";
                string name = DataStore.Venues[i].VenueName;
                DataStore.Venues.RemoveAt(i);
                AddLog($"Organizer Deleted Venue: {name}");
                return string.Empty;
            }
        }
        return "Venue not found.";
    }

    // ─────────────────────────────────────────────
    //  HELPERS
    // ─────────────────────────────────────────────

    private static Features.Bookings.Models.Booking? FindBooking(int bookingId)
    {
        for (int i = 0; i < DataStore.Bookings.Count; i++)
            if (DataStore.Bookings[i].BookingId == bookingId) return DataStore.Bookings[i];
        return null;
    }

    private static int NextEventId()
    {
        int max = 0;
        for (int i = 0; i < DataStore.Events.Count; i++) if (DataStore.Events[i].EventId > max) max = DataStore.Events[i].EventId;
        return max + 1;
    }

    private static int NextVenueId()
    {
        int max = 100;
        for (int i = 0; i < DataStore.Venues.Count; i++) if (DataStore.Venues[i].VenueId > max) max = DataStore.Venues[i].VenueId;
        return max + 1;
    }

    private static string FindEventName(int eventId)
    {
        for (int i = 0; i < DataStore.Events.Count; i++) if (DataStore.Events[i].EventId == eventId) return DataStore.Events[i].EventName;
        return "Unknown Event";
    }

    private static DateTime FindEventDate(int eventId)
    {
        for (int i = 0; i < DataStore.Events.Count; i++) if (DataStore.Events[i].EventId == eventId) return DataStore.Events[i].EventDate;
        return DateTime.Today;
    }

    private static void AddLog(string action)
        => DataStore.AuditLogs.Add(new AuditLogEntry { LogId = DataStore.AuditLogs.Count + 1, User = "Organizer", Action = action, DateTime = DateTime.Now });
}
