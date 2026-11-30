# Paradise Falls Hotel Management System

A C# .NET 8 Windows Forms hotel management application built with SQL Server, ADO.NET, T-SQL, MaterialSkin UI library, and N-Tier Architecture.

## Description

Paradise Falls is a hotel management application developed using C#, .NET 8, Windows Forms, SQL Server, and ADO.NET. The application follows an N-Tier Architecture and uses MaterialSkin to provide a customized Windows Forms interface.

The application code, database design, T-SQL scripts, and project implementation were developed by me. This project was primarily created to practice and apply desktop application development, database design, SQL programming, and multi-layered application architecture. Some implementation choices were made to keep development focused and manageable, so the code should be viewed as a learning project rather than production-ready hotel software.

## Technologies and Tools

- C#
- .NET 8 (`net8.0-windows`)
- Windows Forms
- SQL Server
- T-SQL
- ADO.NET (`Microsoft.Data.SqlClient`)
- MaterialSkin.2 (v2.3.1)
- N-Tier Architecture
- Data Transfer Objects (DTOs) and object mappers
- Visual Studio 2022
- SQL Server Management Studio (SSMS)

## Features

### Authentication and User Management

- User login with password verification.
- Remember Me functionality.
- Permission-based access control for application operations.
- Create, search, update, deactivate, and delete user accounts.
- Assign permissions to users.
- View and update the currently signed-in user's information.
- Change the current user's password.
- When an administrator changes a colleague's password, a temporary password can be assigned; the colleague can then use the Change Password feature to replace it. The application does not currently enforce a password change automatically at the next login.

### Guest Management

- Enroll new guests.
- Find existing guests using guest information.
- View guest contact details and account information.
- Store multiple phone numbers for a person, with a maximum of five phone-number entries in the current UI.
- View the guest's current Paradise Rewards membership information and points balance.

### Reservation Management

- Create new reservations.
- Select check-in and check-out dates.
- Specify the requested number of rooms and guest occupancy.
- Retrieve room-type availability for the selected dates.
- Select room types and applicable nightly rates.
- Apply the available Paradise membership rate when an eligible guest is selected.
- Capture reservation guest details and special requests.
- Find existing reservations using their reservation number.
- View reservation details and cancel an existing reservation.

## Screenshots

### Database Design

### Database Design

|              **Initial ERD**               |                 **Final Relational Database Schema**                  |
| :----------------------------------------: | :-------------------------------------------------------------------: |
| ![Initial ERD](Screenshots/InitialERD.png) | ![Final Relational Database Schema](Screenshots/RelationalSchema.png) |

The `Database/Database Design` directory also includes the editable Draw.io diagrams and the exported relational schema PDF.

### Login and Main Interface

<p align="center">
  <img src="Screenshots/LoginInterface.png" width="49%" alt="Paradise Falls login screen" />
  <img src="Screenshots/MainInterface.png" width="49%" alt="Paradise Falls main interface" />
</p>

### User Management

<p align="center">
  <img src="Screenshots/ShowCurrentUser.png" width="49%" alt="View current user information" />
  <img src="Screenshots/UpdateCurrentUser.png" width="49%" alt="Update current user information" />
</p>

<p align="center">
  <img src="Screenshots/FindOtherUsers.png" width="49%" alt="Find other users" />
  <img src="Screenshots/UpdateOtherUsers.png" width="49%" alt="Update another user and permissions" />
</p>

### Guest Enrollment and Paradise Rewards

<p align="center">
  <img src="Screenshots/EnrollNewGuest.png" width="49%" alt="Enroll a new guest" />
  <img src="Screenshots/ParadiseRewardsAccountInfo.png" width="49%" alt="Paradise Rewards guest account information" />
</p>

### Creating a Reservation

<p align="center">
  <img src="Screenshots/MakeNewReservation.png" width="32%" alt="Reservation details and dates" />
  <img src="Screenshots/RoomSelection.png" width="32%" alt="Room type and rate selection" />
  <img src="Screenshots/MakeNewReservationConfirmation.png" width="32%" alt="Reservation form validation and confirmation step" />
</p>

### Finding and Cancelling Reservations

