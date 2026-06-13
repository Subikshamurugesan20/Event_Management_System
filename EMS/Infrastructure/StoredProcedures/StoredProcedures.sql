USE EMS_DB;
GO

-- ── Users ──────────────────────────────────────────────────────────────────

CREATE OR ALTER PROCEDURE usp_User_GetAll
AS
BEGIN
    SELECT UserId, Name, Username, Email, Mobile, Password, Role, ClientId FROM EMS.Users;
END;
GO

CREATE OR ALTER PROCEDURE usp_User_GetById @UserId INT
AS
BEGIN
    SELECT UserId, Name, Username, Email, Mobile, Password, Role, ClientId FROM EMS.Users WHERE UserId = @UserId;
END;
GO

CREATE OR ALTER PROCEDURE usp_User_Login @UsernameOrEmail NVARCHAR(150), @Password NVARCHAR(100)
AS
BEGIN
    SELECT UserId, Name, Username, Email, Mobile, Password, Role, ClientId
    FROM EMS.Users
    WHERE (Username = @UsernameOrEmail OR Email = @UsernameOrEmail) AND Password = @Password;
END;
GO

CREATE OR ALTER PROCEDURE usp_User_Insert
    @Name NVARCHAR(100), @Username NVARCHAR(50), @Email NVARCHAR(150), @Mobile NVARCHAR(15),
    @Password NVARCHAR(100), @Role NVARCHAR(30), @ClientId INT = NULL
AS
BEGIN
    INSERT INTO EMS.Users (Name, Username, Email, Mobile, Password, Role, ClientId)
    VALUES (@Name, @Username, @Email, @Mobile, @Password, @Role, @ClientId);
END;
GO

CREATE OR ALTER PROCEDURE usp_User_Update
    @UserId INT, @Name NVARCHAR(100), @Email NVARCHAR(150), @Mobile NVARCHAR(15), @Password NVARCHAR(100)
AS
BEGIN
    UPDATE EMS.Users SET Name = @Name, Email = @Email, Mobile = @Mobile, Password = @Password WHERE UserId = @UserId;
END;
GO

CREATE OR ALTER PROCEDURE usp_User_Delete @UserId INT
AS
BEGIN
    DELETE FROM EMS.Users WHERE UserId = @UserId;
END;
GO


-- ── Clients ────────────────────────────────────────────────────────────────

CREATE OR ALTER PROCEDURE usp_Client_GetAll
AS
BEGIN
    SELECT ClientId, Name, CompanyName, Email, Mobile, City, Username, Password FROM EMS.Clients;
END;
GO

CREATE OR ALTER PROCEDURE usp_Client_GetById @ClientId INT
AS
BEGIN
    SELECT ClientId, Name, CompanyName, Email, Mobile, City, Username, Password FROM EMS.Clients WHERE ClientId = @ClientId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Client_Insert
    @Name NVARCHAR(100), @CompanyName NVARCHAR(120), @Email NVARCHAR(150), @Mobile NVARCHAR(15), 
    @City NVARCHAR(50), @Username NVARCHAR(50), @Password NVARCHAR(100)
AS
BEGIN
    INSERT INTO EMS.Clients (Name, CompanyName, Email, Mobile, City, Username, Password)
    VALUES (@Name, @CompanyName, @Email, @Mobile, @City, @Username, @Password);
END;
GO

CREATE OR ALTER PROCEDURE usp_Client_Update
    @ClientId INT, @Name NVARCHAR(100), @CompanyName NVARCHAR(120), @Email NVARCHAR(150), 
    @Mobile NVARCHAR(15), @City NVARCHAR(50), @Username NVARCHAR(50), @Password NVARCHAR(100)
AS
BEGIN
    UPDATE EMS.Clients 
    SET Name = @Name, CompanyName = @CompanyName, Email = @Email, Mobile = @Mobile, City = @City, Username = @Username, Password = @Password 
    WHERE ClientId = @ClientId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Client_Delete @ClientId INT
AS
BEGIN
    DELETE FROM EMS.Clients WHERE ClientId = @ClientId;
END;
GO


-- ── Organizers ─────────────────────────────────────────────────────────────

CREATE OR ALTER PROCEDURE usp_Organizer_GetAll
AS
BEGIN
    SELECT OrganizerId, Name, Username, Email, Mobile, Password FROM EMS.Organizers;
END;
GO

