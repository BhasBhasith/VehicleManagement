# Vehicle Management System

ASP.NET Core 8 Web Application built with Clean Architecture.

## Solution Structure

- **VehicleManagement.Domain** - Entities and Enums
- **VehicleManagement.Application** - DTOs, Interfaces, Services, CQRS (Commands/Queries)
- **VehicleManagement.Infrastructure** - DbContext, Repositories, SQL Scripts
- **VehicleManagement.Web** - Controllers, Views, Authentication, UI

## Prerequisites

- .NET 8 SDK
- SQL Server or SQL Server LocalDB

## Configuration

Update the connection string in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=VehicleManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

For full SQL Server:
```json
"DefaultConnection": "Server=YOUR_SERVER;Database=VehicleManagementDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True"
```

## Running the Application

1. Build the solution:
   ```bash
   dotnet build
   ```

2. Apply migrations (optional - runs automatically on startup):
   ```bash
   cd VehicleManagement.Web
   dotnet ef database update --project ..\VehicleManagement.Infrastructure --context AppDbContext
   ```

3. Run the application:
   ```bash
   cd VehicleManagement.Web
   dotnet run
   ```

4. Navigate to https://localhost:5001 (or the URL shown in the console)

## Default Login

- **Email:** superadmin@vehiclemgmt.com
- **Password:** SuperAdmin@123

## Roles

- **SuperAdmin** - Full access to all menus and features
- **Admin** - Dashboard + Master.Vehicle (Create, Edit, Delete)
- **User** - Dashboard + Master.Vehicle (View only)

## Database Scripts

SQL scripts are located in `VehicleManagement.Infrastructure/Database/Scripts/`:
- `01_CreateVehicleTable.sql` - Creates the Vehicles table
- `02_UpdateVehicleTable.sql` - Placeholder for future schema updates

## Architecture

- **Repository Pattern** - All database access goes through repositories
- **CQRS** - CreateVehicleCommand, UpdateVehicleCommand, GetVehicleListQuery
- **Dependency Injection** - Services registered in Program.cs
- **Role-Based Authorization** - Menu visibility and actions controlled by roles
