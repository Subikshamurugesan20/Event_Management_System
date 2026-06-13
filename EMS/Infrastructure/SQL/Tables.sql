IF DB_ID('EMS_DB') IS NULL
BEGIN
    CREATE DATABASE EMS_DB;
END;
GO

USE EMS_DB;
GO

IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'EMS')
BEGIN
    EXEC('CREATE SCHEMA EMS');
END;
GO

-- ── Users ──────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'EMS' AND TABLE_NAME = 'Users')
BEGIN
    CREATE TABLE EMS.Users
    (
        UserId    INT IDENTITY(1,1) NOT NULL,
        Name      NVARCHAR(100)     NOT NULL,
        Username  NVARCHAR(50)      NOT NULL,
        Email     NVARCHAR(150)     NOT NULL,
        Mobile    NVARCHAR(15)      NOT NULL,
        Password  NVARCHAR(100)     NOT NULL,
        Role      NVARCHAR(30)      NOT NULL,
        ClientId  INT               NULL,
        CreatedAt DATETIME2         NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME()
    );
END;
GO

-- ── Clients ────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'EMS' AND TABLE_NAME = 'Clients')
BEGIN
    CREATE TABLE EMS.Clients
    (
        ClientId    INT IDENTITY(1,1) NOT NULL,
        Name        NVARCHAR(100)     NOT NULL,
        CompanyName NVARCHAR(120)     NOT NULL,
        Email       NVARCHAR(150)     NOT NULL,
        Mobile      NVARCHAR(15)      NOT NULL,
        City        NVARCHAR(50)      NOT NULL,
        Username    NVARCHAR(50)      NOT NULL,
        Password    NVARCHAR(100)     NOT NULL,
        CreatedAt   DATETIME2         NOT NULL CONSTRAINT DF_Clients_CreatedAt DEFAULT SYSUTCDATETIME()
    );
END;
GO

-- ── Organizers ─────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'EMS' AND TABLE_NAME = 'Organizers')
BEGIN
    CREATE TABLE EMS.Organizers
    (
        OrganizerId INT IDENTITY(1,1) NOT NULL,
        Name        NVARCHAR(100)     NOT NULL,
        Username    NVARCHAR(50)      NOT NULL,
        Email       NVARCHAR(150)     NOT NULL,
        Mobile      NVARCHAR(15)      NOT NULL,
        Password    NVARCHAR(100)     NOT NULL
    );
END;
GO

-- ── EventCategories ────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'EMS' AND TABLE_NAME = 'EventCategories')
BEGIN
    CREATE TABLE EMS.EventCategories
    (
        EventCategoryId INT IDENTITY(1,1) NOT NULL,
        EventType       NVARCHAR(100)     NOT NULL,
        Description     NVARCHAR(250)     NOT NULL,
        HourlyPrice     DECIMAL(12,2)     NOT NULL,
        GstPercentage   DECIMAL(5,2)      NOT NULL CONSTRAINT DF_EventCategories_Gst DEFAULT 5.00
    );
END;
GO

-- ── Events ─────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'EMS' AND TABLE_NAME = 'Events')
BEGIN
    CREATE TABLE EMS.Events
    (
        EventId        INT IDENTITY(1,1) NOT NULL,
        EventName      NVARCHAR(150)     NOT NULL,
        EventCategory  NVARCHAR(100)     NOT NULL,
        EventDate      DATE              NOT NULL,
        VenueName      NVARCHAR(150)     NOT NULL,
        VendorName     NVARCHAR(150)     NOT NULL,
        BasePrice      DECIMAL(12,2)     NOT NULL,
        AvailableSlots INT               NOT NULL,
        Status         NVARCHAR(30)      NOT NULL CONSTRAINT DF_Events_Status DEFAULT 'Upcoming'
    );
END;
GO

-- ── Bookings ───────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'EMS' AND TABLE_NAME = 'Bookings')
BEGIN
    CREATE TABLE EMS.Bookings
    (
        BookingId       INT IDENTITY(1,1) NOT NULL,
        ClientId        INT               NOT NULL,
        EventId         INT               NULL,
        VenueId         INT               NULL,
        ClientName      NVARCHAR(100)     NOT NULL,
        EventName       NVARCHAR(150)     NOT NULL,
        EventCategory   NVARCHAR(100)     NOT NULL,
        BookingDate     DATE              NOT NULL,
        EventDate       DATE              NOT NULL,
        VenueName       NVARCHAR(150)     NOT NULL,
        Guests          INT               NOT NULL,
        Hours           INT               NOT NULL CONSTRAINT DF_Bookings_Hours DEFAULT 1,
        HourlyRate      DECIMAL(12,2)     NOT NULL CONSTRAINT DF_Bookings_HourlyRate DEFAULT 0,
        GstPercentage   DECIMAL(5,2)      NOT NULL CONSTRAINT DF_Bookings_GstPct DEFAULT 5,
        BaseAmount      DECIMAL(12,2)     NOT NULL CONSTRAINT DF_Bookings_BaseAmount DEFAULT 0,
        GstAmount       DECIMAL(12,2)     NOT NULL CONSTRAINT DF_Bookings_GstAmount DEFAULT 0,
        GrandTotal      DECIMAL(12,2)     NOT NULL CONSTRAINT DF_Bookings_GrandTotal DEFAULT 0,
        AdvancePaid     DECIMAL(12,2)     NOT NULL CONSTRAINT DF_Bookings_AdvancePaid DEFAULT 0,
        RemainingAmount DECIMAL(12,2)     NOT NULL CONSTRAINT DF_Bookings_Remaining DEFAULT 0,
        PaymentType     NVARCHAR(50)      NOT NULL CONSTRAINT DF_Bookings_PaymentType DEFAULT '',
        SpecialRequest  NVARCHAR(250)     NOT NULL CONSTRAINT DF_Bookings_SpecialReq DEFAULT '',
        Status          NVARCHAR(50)      NOT NULL,
        PaymentStatus   NVARCHAR(50)      NOT NULL,
        VenueCharges    DECIMAL(12,2)     NOT NULL CONSTRAINT DF_Bookings_VenueCharges DEFAULT 0.00,
        VendorCharges   DECIMAL(12,2)     NOT NULL CONSTRAINT DF_Bookings_VendorCharges DEFAULT 0.00
    );
