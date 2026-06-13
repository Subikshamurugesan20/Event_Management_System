USE EMS_DB;
GO

INSERT INTO EMS.Clients (Name, CompanyName, Email, Mobile, City, Username, Password) VALUES
('Subiksha','XYZ Pvt Ltd','subiksha@gmail.com','9876543210','Chennai','Subiksha123','Event@123'),
('Arun Kumar','Arun Corporate','arun@gmail.com','9876501234','Chennai','Arun123','Event@123'),
('Rahul','Rahul Enterprises','rahul@gmail.com','9876502222','Chennai','Rahul123','Event@123'),
('Priya','Priya Business','priya@gmail.com','9876503333','Chennai','Priya123','Event@123'),
('Meena','Meena Solutions','meena@gmail.com','9876504444','Chennai','Meena123','Event@123');
GO

INSERT INTO EMS.Users (Name, Username, Email, Mobile, Password, Role, ClientId) VALUES
('System Admin','Admin','admin@ems.local','9876543200','Admin@123','Admin',NULL),
('Main Organizer','Organizer','organizer@ems.local','9876543201','Organizer@123','Organizer',NULL),
('Subiksha','Subiksha123','subiksha@gmail.com','9876543210','Event@123','Client',1),
('Arun Kumar','Arun123','arun@gmail.com','9876501234','Event@123','Client',2),
('Rahul','Rahul123','rahul@gmail.com','9876502222','Event@123','Client',3),
('Priya','Priya123','priya@gmail.com','9876503333','Event@123','Client',4),
('Meena','Meena123','meena@gmail.com','9876504444','Event@123','Client',5);
GO

INSERT INTO EMS.Organizers (Name, Username, Email, Mobile, Password) VALUES
('Main Organizer','Organizer','organizer@ems.local','9876543201','Organizer@123');
GO

INSERT INTO EMS.EventCategories (EventType, Description, HourlyPrice, GstPercentage) VALUES
('Corporate Meeting','Corporate meeting package',2000,5),
('Product Launch','Launch event package',3000,5),
('Workshop','Workshop package',2500,5),
('Conference','Conference package',5000,5);
GO

INSERT INTO EMS.Events (EventName, EventCategory, EventDate, VenueName, VendorName, BasePrice, AvailableSlots, Status) VALUES
('Tech Summit','Conference','2025-08-15','Chennai Hall','ABC Catering',5000,500,'Completed'),
('Product Expo','Product Launch','2025-08-20','Trade Centre','LightPro',3000,300,'Completed'),
('AI Conference','Conference','2026-08-25','Chennai Trade Centre','SoundTech',5000,500,'Upcoming'),
('HR Summit','Workshop','2026-08-30','Trade Centre','StageCraft',2500,250,'Upcoming');
GO

INSERT INTO EMS.Bookings (ClientId, EventId, VenueId, ClientName, EventName, EventCategory, BookingDate, EventDate, VenueName, Guests, Hours, HourlyRate, GstPercentage, BaseAmount, GstAmount, GrandTotal, AdvancePaid, RemainingAmount, PaymentType, SpecialRequest, Status, PaymentStatus, VenueCharges, VendorCharges) VALUES
(1,3,101,'Subiksha','AI Conference','Conference','2026-07-01','2026-08-25','Chennai Hall',50,4,5000,5,20000,1000,21000,21000,0,'Full Payment','LED Wall','Fully Paid','Fully Paid', 0, 0),
(2,2,102,'Arun Kumar','Product Expo','Product Launch','2026-07-02','2026-08-20','Trade Centre',30,3,3000,5,9000,450,9450,0,9450,'','Stage Lighting','Approved','Pending', 0, 0),
(3,1,0,'Rahul','Workshop','Workshop','2026-07-03','2026-08-18','Not Assigned',20,2,2500,5,5000,250,5250,0,5250,'','Projector','Pending Approval','Pending', 0, 0),
(4,4,0,'Priya','HR Summit','Workshop','2026-07-04','2026-08-30','Not Assigned',25,3,2500,5,7500,375,7875,0,7875,'','Catering','Pending Approval','Pending', 0, 0),
(5,1,103,'Meena','Tech Expo','Conference','2026-07-05','2026-08-12','Hyatt Convention',40,2,5000,5,10000,500,10500,5250,5250,'Advance Payment','Transport','Advance Payment Paid','Advance Paid', 0, 0);
GO

