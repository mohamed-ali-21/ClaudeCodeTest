# ReportingApp - ASP.NET Core 8 MVC Application

A complete ASP.NET Core 8 Web Application with user authentication, role-based authorization, report submission, and admin notification system.

## Features

- **Authentication & Authorization**: ASP.NET Core Identity with MySQL
- **User Roles**: Admin and User roles
- **User Registration & Login**: Complete account management
- **Report Submission**: Users can submit reports
- **Admin Notifications**: Real-time notification badge for admins
- **Admin Dashboard**: View all reports and manage notifications
- **Bootstrap 5 UI**: Modern, responsive design

## Prerequisites

- .NET 8.0 SDK
- MySQL Server 8.0+
- Visual Studio 2022 / VS Code / Rider

## Configuration

### 1. Update Connection String

Edit `appsettings.json` and update the MySQL connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=ReportingAppDb;User=root;Password=your_password_here;"
  }
}
```

### 2. Admin Credentials

The default admin user is created automatically:
- **Email**: admin@example.com
- **Password**: Admin123!
- **Role**: Admin

You can customize these in `appsettings.json`:

```json
{
  "AdminSettings": {
    "Email": "admin@example.com",
    "Password": "Admin123!",
    "Role": "Admin"
  }
}
```

## Getting Started

### 1. Restore NuGet Packages

```bash
cd ReportingApp
dotnet restore
```

### 2. Create Database Migration

```bash
dotnet ef migrations add InitialCreate
```

### 3. Apply Migration to Database

```bash
dotnet ef database update
```

### 4. Run the Application

```bash
dotnet run
```

The application will be available at `http://localhost:5000`

## Project Structure

```
ReportingApp/
├── Controllers/
│   ├── AccountController.cs    # User authentication
│   ├── AdminController.cs      # Admin dashboard & reports
│   ├── HomeController.cs       # Home page
│   └── ReportController.cs     # Report submission
├── Data/
│   ├── ApplicationDbContext.cs # EF Core DbContext
│   └── DbInitializer.cs        # Database seeding
├── Models/
│   ├── ApplicationUser.cs      # Custom Identity user
│   ├── Notification.cs         # Notification entity
│   ├── Report.cs               # Report entity
│   └── ViewModels/
│       ├── CreateReportViewModel.cs
│       ├── LoginViewModel.cs
│       └── RegisterViewModel.cs
├── Services/
│   └── NotificationService.cs  # Notification logic
├── Views/
│   ├── Account/
│   ├── Admin/
│   ├── Home/
│   ├── Report/
│   └── Shared/
├── wwwroot/
├── appsettings.json
├── Program.cs
└── ReportingApp.csproj
```

## Database Tables

The application creates the following tables:

### Identity Tables (Auto-generated)
- AspNetUsers
- AspNetRoles
- AspNetUserRoles
- AspNetUserClaims
- AspNetUserLogins
- AspNetUserTokens
- AspNetRoleClaims

### Custom Tables
- **Reports**: Stores user-submitted reports
  - Id, Message, CreatedAt, UserId, UserEmail
- **Notifications**: Stores admin notifications
  - Id, ReportContent, ReportingUserEmail, Status, CreatedAt, ReportId

## User Roles

### Admin Role
- Access to Admin Dashboard (`/Admin/Index`)
- View all reports (`/Admin/Reports`)
- View notifications (`/Admin/Notifications`)
- Mark reports as read

### User Role
- Submit reports (`/Report/Create`)
- View own reports (`/Report/MyReports`)

## API Endpoints

| Route | Method | Authorization | Description |
|-------|--------|---------------|-------------|
| `/` | GET | Anonymous | Home page |
| `/Account/Register` | GET/POST | Anonymous | User registration |
| `/Account/Login` | GET/POST | Anonymous | User login |
| `/Account/Logout` | POST | Authenticated | User logout |
| `/Report/Create` | GET/POST | Authenticated | Submit report |
| `/Report/MyReports` | GET | Authenticated | View own reports |
| `/Admin/Index` | GET | Admin | Admin dashboard |
| `/Admin/Reports` | GET | Admin | All reports |
| `/Admin/Notifications` | GET | Admin | All notifications |
| `/Admin/MarkAsRead` | POST | Admin | Mark notification as read |
| `/Admin/MarkAllAsRead` | POST | Admin | Mark all as read |

## Technologies Used

- ASP.NET Core 8.0
- Entity Framework Core 8.0
- ASP.NET Core Identity
- Pomelo.EntityFrameworkCore.MySql 8.0
- Bootstrap 5.3
- Bootstrap Icons

## License

This project is licensed under the MIT License.