END;
GO

-- ── Payments ───────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'EMS' AND TABLE_NAME = 'Payments')
BEGIN
    CREATE TABLE EMS.Payments
    (
        PaymentId     INT IDENTITY(1,1) NOT NULL,
        BookingId     INT               NOT NULL,
        ClientName    NVARCHAR(100)     NOT NULL,
        EventName     NVARCHAR(150)     NOT NULL,
        Amount        DECIMAL(12,2)     NOT NULL,
        PaymentDate   DATE              NOT NULL,
        Method        NVARCHAR(40)      NOT NULL,
        TransactionId NVARCHAR(60)      NOT NULL,
        Status        NVARCHAR(30)      NOT NULL
    );
END;
GO

-- ── RefundRequests ─────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'EMS' AND TABLE_NAME = 'RefundRequests')
BEGIN
    CREATE TABLE EMS.RefundRequests
    (
        RefundId     INT IDENTITY(1,1) NOT NULL,
        BookingId    INT               NOT NULL,
        ClientName   NVARCHAR(100)     NOT NULL,
        EventName    NVARCHAR(150)     NOT NULL,
        RefundAmount DECIMAL(12,2)     NOT NULL,
        Reason       NVARCHAR(250)     NOT NULL,
        RequestDate  DATE              NOT NULL,
        Status       NVARCHAR(30)      NOT NULL
    );
END;
GO

-- ── Vendors ────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'EMS' AND TABLE_NAME = 'Vendors')
BEGIN
    CREATE TABLE EMS.Vendors
    (
        VendorId           INT IDENTITY(1,1) NOT NULL,
        VendorName         NVARCHAR(150)     NOT NULL,
        ServiceType        NVARCHAR(100)     NOT NULL,
        ContactNumber      NVARCHAR(15)      NOT NULL,
        Charge             DECIMAL(12,2)     NOT NULL,
        AvailabilityStatus NVARCHAR(30)      NOT NULL CONSTRAINT DF_Vendors_Status DEFAULT 'Available',
        AssignedEvent      NVARCHAR(150)     NOT NULL CONSTRAINT DF_Vendors_AssignedEvent DEFAULT '',
        AssignedEventDate  DATE              NULL
    );
END;
GO

-- ── Venues ─────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'EMS' AND TABLE_NAME = 'Venues')
BEGIN
    CREATE TABLE EMS.Venues
    (
        VenueId           INT IDENTITY(1,1) NOT NULL,
        VenueName         NVARCHAR(150)     NOT NULL,
        Capacity          INT               NOT NULL,
        Location          NVARCHAR(200)     NOT NULL,
        BookingStatus     NVARCHAR(30)      NOT NULL CONSTRAINT DF_Venues_Status DEFAULT 'Available',
        AssignedEvent     NVARCHAR(150)     NOT NULL CONSTRAINT DF_Venues_AssignedEvent DEFAULT '',
        AssignedEventDate DATE              NULL,
        BookedDate        DATE              NULL,
        PricePerHour      DECIMAL(12,2)     NOT NULL CONSTRAINT DF_Venues_PricePerHour DEFAULT 0.00
    );
END;
GO

-- ── AuditLogs ──────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'EMS' AND TABLE_NAME = 'AuditLogs')
BEGIN
    CREATE TABLE EMS.AuditLogs
    (
        LogId      INT IDENTITY(1,1) NOT NULL,
        UserName   NVARCHAR(100)     NOT NULL,
        ActionName NVARCHAR(200)     NOT NULL,
        CreatedAt  DATETIME2         NOT NULL CONSTRAINT DF_AuditLogs_CreatedAt DEFAULT SYSUTCDATETIME()
    );
END;
GO

-- ── Policies ──────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'EMS' AND TABLE_NAME = 'Policies')
BEGIN
    CREATE TABLE EMS.Policies
    (
        PolicyId   INT IDENTITY(1,1) NOT NULL,
        PolicyType NVARCHAR(50)      NOT NULL,
        RuleNumber INT               NOT NULL,
        RuleText   NVARCHAR(500)     NOT NULL
    );
END;
GO
