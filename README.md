<div align="center">

<img src="assets/vanrise-logo.png" alt="Vanrise logo" width="220" />

# Vanrise — Software Engineering Internship

**Client & Phone Number Management System**

**August 2025 – October 2025** · Two-month internship

**Developed by Amar Masalkhi Farshoukh**

</div>

## Overview

A full-stack, database-driven web application developed during my software engineering internship at **Vanrise**. The system manages client records, phone number inventories, reservation lifecycles, and operational reports through a responsive web interface.

The project demonstrates hands-on application of **ASP.NET MVC**, **C#**, **Entity Framework**, and **Microsoft SQL Server**, connecting user interactions, server-side business logic, and relational data management.

> **Portfolio scope:** This repository documents a completed internship learning project intended for local demonstration with test data, not an official Vanrise product or production deployment.

## Main Features

| Module | Functionality |
| --- | --- |
| Home | Overview of clients, phone numbers, and active reservations |
| Client management | Create, edit, delete, search by name, and filter by client type |
| Phone number management | Create, edit, delete, search by number, and filter by device |
| Phone reservations | Reserve and unreserve numbers, record effective dates, and filter reservation history |
| Client type report | Aggregate client counts by Individual or Organization |
| Phone numbers report | Aggregate reserved/unreserved phone numbers by device type and filter by status |
| Authentication | Login, logout, password hashing, and session-based access control |

### Client Management

- Supports **Individual** and **Organization** records using the `CEEnum` classification.
- Uses a nullable birth date field; supplied birth dates are validated against a minimum age of 18.
- Presents modal-based forms, confirmation prompts, and success/error messages.
- Removes related reservations before deleting a client to respect database foreign-key relationships.

### Phone Number & Reservation Management

- Supports iPhone, Android, and Other device categories in the interface.
- Links clients and phone numbers through reservation records.
- Records the **Begin Effective Date (BED)** when a reservation is created and sets the **End Effective Date (EED)** when it is closed.
- Displays active allocations and enables filtering reservation records by client or number.
- Removes dependent reservation records before deleting a phone number.

### Reporting

- Uses Entity Framework and LINQ to group client records by type.
- Computes phone reservation status using the effective-date interval and summarizes counts by device type and status.
- Displays filtered operational summaries in dedicated Razor views.

### Authentication

- Validates login credentials against the SQL Server `Users` table.
- Stores authenticated user identity in an ASP.NET session and uses the custom `AuthorizeSessionAttribute` on the main MVC controllers.
- Includes anti-forgery validation on login and the principal state-changing forms.
- Uses SHA-256 password hashes in the original internship implementation.

## Technology Stack

| Layer | Technologies |
| --- | --- |
| Language / runtime | C#, .NET Framework 4.7.2 |
| Web framework | ASP.NET MVC 5.2.9, Razor |
| Data access | Entity Framework 6.5.1, LINQ |
| Database | Microsoft SQL Server, SSMS |
| Frontend | HTML, CSS, JavaScript, Bootstrap 5.3.2, Bootstrap Icons |
| Development | Visual Studio, IIS Express, NuGet, Git |

The project also contains the standard ASP.NET Web API template and a Bootstrap 5.2.3 NuGet package; the shared application layout loads Bootstrap 5.3.2 from a CDN.

## Application Architecture

```mermaid
flowchart LR
    Browser["Browser"] --> Views["Razor Views / Bootstrap"]
    Views --> Controllers["ASP.NET MVC Controllers"]
    Controllers --> Context["Entity Framework DbContext"]
    Context --> DB[("SQL Server")]
    Controllers -. "Session checks" .-> Auth["AuthorizeSession"]
```

### Data Model

```mermaid
erDiagram
    CLIENT ||--o{ PHONE_RESERVATION : has
    PHONE_NUMBER ||--o{ PHONE_RESERVATION : has
    CLIENT {
        int ID PK
        string Name
        int Type
        datetime BirthDate
    }
    PHONE_NUMBER {
        int ID PK
        string Number
        string Device
    }
    PHONE_RESERVATION {
        int ID PK
        int ClientID FK
        int PhoneNumberID FK
        datetime BED
        datetime EED
    }
    USER {
        int Id PK
        string Username
        string PasswordHash
    }
```

`EED` is nullable while a reservation is open. `ApplicationDbContext` explicitly maps the two foreign keys and disables cascading deletion; the controllers handle dependent-record deletion.

## Project Structure

```text
vanrise_internship.sln
vanrise_internship.csproj
├── Controllers/
│   ├── AccountController.cs
│   ├── HomeController.cs
│   ├── ClientsController.cs
│   ├── PhoneNumbersController.cs
│   ├── PhoneReservationsController.cs
│   └── ReportsController.cs
├── Models/
│   ├── ApplicationDbContext.cs
│   ├── Client.cs
│   ├── PhoneNumber.cs
│   ├── PhoneReservation.cs
│   ├── User.cs
│   └── ViewModels/
├── Views/                   # Razor pages, modal forms, and shared layouts
├── Helpers/                 # Session authorization and password hashing
├── App_Start/               # MVC routes, filters, and bundling
├── Content/                 # Styles
├── Scripts/                 # JavaScript dependencies
├── Global.asax.cs            # Application startup
├── Web.config                # Local application configuration
└── packages.config           # NuGet dependencies
```

## Running Locally

### Prerequisites

- Windows with Visual Studio 2022 and the ASP.NET and web development workload.
- .NET Framework 4.7.2 Developer Pack.
- Microsoft SQL Server (a local development instance).
- NuGet package restoration enabled.

### Setup

1. Open `vanrise_internship.sln` in Visual Studio and restore NuGet packages.
2. In `Web.config`, update the `DefaultConnection` connection string for your local SQL Server instance. Use Windows authentication or privately configured credentials.
3. Prepare a local test database compatible with the four Entity Framework models. The reviewed source archive does not include a standalone SQL schema/seed script or migration files, so an existing compatible database or local EF database initialization is required.
4. For a new local demo account, set the Windows environment variable `VANRISE_DEMO_PASSWORD` to a private password of at least nine characters before starting Visual Studio. The sanitized startup code creates the demo administrator only if the account does not exist; existing accounts must be managed separately. Never commit this password.
5. Build and run using IIS Express. The default route opens the Clients module, which redirects unauthenticated users to the login page.

## Validation and Learning Outcomes

The internship report documents manual validation of client creation/editing/deletion, age validation, phone registration and filtering, reservation and unreservation, reporting, and database updates inspected using SQL Server Management Studio.

This project strengthened my practical experience in:

- Full-stack C# web application development using MVC.
- Relational data modeling and Entity Framework integration.
- CRUD operations, LINQ-based reporting, form validation, and session management.
- Connecting reusable Razor/Bootstrap interfaces to backend business logic.
- Translating telecom-oriented operational requirements into a working application.

## Security and Scope

The portfolio version is intended for local demonstrations with synthetic data. The original SHA-256 password hashing is not suitable for production password storage; a deployed application would require a dedicated password hashing algorithm, stronger authentication, secure configuration, and validation of reservation uniqueness and authorization. No production security or performance guarantees are claimed.

## Internship Acknowledgments

**Developer:** Amar Masalkhi Farshoukh  
**Organization:** Vanrise  
**Mentors:** Malak Dawi and Ahmad Hijazi  
**Period:** August 2025 – October 2025

*The Vanrise name and logo identify the internship organization; all trademarks remain the property of their respective owners.*