CREATE OR ALTER PROCEDURE usp_Organizer_GetById @OrganizerId INT
AS
BEGIN
    SELECT OrganizerId, Name, Username, Email, Mobile, Password FROM EMS.Organizers WHERE OrganizerId = @OrganizerId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Organizer_Insert
    @Name NVARCHAR(100), @Username NVARCHAR(50), @Email NVARCHAR(150), @Mobile NVARCHAR(15), @Password NVARCHAR(100)
AS
BEGIN
    INSERT INTO EMS.Organizers (Name, Username, Email, Mobile, Password) VALUES (@Name, @Username, @Email, @Mobile, @Password);
END;
GO

CREATE OR ALTER PROCEDURE usp_Organizer_Update
    @OrganizerId INT, @Name NVARCHAR(100), @Username NVARCHAR(50), @Email NVARCHAR(150), @Mobile NVARCHAR(15), @Password NVARCHAR(100)
AS
BEGIN
    UPDATE EMS.Organizers SET Name = @Name, Username = @Username, Email = @Email, Mobile = @Mobile, Password = @Password WHERE OrganizerId = @OrganizerId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Organizer_Delete @OrganizerId INT
AS
BEGIN
    DELETE FROM EMS.Organizers WHERE OrganizerId = @OrganizerId;
END;
GO


-- ── Events ─────────────────────────────────────────────────────────────────

CREATE OR ALTER PROCEDURE usp_Event_GetAll
AS
BEGIN
    SELECT EventId, EventName, EventCategory, EventDate, VenueName, VendorName, BasePrice, AvailableSlots, Status FROM EMS.Events;
END;
GO

CREATE OR ALTER PROCEDURE usp_Event_GetById @EventId INT
AS
BEGIN
    SELECT EventId, EventName, EventCategory, EventDate, VenueName, VendorName, BasePrice, AvailableSlots, Status FROM EMS.Events WHERE EventId = @EventId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Event_Insert
    @EventName NVARCHAR(150), @EventCategory NVARCHAR(100), @EventDate DATE, @VenueName NVARCHAR(150),
    @VendorName NVARCHAR(150), @BasePrice DECIMAL(12,2), @AvailableSlots INT, @Status NVARCHAR(30)
AS
BEGIN
    INSERT INTO EMS.Events (EventName, EventCategory, EventDate, VenueName, VendorName, BasePrice, AvailableSlots, Status)
    VALUES (@EventName, @EventCategory, @EventDate, @VenueName, @VendorName, @BasePrice, @AvailableSlots, @Status);
END;
GO

CREATE OR ALTER PROCEDURE usp_Event_Update
    @EventId INT, @EventName NVARCHAR(150), @EventCategory NVARCHAR(100), @EventDate DATE, @VenueName NVARCHAR(150),
    @VendorName NVARCHAR(150), @BasePrice DECIMAL(12,2), @AvailableSlots INT, @Status NVARCHAR(30)
AS
BEGIN
    UPDATE EMS.Events SET EventName = @EventName, EventCategory = @EventCategory, EventDate = @EventDate,
        VenueName = @VenueName, VendorName = @VendorName, BasePrice = @BasePrice, AvailableSlots = @AvailableSlots, Status = @Status
    WHERE EventId = @EventId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Event_Delete @EventId INT
AS
BEGIN
    DELETE FROM EMS.Events WHERE EventId = @EventId;
END;
GO


-- ── Bookings ───────────────────────────────────────────────────────────────

CREATE OR ALTER PROCEDURE usp_Booking_GetAll
AS
BEGIN
    SELECT BookingId, ClientId, EventId, VenueId, ClientName, EventName, EventCategory, BookingDate, EventDate, VenueName, Guests,
           Hours, HourlyRate, GstPercentage, BaseAmount, GstAmount, GrandTotal, AdvancePaid, RemainingAmount, PaymentType, SpecialRequest, Status, PaymentStatus,
           VenueCharges, VendorCharges
    FROM EMS.Bookings;
END;
GO

