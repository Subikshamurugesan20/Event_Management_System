USE EMS_DB;
GO

ALTER TABLE EMS.Users ADD CONSTRAINT PK_Users PRIMARY KEY (UserId);
ALTER TABLE EMS.Clients ADD CONSTRAINT PK_Clients PRIMARY KEY (ClientId);
ALTER TABLE EMS.Organizers ADD CONSTRAINT PK_Organizers PRIMARY KEY (OrganizerId);
ALTER TABLE EMS.EventCategories ADD CONSTRAINT PK_EventCategories PRIMARY KEY (EventCategoryId);
ALTER TABLE EMS.Events ADD CONSTRAINT PK_Events PRIMARY KEY (EventId);
ALTER TABLE EMS.Bookings ADD CONSTRAINT PK_Bookings PRIMARY KEY (BookingId);
ALTER TABLE EMS.Payments ADD CONSTRAINT PK_Payments PRIMARY KEY (PaymentId);
ALTER TABLE EMS.RefundRequests ADD CONSTRAINT PK_RefundRequests PRIMARY KEY (RefundId);
ALTER TABLE EMS.Vendors ADD CONSTRAINT PK_Vendors PRIMARY KEY (VendorId);
ALTER TABLE EMS.Venues ADD CONSTRAINT PK_Venues PRIMARY KEY (VenueId);
ALTER TABLE EMS.AuditLogs ADD CONSTRAINT PK_AuditLogs PRIMARY KEY (LogId);
GO

ALTER TABLE EMS.Users ADD CONSTRAINT UQ_Users_Username UNIQUE (Username);
ALTER TABLE EMS.Users ADD CONSTRAINT UQ_Users_Email UNIQUE (Email);
ALTER TABLE EMS.Clients ADD CONSTRAINT UQ_Clients_Username UNIQUE (Username);
ALTER TABLE EMS.Clients ADD CONSTRAINT UQ_Clients_Email UNIQUE (Email);
ALTER TABLE EMS.Organizers ADD CONSTRAINT UQ_Organizers_Username UNIQUE (Username);
GO

ALTER TABLE EMS.Bookings ADD CONSTRAINT FK_Bookings_Clients FOREIGN KEY (ClientId) REFERENCES EMS.Clients(ClientId);
ALTER TABLE EMS.Bookings ADD CONSTRAINT FK_Bookings_Events FOREIGN KEY (EventId) REFERENCES EMS.Events(EventId);
ALTER TABLE EMS.Payments ADD CONSTRAINT FK_Payments_Bookings FOREIGN KEY (BookingId) REFERENCES EMS.Bookings(BookingId);
ALTER TABLE EMS.RefundRequests ADD CONSTRAINT FK_Refunds_Bookings FOREIGN KEY (BookingId) REFERENCES EMS.Bookings(BookingId);
GO

ALTER TABLE EMS.Users ADD CONSTRAINT CK_Users_Role CHECK (Role IN ('Admin','Organizer','Client'));
ALTER TABLE EMS.Clients ADD CONSTRAINT CK_Clients_City CHECK (LOWER(City) = 'chennai');
ALTER TABLE EMS.EventCategories ADD CONSTRAINT CK_EventCategories_HourlyPrice CHECK (HourlyPrice > 0);
ALTER TABLE EMS.Events ADD CONSTRAINT CK_Events_BasePrice CHECK (BasePrice > 0);
ALTER TABLE EMS.Events ADD CONSTRAINT CK_Events_AvailableSlots CHECK (AvailableSlots >= 0);
ALTER TABLE EMS.Bookings ADD CONSTRAINT CK_Bookings_Guests CHECK (Guests > 0);
ALTER TABLE EMS.Bookings ADD CONSTRAINT CK_Bookings_GrandTotal CHECK (GrandTotal > 0);
ALTER TABLE EMS.Payments ADD CONSTRAINT CK_Payments_Amount CHECK (Amount > 0);
ALTER TABLE EMS.RefundRequests ADD CONSTRAINT CK_Refunds_Amount CHECK (RefundAmount >= 0);
ALTER TABLE EMS.Vendors ADD CONSTRAINT CK_Vendors_Charge CHECK (Charge >= 0);
ALTER TABLE EMS.Venues ADD CONSTRAINT CK_Venues_Capacity CHECK (Capacity > 0);
ALTER TABLE EMS.Policies ADD CONSTRAINT PK_Policies PRIMARY KEY (PolicyId);
ALTER TABLE EMS.Venues ADD CONSTRAINT CK_Venues_PricePerHour CHECK (PricePerHour >= 0);
ALTER TABLE EMS.Bookings ADD CONSTRAINT CK_Bookings_VenueCharges CHECK (VenueCharges >= 0);
ALTER TABLE EMS.Bookings ADD CONSTRAINT CK_Bookings_VendorCharges CHECK (VendorCharges >= 0);
GO