<p align="center">
  <img src="Screenshots/FindExistingActiveReservation.png" width="49%" alt="Find and view an active reservation" />
  <img src="Screenshots/FindExistingCancelledReservation.png" width="49%" alt="View a cancelled reservation" />
</p>

## Architecture and Project Structure

The solution is organized into separate projects with distinct responsibilities:

| Project                    | Responsibility                                                                                    |
| -------------------------- | ------------------------------------------------------------------------------------------------- |
| `ParadiseFallsHotel`       | Windows Forms presentation layer, UI controls, forms, and application startup.                    |
| `ParadiseFalls_Business`   | Business entities and operations, application rules, and coordination with the data-access layer. |
| `ParadiseFalls_DataAccess` | ADO.NET database access, SQL commands, and stored-procedure calls.                                |
| `ParadiseFalls_Entities`   | DTO classes and mapping between database results and application objects.                         |
| `ParadiseFalls_Common`     | Shared functionality, including cryptography and event logging.                                   |

The Visual Studio solution is located at:

`ParadiseFallsHotel/ParadiseFallsHotel.sln`

## Database

The application uses a SQL Server database named `ParadiseFalls`.

The repository contains two complementary ways to inspect and set up the database:

- `Database/ParadiseFalls_FullDatabase.sql` — a consolidated script containing the database schema, database objects, and sample data.
- `Database/SQL Files/` — individual scripts for the database, tables, stored procedures, user-defined functions, and user-defined table types, provided for easier inspection and navigation.

The individual SQL directory contains scripts for 21 tables, 31 stored procedures, 3 user-defined functions, 2 user-defined table types, and the database creation/settings script. Table scripts also include the relevant keys and constraints.

The consolidated setup script creates the database objects and inserts the sample data. The individual scripts are included to make individual database objects easier to review; use the consolidated script for the normal fresh installation rather than executing both sets indiscriminately.

### Database Design

The database design files are available in `Database/Database Design/`:

- Initial ERD (`.drawio`).
- Final relational design (`.drawio`).
- Exported relational schema (`.pdf`).

### Reservation Data Access

The reservation creation workflow uses table-valued parameters to pass reservation items and their nightly rates to SQL Server in batches. The stored procedure uses `MERGE` to insert reservation items and capture their generated identifiers; the related nightly-rate rows are then inserted set-wise using that identifier mapping.

## Database Setup

1. Install SQL Server 2022 or later and open SQL Server Management Studio (SSMS).
2. Open `Database/ParadiseFalls_FullDatabase.sql`.
3. Execute the script using an account permitted to create databases and database objects.
4. The script creates the `ParadiseFalls` database and populates it with the included sample data.

The setup script is intended for a fresh installation. It stops if a database named `ParadiseFalls` already exists; rename or remove an existing test database before running it again.

> The portable full-database script uses SQL Server's default database file locations and does not include the original developer-machine MDF/LDF paths. Its database compatibility level is set to 160, which is supported by SQL Server 2022 and SQL Server 2025. The SQL Server 2025-only `OPTIMIZED_LOCKING` setting from the original export has been omitted for compatibility with SQL Server 2022.

## Configuration

The database connection string is read from:

`ParadiseFallsHotel/appsettings.json`

Example configuration:

```json
{
  "ConnectionStrings": {
    "ParadiseFallsDB": "Server=.;Database=ParadiseFalls;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;"
  }
}
```

Change `Server=.` to match your local SQL Server instance. For example, a SQL Server Express instance commonly uses `Server=.\\SQLEXPRESS;`.

The application loads the `ParadiseFallsDB` connection string from this configuration file. The current example uses Windows Authentication and contains no SQL username or password. Do not commit real database credentials or secrets if you change the connection method.

## Demo Login

Use the following sample account to explore the application after setting up the database:

| Username | Password |
| -------- | -------- |
| `Omar99` | `123456` |

This is a public demonstration account included in the sample database. Change or replace it before using the application for anything beyond local testing.

## Current Scope and Known Limitations

This project was developed as a practice application, and some features remain incomplete by design due to limited development time.

### Implemented

- User account creation and management.
- User authentication and permission assignment.
- Guest enrollment and guest information retrieval.
- Creating new reservations.
- Finding existing reservations.
- Cancelling reservations.

