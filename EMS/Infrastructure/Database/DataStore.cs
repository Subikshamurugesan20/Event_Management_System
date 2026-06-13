using EMS.Shared.Common;
using EMS.Features.Client.DTOs;
using EMS.Features.Events.Models;
using EMS.Features.Bookings.Models;
using EMS.Features.Payments.Models;
using EMS.Features.Refunds.Models;
using EMS.Features.Vendors.Models;
using EMS.Features.Venues.Models;
using EMS.Features.AuditLogs.Services;
using EMS.Features.Admin.Models;

namespace EMS.Infrastructure.Database;

public static class DataStore
{
    public static List<SystemUser> Users { get; } = new List<SystemUser>();
    public static List<ClientProfile> Clients { get; } = new List<ClientProfile>();
    public static List<EventCategory> EventCategories { get; } = new List<EventCategory>();
    public static List<EventItem> Events { get; } = new List<EventItem>();
    public static List<Booking> Bookings { get; } = new List<Booking>();
    public static List<Payment> Payments { get; } = new List<Payment>();
    public static List<RefundRequest> Refunds { get; } = new List<RefundRequest>();
    public static List<Vendor> Vendors { get; } = new List<Vendor>();
    public static List<Venue> Venues { get; } = new List<Venue>();
    public static List<AuditLogEntry> AuditLogs { get; } = new List<AuditLogEntry>();
    public static List<PolicyRule> Policies { get; } = new List<PolicyRule>();