CREATE OR ALTER PROCEDURE usp_Booking_GetById @BookingId INT
AS
BEGIN
    SELECT BookingId, ClientId, EventId, VenueId, ClientName, EventName, EventCategory, BookingDate, EventDate, VenueName, Guests,
           Hours, HourlyRate, GstPercentage, BaseAmount, GstAmount, GrandTotal, AdvancePaid, RemainingAmount, PaymentType, SpecialRequest, Status, PaymentStatus,
           VenueCharges, VendorCharges
    FROM EMS.Bookings 
    WHERE BookingId = @BookingId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Booking_Insert
    @ClientId INT, @EventId INT = NULL, @VenueId INT = NULL, @ClientName NVARCHAR(100), @EventName NVARCHAR(150), @EventCategory NVARCHAR(100), @BookingDate DATE,
    @EventDate DATE, @VenueName NVARCHAR(150), @Guests INT, @Hours INT, @HourlyRate DECIMAL(12,2), @GstPercentage DECIMAL(5,2),
    @BaseAmount DECIMAL(12,2), @GstAmount DECIMAL(12,2), @GrandTotal DECIMAL(12,2), @AdvancePaid DECIMAL(12,2), @RemainingAmount DECIMAL(12,2),
    @PaymentType NVARCHAR(50), @SpecialRequest NVARCHAR(250), @Status NVARCHAR(50), @PaymentStatus NVARCHAR(50),
    @VenueCharges DECIMAL(12,2), @VendorCharges DECIMAL(12,2)
AS
BEGIN
    INSERT INTO EMS.Bookings (ClientId, EventId, VenueId, ClientName, EventName, EventCategory, BookingDate, EventDate, VenueName, Guests,
                             Hours, HourlyRate, GstPercentage, BaseAmount, GstAmount, GrandTotal, AdvancePaid, RemainingAmount, PaymentType, SpecialRequest, Status, PaymentStatus,
                             VenueCharges, VendorCharges)
    VALUES (@ClientId, @EventId, @VenueId, @ClientName, @EventName, @EventCategory, @BookingDate, @EventDate, @VenueName, @Guests,
            @Hours, @HourlyRate, @GstPercentage, @BaseAmount, @GstAmount, @GrandTotal, @AdvancePaid, @RemainingAmount, @PaymentType, @SpecialRequest, @Status, @PaymentStatus,
            @VenueCharges, @VendorCharges);
END;
GO

CREATE OR ALTER PROCEDURE usp_Booking_Update
    @BookingId INT, @ClientId INT, @EventId INT = NULL, @VenueId INT = NULL, @ClientName NVARCHAR(100), @EventName NVARCHAR(150), @EventCategory NVARCHAR(100), @BookingDate DATE,
    @EventDate DATE, @VenueName NVARCHAR(150), @Guests INT, @Hours INT, @HourlyRate DECIMAL(12,2), @GstPercentage DECIMAL(5,2),
    @BaseAmount DECIMAL(12,2), @GstAmount DECIMAL(12,2), @GrandTotal DECIMAL(12,2), @AdvancePaid DECIMAL(12,2), @RemainingAmount DECIMAL(12,2),
    @PaymentType NVARCHAR(50), @SpecialRequest NVARCHAR(250), @Status NVARCHAR(50), @PaymentStatus NVARCHAR(50),
    @VenueCharges DECIMAL(12,2), @VendorCharges DECIMAL(12,2)
AS
BEGIN
    UPDATE EMS.Bookings 
    SET ClientId = @ClientId, EventId = @EventId, VenueId = @VenueId, ClientName = @ClientName, EventName = @EventName, EventCategory = @EventCategory, BookingDate = @BookingDate, EventDate = @EventDate,
        VenueName = @VenueName, Guests = @Guests, Hours = @Hours, HourlyRate = @HourlyRate, GstPercentage = @GstPercentage, BaseAmount = @BaseAmount, GstAmount = @GstAmount,
        GrandTotal = @GrandTotal, AdvancePaid = @AdvancePaid, RemainingAmount = @RemainingAmount, PaymentType = @PaymentType, SpecialRequest = @SpecialRequest, Status = @Status, PaymentStatus = @PaymentStatus,
        VenueCharges = @VenueCharges, VendorCharges = @VendorCharges
    WHERE BookingId = @BookingId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Booking_Delete @BookingId INT
AS
BEGIN
    DELETE FROM EMS.Bookings WHERE BookingId = @BookingId;
END;
GO


-- ── Payments ───────────────────────────────────────────────────────────────

CREATE OR ALTER PROCEDURE usp_Payment_GetAll
AS
BEGIN
    SELECT PaymentId, BookingId, ClientName, EventName, Amount, PaymentDate, Method, TransactionId, Status FROM EMS.Payments;
