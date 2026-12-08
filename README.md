# Academix

**Academix** is an ASP.NET Core MVC web application designed to help students organize their academic activities, manage subjects, plan study tasks, keep study notes, and prepare for upcoming exams.

The application provides a centralized environment for academic planning, combining personal study management with administrative functionality.

Developed as part of the SoftUni ASP.NET course, Academix demonstrates layered architecture, object-oriented programming, database management, authentication, authorization, validation, and automated testing.

---

## Table of Contents

- [About the Project](#about-the-project)
- [Technologies Used](#technologies-used)
- [Key Features](#key-features)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Database Setup](#database-setup)
- [Testing](#testing)
- [Security and Validation](#security-and-validation)
- [Future Improvements](#future-improvements)
- [Contact](#contact)

---

## About the Project

Academix is a student-oriented web application that provides tools for organizing and tracking academic activities.

Users can browse a shared catalog of subjects, add subjects to their personal collections, create and manage study tasks, maintain study notes, and schedule upcoming exams.

The application also includes an administrative area where administrators can manage users, assign roles, and maintain the global subject catalog.

Academix follows the Model-View-Controller (MVC) pattern and uses a layered architecture to separate data access, business logic, validation, and presentation concerns.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# 14 | Main programming language |
| .NET 10 | Application platform |
| ASP.NET Core MVC | Web application framework |
| Entity Framework Core | Object-relational mapping and database access |
| Microsoft SQL Server | Relational database |
| ASP.NET Core Identity | Authentication and account management |
| Role-based Authorization | Access control for users and administrators |
| Razor Views | Dynamic HTML rendering |
| HTML5 and CSS3 | Page structure and styling |
| Bootstrap | Responsive layout and UI components |
| JavaScript | Client-side functionality |
| Dependency Injection | Service registration and dependency management |
| LINQ | Data querying |
| Asynchronous Programming | Non-blocking database operations |
| xUnit | Unit testing |
| EF Core InMemory | Isolated database testing |

## Key Features

### Subject Management
- Browse the available subject catalog.
- Add subjects to a personal collection.
- View subject details.
- Remove subjects from the personal collection.
- Manage the global subject catalog through the Admin Area.

### Study Task Management
- Create study tasks for selected subjects.
- View tasks associated with a subject.
- Edit task details and deadlines.
- Mark tasks as completed or incomplete.
- Delete tasks.
- Validate task deadlines.

### Study Notes
- Create personal study notes.
- View and manage existing notes.
- Edit note titles and content.
- Delete notes.
- Associate notes with the user's selected subjects.

### Exam Management
- Schedule exams for selected subjects.
- Set grades.
- View upcoming exams.
- Edit exam details.
- Delete exams.
- Validate exam dates.

### Authentication and Authorization
- User registration and login.
- ASP.NET Core Identity integration.
- Separate User and Administrator roles.
- Role-based access to administrative functionality.
- Protection of user-specific resources.

### Administration
- Administrative dashboard with application statistics.
- User management.
- Search and pagination for users.
- Role management.
- Global subject catalog management.
- Protection against unauthorized administrative operations.

## Architecture

Academix uses a layered architecture that separates responsibilities and promotes maintainability, reusability, and loose coupling.

The solution is divided into the following projects:

| Project | Responsibility |
|---|---|
| `Academix.Data.Models` | Domain entities and data models |
| `Academix.Data` | Database context, Entity Framework Core configurations, migrations, and data seeding |
| `Academix.Serices.Core` | Business logic, service implementations, and service interfaces |
| `Academix.Web.ViewModels` | View models, input models, and validation attributes |
| `Academix.GCommon` | Shared application and domain validation |
| `Academix.Web` | MVC controllers, Razor Views, Identity, Areas, and application configuration |
| `Academix.Tests` | Automated unit tests for business logic |

### Architectural Principles

- Separation of concerns through dedicated projects and layers.
- Dependency Injection for managing application dependencies.
- Service Layer for encapsulating business logic.
- Entity Framework Core for database operations.
- Asynchronous programming for database access.
- ViewModels for separating presentation models from database entities.
- Interface-based service abstractions to reduce coupling.

## Project Structure

```text
Academix/
│
├── Academix.Data.Models/
│
├── Academix.Data/
│   ├── Configuration/
│   ├── Migrations/
│   ├── RoleSeeding/
│   └── ApplicationDbContext.cs
│
├── Academix.Services.Core/
│   ├── Interfaces/
│   ├── SubjectService.cs
│   ├── StudyTaskService.cs
│   ├── StudyNoteService.cs
│   ├── ExamService.cs
│   └── AdminService.cs
│
├── Academix.Web.ViewModels/
│   ├── Admin/
│   ├── Exam/
│   ├── StudyNote/
│   ├── StudyTask/
│   ├── Subject/
│   └── CustomValidationAttribute/
│
├── Academix.GCommon/
│   ├── ApplicationValidation/
│   └── DomainValidation/
│
├── Academix.Web/
│   ├── Areas/
│   │   └── Admin/
│   │       ├── Controllers/
│   │       └── Views/
│   ├── Controllers/
│   ├── Views/
│   ├── Extensions/
│   ├── wwwroot/
│   ├── appsettings.json
│   └── Program.cs
│
└── Academix.Tests/
    ├── SubjectServiceTests.cs
    ├── StudyTaskServiceTests.cs
    ├── StudyNoteServiceTests.cs
    ├── ExamServiceTests.cs
    └── AdminServiceTests.cs
```

*Note: The structure above summarizes the main projects and files. Additional folders and files are omitted for readability.*

## Prerequisites

Before running Academix, make sure you have:

- .NET 10 SDK.
- Visual Studio with the ASP.NET and web development workload.
- Microsoft SQL Server or SQL Server Express.
- Git.

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/alexander-mehandzhiyski/Academix.git
cd Academix
```

### 2. Open the Solution

Open `Academix.slnx` in Visual Studio.

Restore the NuGet packages and build the solution.

### 3. Configure the Database

Configure the SQL Server connection string for the `Academix.Web` project.

See the [Configuration](#configuration) section for details.

### 4. Apply Database Migrations

In Visual Studio, open:

**Tools → NuGet Package Manager → Package Manager Console**

Set `Academix.Data` as the Default Project and run:

```powershell
Update-Database -Project Academix.Data -StartupProject Academix.Web
```

This applies the existing Entity Framework Core migrations to the configured database.

### 5. Run the Application

Set `Academix.Web` as the startup project and run the application using Visual Studio.

Alternatively, from the solution directory, run:

```bash
dotnet run --project Academix.Web
```

Open the local URL displayed by the application.

## Configuration

Academix requires a valid SQL Server connection string and administrator credentials for initial administrator seeding.

Sensitive configuration should be stored outside the source code repository.

### Using User Secrets

In Visual Studio:

1. Right-click the `Academix.Web` project.
2. Select **Manage User Secrets**.
3. Configure the following values in `secrets.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_SQL_SERVER_CONNECTION_STRING"
  },
  "AdminCredentials": {
    "Email": "YOUR_ADMIN_EMAIL",
    "Password": "YOUR_ADMIN_PASSWORD"
  }
}
```

Replace the placeholder values with your local configuration.

User Secrets are intended for local development and are not committed to the repository.

For production environments, use an appropriate secure configuration provider, such as environment variables or a managed secrets service.

**Security:** Never commit passwords, private credentials, or other sensitive configuration values to GitHub.

## Database Setup

Academix uses Entity Framework Core with a Code-First approach and Microsoft SQL Server.

The database context is `ApplicationDbContext`, located in the `Academix.Data` project.

The database includes entities and relationships for:

- Subjects
- User-subject associations
- Study tasks
- Study notes
- Exams
- ASP.NET Core Identity users and roles

Database schema changes are managed through Entity Framework Core migrations.

To create or update the database, apply the migrations:

```powershell
Update-Database -Project Academix.Data -StartupProject Academix.Web
```

The application also initializes the required Identity roles and administrator account during startup.

## Testing

Academix includes an automated unit testing project built with **xUnit** and **Entity Framework Core InMemory**.

The tests focus on verifying service-layer business logic, including successful operations, validation rules, ownership checks, and access restrictions.

### Test Coverage

| Service | Unit Tests |
|---|---:|
| SubjectService | 18 |
| StudyTaskService | 15 |
| StudyNoteService | 11 |
| ExamService | 16 |
| AdminService | 12 |
| **Total** | **72** |

### Code Coverage Results

The measured coverage for `Academix.Serices.Core` is:

| Metric | Coverage |
|---|---:|
| Block Coverage | 99.3% |
| Line Coverage | 95.8% |

These results demonstrate extensive automated coverage of the service-layer business logic.

To run the tests in Visual Studio, open **Test Explorer** and select **Run All Tests**.

## Security and Validation

Academix implements several mechanisms to protect application data and enforce business rules.

### Authentication and Authorization
- ASP.NET Core Identity for user authentication.
- Role-based authorization for administrative functionality.
- Authorization checks for user-specific resources.
- Restrictions preventing users from managing other users' data.

### Request and Data Protection
- Anti-forgery validation for form submissions.
- Server-side model validation.
- Client-side validation.
- Protection against unauthorized resource modifications.
- Entity Framework Core parameterized queries for database operations.

### Business Validation
- Required fields and length restrictions.
- Validation of task deadlines and exam dates.
- Subject access verification.
- Ownership checks before editing or deleting personal resources.

## Future Improvements

Potential future enhancements include:

- Advanced study progress statistics and analytics.
- Improved academic planning and scheduling.
- Real-time notifications using SignalR.
- Additional filtering and sorting options.
- Further UI and user experience improvements.
- Cloud deployment and application monitoring.

## Contact

**Alexander Mehandzhiyski**

GitHub: [alexander-mehandzhiyski](https://github.com/alexander-mehandzhiyski)

Project Repository: [Academix](https://github.com/alexander-mehandzhiyski/Academix)

Developed as part of the SoftUni ASP.NET course.