INSERT INTO EMS.Payments (BookingId, ClientName, EventName, Amount, PaymentDate, Method, TransactionId, Status) VALUES
(1,'Subiksha','AI Conference',21000,'2026-07-01','UPI','TXN1001','Paid'),
(2,'Arun Kumar','Product Expo',9450,'2026-07-02','Credit Card','TXN1002','Pending'),
(5,'Meena','Tech Expo',5250,'2026-07-05','Net Banking','TXN1003','Paid');
GO

INSERT INTO EMS.RefundRequests (BookingId, ClientName, EventName, RefundAmount, Reason, RequestDate, Status) VALUES
(1,'Subiksha','AI Conference',5000,'Event Cancelled',GETDATE(),'Pending'),
(2,'Arun Kumar','Product Expo',2000,'Medical Reason',GETDATE(),'Pending');
GO

INSERT INTO EMS.Vendors (VendorName, ServiceType, ContactNumber, Charge, AvailabilityStatus) VALUES
('ABC Catering','Catering','9876543210',5000,'Available'),
('LightPro','Lighting','9876501111',7000,'Available'),
('SoundTech','Sound System','9876502222',8000,'Available'),
('StageCraft','Stage Setup','9876503333',6000,'Available'),
('EventDecor','Decoration','9876504444',4000,'Available');
GO

INSERT INTO EMS.Venues (VenueName, Capacity, Location, BookingStatus, AssignedEvent, AssignedEventDate, BookedDate, PricePerHour) VALUES
('Chennai Hall',500,'Anna Salai, Chennai','Booked','AI Conference','2026-08-25','2026-08-25', 1000.00),
('Trade Centre',1000,'Nandambakkam, Chennai','Available', '', NULL, NULL, 1500.00),
('Hyatt Convention',800,'Teynampet, Chennai','Available', '', NULL, NULL, 1200.00);
GO

INSERT INTO EMS.AuditLogs (UserName, ActionName, CreatedAt) VALUES
('Admin','Event Added','2026-06-06T09:30:00'),
('Admin','Booking Updated','2026-06-06T10:15:00'),
('Admin','Payment Updated','2026-06-06T11:00:00'),
('Organizer','Booking Approved','2026-06-06T12:00:00');
GO

-- Seed Policies
INSERT INTO EMS.Policies (PolicyType, RuleNumber, RuleText) VALUES
('Booking', 1, 'Booking requests are accepted only after client registration and login.'),
('Booking', 2, 'A minimum 30% advance payment is required to confirm the booking.'),
('Booking', 3, 'Bookings are subject to venue availability, event capacity, and organizer approval.'),
('Booking', 4, 'Any modification to the booking must be requested at least 7 days before the event date.'),
('Booking', 5, 'The organizer reserves the right to approve, reject, or cancel bookings that violate event policies.'),
('Payment', 1, 'A minimum 30% advance payment is required to confirm a booking.'),
('Payment', 2, 'The remaining 70% balance payment must be completed at least 7 days before the event date.'),
('Payment', 3, 'A 5% GST will be applied to the total booking amount and is non-refundable.'),
('Payment', 4, 'Payment can be made through UPI, Net Banking, Debit Card, or Credit Card.'),
('Payment', 5, 'Failure to complete payment before the due date may result in booking suspension or cancellation.'),
('Cancellation', 1, 'Cancellation more than 30 days before the event -> 90% refund (GST non-refundable).'),
('Cancellation', 2, 'Cancellation between 15-30 days before the event -> 75% refund (GST non-refundable).'),
('Cancellation', 3, 'Cancellation between 7-14 days before the event -> 50% refund (GST non-refundable).'),
('Cancellation', 4, 'Cancellation less than 7 days before the event -> No refund (0%).'),
('Cancellation', 5, 'Organizer cancels the event -> 100% refund of booking amount (excluding GST).'),
('Refund', 1, 'Cancellation more than 30 days before the event -> 90% refund (GST non-refundable).'),
('Refund', 2, 'Cancellation between 15-30 days before the event -> 75% refund (GST non-refundable).'),
('Refund', 3, 'Cancellation between 7-14 days before the event -> 50% refund (GST non-refundable).'),
('Refund', 4, 'Cancellation less than 7 days before the event -> No refund (0%).'),
('Refund', 5, 'Organizer cancels the event -> 100% refund of booking amount (excluding GST).');
GO