### Not Yet Implemented

- Modifying an existing reservation.
- Guest check-in and check-out workflows.
- Managing guest points, including awarding, adjusting, or redeeming points.

The application can display existing guest membership and points information, but the guest-points management workflow is not complete.

### Room Images

The room-type records in the database contain image paths that originally pointed to files on my PC. The room photographs themselves are not included in the repository, so the room images in the reservation interface will not load after cloning the project. This was a practice project, and making those image paths portable was outside its original scope.

### Phone Number Persistence

The current UI supports up to five phone numbers per person. Phone-number inserts and updates are currently processed one number at a time. This was a deliberate simplification because the maximum number of phone numbers is small and bounded.

A future improvement would be to send the phone-number collection through a table-valued parameter and process it as a batch, following the set-based approach used for reservation items and nightly rates.

### Validation Rules

More comprehensive password requirements and phone-number length/format validation could have been added. These checks were intentionally kept simple to focus on the database access and application workflow being practiced.

### Guest Membership Model

`clsGuest` currently contains a single composed `clsMembership` object representing the membership information used by the application. A future version could use a collection of membership-detail objects, with a separate object for each membership year, to preserve year-by-year membership history. The current single-object approach was chosen to keep the implementation smaller and allow faster development.

### Password Reset Workflow

When an administrator changes a colleague's password, a temporary password can be assigned. The colleague can then sign in and use the Change Password feature to choose a new password. The current application does not force a password change through an automatic change-at-next-login flag.

### Security and Production Readiness

This is a learning project, not a production hotel-management system. Passwords are hashed using SHA-256 in the current implementation; production systems should use a dedicated password-hashing algorithm with a salt. The demo credentials are intentionally simple.

The reservation UI includes payment-card input fields, but payment processing and persistence through a payment provider are not implemented. Do not use real card details in this application.

## What This Project Helped Me Practice

- Designing and implementing a relational SQL Server database.
- Writing T-SQL tables, constraints, indexes, stored procedures, user-defined functions, and table types.
- Building an N-Tier application and separating presentation, business, data-access, entities, and shared concerns.
- Using ADO.NET and `Microsoft.Data.SqlClient` to interact with SQL Server.
- Calling stored procedures with input/output parameters and handling query results.
- Passing collections to SQL Server using table-valued parameters.
- Using `MERGE` and set-based SQL operations for reservation-item insertion and related nightly rates.
- Designing and mapping DTOs between database and business objects.
- Applying asynchronous programming with `async`/`await` and `Task` for database operations.
- Building a multi-form Windows Forms application and reusable user controls.
- Using MaterialSkin to customize the WinForms interface.
- Implementing authentication, permission flags, and access checks.
- Managing users, guests, phone numbers, memberships, room types, rates, and reservations.
- Handling configuration through `appsettings.json`.
- Using Windows Registry storage for the Remember Me feature and Windows Event Log for application logging.
- Organizing database scripts and maintaining database design documentation.

## How to Clone and Run

### Prerequisites

- Windows.
- Visual Studio 2022 with the **.NET desktop development** workload.
- .NET 8 SDK and Windows Forms targeting support.
- SQL Server 2022 or later.
- SQL Server Management Studio (recommended for database setup).
- Internet access during the first build so Visual Studio can restore the NuGet dependencies.

### Clone the Repository

```bash
git clone https://github.com/HeshamSallem510/Paradise-Falls-Hotel-Management-System.git
```

### Run the Application

1. Set up the `ParadiseFalls` database using the consolidated SQL script.
2. Update `ParadiseFallsHotel/appsettings.json` with your local SQL Server instance name.
3. Open `ParadiseFallsHotel/ParadiseFallsHotel.sln` in Visual Studio.
4. Allow NuGet package restore to complete.
5. Set `ParadiseFalls` (the WinForms project) as the startup project if it is not already selected.
6. Build the solution and run the application.
7. Sign in using the demo credentials listed above.

The solution references the Business, Data Access, Entities, and Common projects using relative project references. Keep the project folders in the repository's original relative layout when cloning or moving the solution.

## Author

**Hesham Sallem**

GitHub: [HeshamSallem510](https://github.com/HeshamSallem510)