END;
GO

CREATE OR ALTER PROCEDURE usp_Payment_Insert
    @BookingId INT, @ClientName NVARCHAR(100), @EventName NVARCHAR(150), @Amount DECIMAL(12,2), @PaymentDate DATE,
    @Method NVARCHAR(40), @TransactionId NVARCHAR(60), @Status NVARCHAR(30)
AS
BEGIN
    INSERT INTO EMS.Payments (BookingId, ClientName, EventName, Amount, PaymentDate, Method, TransactionId, Status)
    VALUES (@BookingId, @ClientName, @EventName, @Amount, @PaymentDate, @Method, @TransactionId, @Status);
END;
GO


-- ── RefundRequests ─────────────────────────────────────────────────────────

CREATE OR ALTER PROCEDURE usp_Refund_GetAll
AS
BEGIN
    SELECT RefundId, BookingId, ClientName, EventName, RefundAmount, Reason, RequestDate, Status FROM EMS.RefundRequests;
END;
GO

CREATE OR ALTER PROCEDURE usp_Refund_Insert
    @BookingId INT, @ClientName NVARCHAR(100), @EventName NVARCHAR(150), @RefundAmount DECIMAL(12,2), @Reason NVARCHAR(250), @RequestDate DATE, @Status NVARCHAR(30)
AS
BEGIN
    INSERT INTO EMS.RefundRequests (BookingId, ClientName, EventName, RefundAmount, Reason, RequestDate, Status)
    VALUES (@BookingId, @ClientName, @EventName, @RefundAmount, @Reason, @RequestDate, @Status);
END;
GO

CREATE OR ALTER PROCEDURE usp_Refund_UpdateStatus @RefundId INT, @Status NVARCHAR(30)
AS
BEGIN
    UPDATE EMS.RefundRequests SET Status = @Status WHERE RefundId = @RefundId;
END;
GO


-- ── Vendors ────────────────────────────────────────────────────────────────

CREATE OR ALTER PROCEDURE usp_Vendor_GetAll
AS
BEGIN
    SELECT VendorId, VendorName, ServiceType, ContactNumber, Charge, AvailabilityStatus, AssignedEvent, AssignedEventDate FROM EMS.Vendors;
END;
GO

CREATE OR ALTER PROCEDURE usp_Vendor_Insert
    @VendorName NVARCHAR(150), @ServiceType NVARCHAR(100), @ContactNumber NVARCHAR(15), @Charge DECIMAL(12,2), @AvailabilityStatus NVARCHAR(30)
AS
BEGIN
    INSERT INTO EMS.Vendors (VendorName, ServiceType, ContactNumber, Charge, AvailabilityStatus)
    VALUES (@VendorName, @ServiceType, @ContactNumber, @Charge, @AvailabilityStatus);
END;
GO

CREATE OR ALTER PROCEDURE usp_Vendor_Update
    @VendorId INT, @VendorName NVARCHAR(150), @ServiceType NVARCHAR(100), @ContactNumber NVARCHAR(15), @Charge DECIMAL(12,2), @AvailabilityStatus NVARCHAR(30)
AS
BEGIN
    UPDATE EMS.Vendors SET VendorName = @VendorName, ServiceType = @ServiceType, ContactNumber = @ContactNumber, Charge = @Charge, AvailabilityStatus = @AvailabilityStatus WHERE VendorId = @VendorId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Vendor_Delete @VendorId INT
AS
BEGIN
    DELETE FROM EMS.Vendors WHERE VendorId = @VendorId;
END;
GO


-- ── Venues ─────────────────────────────────────────────────────────────────

CREATE OR ALTER PROCEDURE usp_Venue_GetAll
AS
BEGIN
    SELECT VenueId, VenueName, Capacity, Location, BookingStatus, AssignedEvent, AssignedEventDate, BookedDate, PricePerHour FROM EMS.Venues;
END;
GO

CREATE OR ALTER PROCEDURE usp_Venue_Insert
    @VenueName NVARCHAR(150), @Capacity INT, @Location NVARCHAR(200), @BookingStatus NVARCHAR(30), @PricePerHour DECIMAL(12,2)
AS
BEGIN
    INSERT INTO EMS.Venues (VenueName, Capacity, Location, BookingStatus, PricePerHour)
    VALUES (@VenueName, @Capacity, @Location, @BookingStatus, @PricePerHour);