    public static void Seed()
    {
        if (Users.Count > 0) return;

        // ── System Users ──────────────────────────────────────────────────────
        Users.Add(new SystemUser { UserId = 1, Name = "System Admin",   Username = "Admin",     Email = "admin@ems.local",     Mobile = "9876543200", Password = "Admin@123",     Role = "Admin" });
        Users.Add(new SystemUser { UserId = 2, Name = "Main Organizer", Username = "Organizer", Email = "organizer@ems.local", Mobile = "9876543201", Password = "Organizer@123", Role = "Organizer" });

        // ── Clients ───────────────────────────────────────────────────────────
        AddClient(1, "Subiksha",   "XYZ Pvt Ltd",        "subiksha@gmail.com", "9876543210", "subiksha", "Subiksha123");
        AddClient(2, "Arun Kumar", "Arun Corporate",     "arun@gmail.com",     "9876501234", "arun",     "Arun123");
        AddClient(3, "Rahul",      "Rahul Enterprises",  "rahul@gmail.com",    "9876502222", "Rahul",    "Rahul123");
        AddClient(4, "Priya",      "Priya Business",     "priya@gmail.com",    "9876503333", "Priya",    "Priya123");
        AddClient(5, "Meena",      "Meena Solutions",    "meena@gmail.com",    "9876504444", "Meena",    "Meena123");

        // ── Event Categories (with HourlyPrice & GstPercentage) ───────────────
        EventCategories.Add(new EventCategory { EventCategoryId = 1, EventType = "Corporate Meeting", Description = "Corporate meeting package",  HourlyPrice = 2000,  GstPercentage = 5 });
        EventCategories.Add(new EventCategory { EventCategoryId = 2, EventType = "Product Launch",    Description = "Launch event package",        HourlyPrice = 3000,  GstPercentage = 5 });
        EventCategories.Add(new EventCategory { EventCategoryId = 3, EventType = "Workshop",          Description = "Workshop package",            HourlyPrice = 2500,  GstPercentage = 5 });
        EventCategories.Add(new EventCategory { EventCategoryId = 4, EventType = "Conference",        Description = "Conference package",          HourlyPrice = 5000,  GstPercentage = 5 });

        // ── Events ────────────────────────────────────────────────────────────
        // Past date events will auto-show as "Completed"; future as "Upcoming"
        Events.Add(new EventItem { EventId = 101, EventName = "Tech Summit",    Category = "Conference",     EventDate = new DateTime(2025, 8, 15), VenueName = "Chennai Hall",         VendorName = "ABC Catering", BasePrice = 5000, AvailableSlots = 500 });
        Events.Add(new EventItem { EventId = 102, EventName = "Product Expo",   Category = "Product Launch", EventDate = new DateTime(2025, 8, 20), VenueName = "Trade Centre",         VendorName = "LightPro",     BasePrice = 3000, AvailableSlots = 300 });
        Events.Add(new EventItem { EventId = 201, EventName = "AI Conference",  Category = "Conference",     EventDate = new DateTime(2026, 8, 25), VenueName = "Chennai Trade Centre", VendorName = "SoundTech",    BasePrice = 5000, AvailableSlots = 500 });
        Events.Add(new EventItem { EventId = 202, EventName = "HR Summit",      Category = "Workshop",       EventDate = new DateTime(2026, 8, 30), VenueName = "Trade Centre",         VendorName = "StageCraft",   BasePrice = 2500, AvailableSlots = 250 });

        // ── Bookings ──────────────────────────────────────────────────────────
        // BookingId=101: Subiksha – Fully Paid
        Bookings.Add(new Booking
        {
            BookingId = 101, ClientId = 1, EventId = 201, VenueId = 101,
            ClientName = "Subiksha", EventName = "AI Conference", EventCategory = "Conference",
            BookingDate = new DateTime(2026, 7, 1), EventDate = new DateTime(2026, 8, 25),
            VenueName = "Chennai Hall", Guests = 50, Hours = 4,
            HourlyRate = 5000, GstPercentage = 5,
            BaseAmount = 20000, GstAmount = 1000, GrandTotal = 21000,
            AdvancePaid = 21000, RemainingAmount = 0,
            SpecialRequest = "LED Wall", PaymentType = "Full Payment",
            Status = "Fully Paid", PaymentStatus = "Fully Paid"
        });
        // BookingId=102: Arun Kumar – Approved (awaiting payment)
        Bookings.Add(new Booking
        {
            BookingId = 102, ClientId = 2, EventId = 102, VenueId = 102,
            ClientName = "Arun Kumar", EventName = "Product Expo", EventCategory = "Product Launch",
            BookingDate = new DateTime(2026, 7, 2), EventDate = new DateTime(2026, 8, 20),
            VenueName = "Trade Centre", Guests = 30, Hours = 3,
            HourlyRate = 3000, GstPercentage = 5,
            BaseAmount = 9000, GstAmount = 450, GrandTotal = 9450,
            AdvancePaid = 0, RemainingAmount = 9450,
            SpecialRequest = "Stage Lighting", PaymentType = "",
            Status = "Approved", PaymentStatus = "Pending"
        });
        // BookingId=103: Rahul – Pending Approval
        Bookings.Add(new Booking
        {
            BookingId = 103, ClientId = 3, EventId = 101, VenueId = 0,
            ClientName = "Rahul", EventName = "Workshop", EventCategory = "Workshop",
            BookingDate = new DateTime(2026, 7, 3), EventDate = new DateTime(2026, 8, 18),
            VenueName = "Not Assigned", Guests = 20, Hours = 2,
            HourlyRate = 2500, GstPercentage = 5,
            BaseAmount = 5000, GstAmount = 250, GrandTotal = 5250,
            AdvancePaid = 0, RemainingAmount = 5250,
            SpecialRequest = "Projector", PaymentType = "",
            Status = "Pending Approval", PaymentStatus = "Pending"
        });
        // BookingId=104: Priya – Pending Approval
        Bookings.Add(new Booking
        {
            BookingId = 104, ClientId = 4, EventId = 202, VenueId = 0,
            ClientName = "Priya", EventName = "HR Summit", EventCategory = "Workshop",
            BookingDate = new DateTime(2026, 7, 4), EventDate = new DateTime(2026, 8, 30),
            VenueName = "Not Assigned", Guests = 25, Hours = 3,
            HourlyRate = 2500, GstPercentage = 5,
            BaseAmount = 7500, GstAmount = 375, GrandTotal = 7875,
            AdvancePaid = 0, RemainingAmount = 7875,
            SpecialRequest = "Catering", PaymentType = "",
            Status = "Pending Approval", PaymentStatus = "Pending"
        });
        // BookingId=105: Meena – Advance Payment Paid
        Bookings.Add(new Booking
        {
            BookingId = 105, ClientId = 5, EventId = 101, VenueId = 103,
            ClientName = "Meena", EventName = "Tech Expo", EventCategory = "Conference",
            BookingDate = new DateTime(2026, 7, 5), EventDate = new DateTime(2026, 8, 12),
            VenueName = "Hyatt Convention", Guests = 40, Hours = 2,
            HourlyRate = 5000, GstPercentage = 5,
            BaseAmount = 10000, GstAmount = 500, GrandTotal = 10500,
            AdvancePaid = 5250, RemainingAmount = 5250,
            SpecialRequest = "Transport", PaymentType = "Advance Payment",
            Status = "Advance Payment Paid", PaymentStatus = "Advance Paid"
        });

        // ── Payments ──────────────────────────────────────────────────────────
        Payments.Add(new Payment { PaymentId = 101, BookingId = 101, ClientName = "Subiksha",   EventName = "AI Conference", Amount = 21000, PaymentDate = new DateTime(2026, 7, 1), Method = "UPI",         TransactionId = "TXN1001", Status = "Paid" });
        Payments.Add(new Payment { PaymentId = 102, BookingId = 102, ClientName = "Arun Kumar", EventName = "Product Expo",  Amount =  9450, PaymentDate = new DateTime(2026, 7, 2), Method = "Credit Card", TransactionId = "TXN1002", Status = "Pending" });
        Payments.Add(new Payment { PaymentId = 103, BookingId = 105, ClientName = "Meena",      EventName = "Tech Expo",     Amount =  5250, PaymentDate = new DateTime(2026, 7, 5), Method = "Net Banking", TransactionId = "TXN1003", Status = "Paid" });

        // ── Refunds ───────────────────────────────────────────────────────────
        Refunds.Add(new RefundRequest { RefundId = 101, BookingId = 101, ClientName = "Subiksha",   EventName = "AI Conference", RefundAmount = 5000, Reason = "Event Cancelled",  RequestDate = DateTime.Today, Status = "Pending" });
        Refunds.Add(new RefundRequest { RefundId = 102, BookingId = 102, ClientName = "Arun Kumar", EventName = "Product Expo",  RefundAmount = 2000, Reason = "Medical Reason",   RequestDate = DateTime.Today, Status = "Pending" });

        // ── Vendors ───────────────────────────────────────────────────────────
        Vendors.Add(new Vendor { VendorId = 1, VendorName = "ABC Catering", ServiceType = "Catering",     ContactNumber = "9876543210", Charge = 5000, AvailabilityStatus = "Available" });
        Vendors.Add(new Vendor { VendorId = 2, VendorName = "LightPro",     ServiceType = "Lighting",     ContactNumber = "9876501111", Charge = 7000, AvailabilityStatus = "Available" });
        Vendors.Add(new Vendor { VendorId = 3, VendorName = "SoundTech",    ServiceType = "Sound System", ContactNumber = "9876502222", Charge = 8000, AvailabilityStatus = "Available" });
        Vendors.Add(new Vendor { VendorId = 4, VendorName = "StageCraft",   ServiceType = "Stage Setup",  ContactNumber = "9876503333", Charge = 6000, AvailabilityStatus = "Available" });
        Vendors.Add(new Vendor { VendorId = 5, VendorName = "EventDecor",   ServiceType = "Decoration",   ContactNumber = "9876504444", Charge = 4000, AvailabilityStatus = "Available" });

        // ── Venues ────────────────────────────────────────────────────────────
        Venues.Add(new Venue { VenueId = 101, VenueName = "Chennai Hall",       Capacity = 500,  Location = "Anna Salai, Chennai",      BookingStatus = "Booked",    AssignedEvent = "AI Conference",  AssignedEventDate = new DateTime(2026, 8, 25), BookedDate = new DateTime(2026, 8, 25), PricePerHour = 1000m });
        Venues.Add(new Venue { VenueId = 102, VenueName = "Trade Centre",       Capacity = 1000, Location = "Nandambakkam, Chennai",    BookingStatus = "Available", PricePerHour = 1500m });
        Venues.Add(new Venue { VenueId = 103, VenueName = "Hyatt Convention",   Capacity = 800,  Location = "Teynampet, Chennai",       BookingStatus = "Available", PricePerHour = 1200m });
        Venues.Add(new Venue { VenueId = 104, VenueName = "ITC Grand Chola",    Capacity = 600,  Location = "Mount Road, Chennai",      BookingStatus = "Available", PricePerHour = 1800m });
        Venues.Add(new Venue { VenueId = 105, VenueName = "Leela Palace Hall",  Capacity = 400,  Location = "Adyar, Chennai",           BookingStatus = "Available", PricePerHour = 2000m });

        // ── Audit Logs ────────────────────────────────────────────────────────
        AuditLogs.Add(new AuditLogEntry { LogId = 1, User = "Admin",     Action = "Event Added",      DateTime = new DateTime(2026, 6, 6,  9, 30, 0) });
        AuditLogs.Add(new AuditLogEntry { LogId = 2, User = "Admin",     Action = "Booking Updated",  DateTime = new DateTime(2026, 6, 6, 10, 15, 0) });
        AuditLogs.Add(new AuditLogEntry { LogId = 3, User = "Admin",     Action = "Payment Updated",  DateTime = new DateTime(2026, 6, 6, 11,  0, 0) });
        AuditLogs.Add(new AuditLogEntry { LogId = 4, User = "Organizer", Action = "Booking Approved", DateTime = new DateTime(2026, 6, 6, 12,  0, 0) });

        // ── Policies ──────────────────────────────────────────────────────────
        Policies.Add(new PolicyRule { PolicyId = 1, PolicyType = "Booking", RuleNumber = 1, RuleText = "Booking requests are accepted only after client registration and login." });
        Policies.Add(new PolicyRule { PolicyId = 2, PolicyType = "Booking", RuleNumber = 2, RuleText = "A minimum 30% advance payment is required to confirm the booking." });
        Policies.Add(new PolicyRule { PolicyId = 3, PolicyType = "Booking", RuleNumber = 3, RuleText = "Bookings are subject to venue availability, event capacity, and organizer approval." });
        Policies.Add(new PolicyRule { PolicyId = 4, PolicyType = "Booking", RuleNumber = 4, RuleText = "Any modification to the booking must be requested at least 7 days before the event date." });
        Policies.Add(new PolicyRule { PolicyId = 5, PolicyType = "Booking", RuleNumber = 5, RuleText = "The organizer reserves the right to approve, reject, or cancel bookings that violate event policies." });

        Policies.Add(new PolicyRule { PolicyId = 6, PolicyType = "Payment", RuleNumber = 1, RuleText = "A minimum 30% advance payment is required to confirm a booking." });
        Policies.Add(new PolicyRule { PolicyId = 7, PolicyType = "Payment", RuleNumber = 2, RuleText = "The remaining 70% balance payment must be completed at least 7 days before the event date." });
        Policies.Add(new PolicyRule { PolicyId = 8, PolicyType = "Payment", RuleNumber = 3, RuleText = "A 5% GST will be applied to the total booking amount and is non-refundable." });
        Policies.Add(new PolicyRule { PolicyId = 9, PolicyType = "Payment", RuleNumber = 4, RuleText = "Payment can be made through UPI, Net Banking, Debit Card, or Credit Card." });
        Policies.Add(new PolicyRule { PolicyId = 10, PolicyType = "Payment", RuleNumber = 5, RuleText = "Failure to complete payment before the due date may result in booking suspension or cancellation." });

        Policies.Add(new PolicyRule { PolicyId = 11, PolicyType = "Cancellation", RuleNumber = 1, RuleText = "Cancellation more than 30 days before the event -> 90% refund (GST non-refundable)." });
        Policies.Add(new PolicyRule { PolicyId = 12, PolicyType = "Cancellation", RuleNumber = 2, RuleText = "Cancellation between 15-30 days before the event -> 75% refund (GST non-refundable)." });
        Policies.Add(new PolicyRule { PolicyId = 13, PolicyType = "Cancellation", RuleNumber = 3, RuleText = "Cancellation between 7-14 days before the event -> 50% refund (GST non-refundable)." });
        Policies.Add(new PolicyRule { PolicyId = 14, PolicyType = "Cancellation", RuleNumber = 4, RuleText = "Cancellation less than 7 days before the event -> No refund (0%)." });
        Policies.Add(new PolicyRule { PolicyId = 15, PolicyType = "Cancellation", RuleNumber = 5, RuleText = "Organizer cancels the event -> 100% refund of booking amount (excluding GST)." });

        Policies.Add(new PolicyRule { PolicyId = 16, PolicyType = "Refund", RuleNumber = 1, RuleText = "Cancellation more than 30 days before the event -> 90% refund (GST non-refundable)." });
        Policies.Add(new PolicyRule { PolicyId = 17, PolicyType = "Refund", RuleNumber = 2, RuleText = "Cancellation between 15-30 days before the event -> 75% refund (GST non-refundable)." });
        Policies.Add(new PolicyRule { PolicyId = 18, PolicyType = "Refund", RuleNumber = 3, RuleText = "Cancellation between 7-14 days before the event -> 50% refund (GST non-refundable)." });
        Policies.Add(new PolicyRule { PolicyId = 19, PolicyType = "Refund", RuleNumber = 4, RuleText = "Cancellation less than 7 days before the event -> No refund (0%)." });
        Policies.Add(new PolicyRule { PolicyId = 20, PolicyType = "Refund", RuleNumber = 5, RuleText = "Organizer cancels the event -> 100% refund of booking amount (excluding GST)." });
    }

    private static void AddClient(int id, string name, string company, string email, string mobile, string username, string password)
    {
        Clients.Add(new ClientProfile
        {
            ClientId   = id,
            Name       = name,
            CompanyName = company,
            Email      = email,
            Mobile     = mobile,
            City       = "Chennai",
            Username   = username
        });
        Users.Add(new SystemUser
        {
            UserId   = id + 2,
            ClientId = id,
            Name     = name,
            Username = username,
            Email    = email,
            Mobile   = mobile,
            Password = password,
            Role     = "Client"
        });
    }
}
