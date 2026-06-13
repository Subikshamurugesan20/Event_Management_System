# Corporate Event Management System

## Project Overview

Corporate Event Management System (CEMS) is a C# Console Application developed to manage corporate events efficiently. The system provides separate dashboards for Admin, Organizer, and Client users. It supports event management, booking management, venue management, vendor management, payment processing, refund handling, report generation, and audit logging.

---

## Features

### Admin

* Manage Clients
* Manage Organizers
* Manage Events
* View Revenue Reports
* View Audit Logs
* Export Reports

### Organizer

* Create Events
* Update Events
* Cancel Events
* Manage Venues
* Manage Vendors
* View Event Details

### Client

* View Profile
* Update Profile
* Create Booking
* Cancel Booking
* Make Payments
* Generate Invoices
* Request Refunds

---

## Technologies Used

* C#
* .NET
* SQL Server
* ADO.NET
* Stored Procedures

---

## Concepts Implemented

* Object-Oriented Programming (OOP)
* Encapsulation
* Abstraction
* Polymorphism
* Interfaces
* Generics
* Collections
* DTO (Data Transfer Object)
* Repository Pattern
* Service Layer Pattern
* Authentication & Authorization
* Exception Handling
* Validation
* Async Programming

---

## How to use input

* Menus use numeric choices. Type the number and press Enter.
* Password fields are masked using `*`.
* Press `F2` while typing a password to show or hide it.
* Backspace works inside password input.
* If invalid input is entered, the app shows an error and keeps you on the same field.

---

## Login examples

Admin:

```text
Username / Email: Admin
Password: Admin@123
```

Organizer:

```text
Username / Email: Organizer
Password: Organizer@123
```

Client:

```text
Username / Email: Subiksha123
Password: Event@123
```

---

## Refund rule

Client refund requests first display the Refund Policy. A refund is created only when the user accepts the policy.

---

## Validation Rules

* Required field validation
* Email validation
* Mobile number validation
* Positive number validation
* Future date validation
* Menu option validation

---

## Exports

Revenue reports are saved in:

```text
Assets/Exports/ReportExporters
```

Audit logs are saved in:

```text
Assets/Exports/AuditLogs
```

Invoices are saved in:

```text
Assets/Exports/Invoices
```

---

## Project Structure

```text
CEMS
│
├── Program.cs
│
├── Core
│   ├── Abstracts
│   ├── DTOs
│   ├── Models
│   ├── Enums
│   └── Utilities
│
├── Features
│   ├── Authentication
│   ├── Admin
│   ├── Client
│   ├── Organizer
│   ├── Booking
│   ├── Payment
│   ├── Refund
│   ├── Venue
│   ├── Vendor
│   ├── Reports
│   └── AuditLogs
│
├── Infrastructure
│   ├── Database
│   ├── Repositories
│   ├── StoredProcedures
│   └── DataStore
│
└── Assets
    └── Exports
```

---

## Future Enhancements

* Email Notifications
* SMS Notifications
* Online Payment Integration
* Event Analytics Dashboard
* Web Application Version
* Mobile Application Version

---

## Developed By

Subiksha Murugesan

Corporate Event Management System (CEMS)