END;
GO

CREATE OR ALTER PROCEDURE usp_Venue_Update
    @VenueId INT, @VenueName NVARCHAR(150), @Capacity INT, @Location NVARCHAR(200), @BookingStatus NVARCHAR(30), @PricePerHour DECIMAL(12,2)
AS
BEGIN
    UPDATE EMS.Venues SET VenueName = @VenueName, Capacity = @Capacity, Location = @Location, BookingStatus = @BookingStatus, PricePerHour = @PricePerHour WHERE VenueId = @VenueId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Venue_Delete @VenueId INT
AS
BEGIN
    DELETE FROM EMS.Venues WHERE VenueId = @VenueId;
END;
GO


-- ── AuditLogs ──────────────────────────────────────────────────────────────

CREATE OR ALTER PROCEDURE usp_AuditLog_GetAll
AS
BEGIN
    SELECT LogId, UserName, ActionName, CreatedAt FROM EMS.AuditLogs ORDER BY CreatedAt DESC;
END;
GO

CREATE OR ALTER PROCEDURE usp_AuditLog_Insert
    @UserName NVARCHAR(100), @ActionName NVARCHAR(200), @CreatedAt DATETIME2
AS
BEGIN
    INSERT INTO EMS.AuditLogs (UserName, ActionName, CreatedAt) VALUES (@UserName, @ActionName, @CreatedAt);
END;
GO


-- ── EventCategories ────────────────────────────────────────────────────────

CREATE OR ALTER PROCEDURE usp_EventCategory_GetAll
AS
BEGIN
    SELECT EventCategoryId, EventType, Description, HourlyPrice, GstPercentage FROM EMS.EventCategories;
END;
GO

CREATE OR ALTER PROCEDURE usp_EventCategory_GetById @EventCategoryId INT
AS
BEGIN
    SELECT EventCategoryId, EventType, Description, HourlyPrice, GstPercentage FROM EMS.EventCategories WHERE EventCategoryId = @EventCategoryId;
END;
GO

CREATE OR ALTER PROCEDURE usp_EventCategory_Insert
    @EventType NVARCHAR(100), @Description NVARCHAR(250), @HourlyPrice DECIMAL(12,2), @GstPercentage DECIMAL(5,2)
AS
BEGIN
    INSERT INTO EMS.EventCategories (EventType, Description, HourlyPrice, GstPercentage)
    VALUES (@EventType, @Description, @HourlyPrice, @GstPercentage);
END;
GO

CREATE OR ALTER PROCEDURE usp_EventCategory_Update
    @EventCategoryId INT, @EventType NVARCHAR(100), @Description NVARCHAR(250), @HourlyPrice DECIMAL(12,2), @GstPercentage DECIMAL(5,2)
AS
BEGIN
    UPDATE EMS.EventCategories
    SET EventType = @EventType, Description = @Description, HourlyPrice = @HourlyPrice, GstPercentage = @GstPercentage
    WHERE EventCategoryId = @EventCategoryId;
END;
GO

CREATE OR ALTER PROCEDURE usp_EventCategory_Delete @EventCategoryId INT
AS
BEGIN
    DELETE FROM EMS.EventCategories WHERE EventCategoryId = @EventCategoryId;
END;
GO


-- ── Policies ───────────────────────────────────────────────────────────────

CREATE OR ALTER PROCEDURE usp_Policy_GetAll
AS
BEGIN
    SELECT PolicyId, PolicyType, RuleNumber, RuleText FROM EMS.Policies ORDER BY PolicyType, RuleNumber;
END;
GO

CREATE OR ALTER PROCEDURE usp_Policy_Insert
    @PolicyType NVARCHAR(50), @RuleNumber INT, @RuleText NVARCHAR(500)
AS
BEGIN
    INSERT INTO EMS.Policies (PolicyType, RuleNumber, RuleText)
    VALUES (@PolicyType, @RuleNumber, @RuleText);
END;
GO

CREATE OR ALTER PROCEDURE usp_Policy_Update
    @PolicyId INT, @RuleText NVARCHAR(500)
AS
BEGIN
    UPDATE EMS.Policies
    SET RuleText = @RuleText
    WHERE PolicyId = @PolicyId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Policy_Delete @PolicyId INT
AS
BEGIN
    DELETE FROM EMS.Policies WHERE PolicyId = @PolicyId;
END;
GO
