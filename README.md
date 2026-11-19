# CompanyManagementAPI

ASP.NET Core Web API challenge built with .NET 10, Entity Framework Core 10, and SQL Server.

## Requirements
- .NET 10 SDK
- SQL Server or SQL Server LocalDB
- Visual Studio 2026 (or a compatible editor)
- Postman (for endpoint verification)

## Open the project
1. Extract `CompanyManagementAPI.zip`.
2. Open `CompanyManagementAPI.csproj` in Visual Studio, or open the folder.
3. Wait for NuGet restore to finish.

## Database connection
The default connection string in `appsettings.json` uses SQL Server LocalDB:

`Server=(localdb)\\MSSQLLocalDB;Database=CompanyManagementDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`

If you use SQL Server Express, replace it with a connection string for your SQL Server instance, for example:

`Server=.\\SQLEXPRESS;Database=CompanyManagementDB;Trusted_Connection=True;TrustServerCertificate=True;`

## Create/update the database
The project includes an InitialCreate migration and model snapshot.

Install the EF command-line tool if it is not already installed:

```bash
dotnet tool install --global dotnet-ef --version 10.0.0
```

From the folder containing `CompanyManagementAPI.csproj`, run:

```bash
dotnet restore
dotnet ef database update
dotnet run
```

If `dotnet-ef` is already installed, update it with:

```bash
dotnet tool update --global dotnet-ef --version 10.0.0
```

## Main routes

### Departments
| Method | Route | Purpose |
|---|---|---|
| GET | `/api/departments` | All departments with employees |
| GET | `/api/departments/2` | Department by ID with employees |
| POST | `/api/departments` | Create department |
| PUT | `/api/departments/2` | Update department |
| DELETE | `/api/departments/2` | Delete department (blocked if employees exist) |
| GET | `/api/departments/2/employees` | Employees in department |
| GET | `/api/departments/3/employees/10` | Employee only if it belongs to department 3 |

### Employees
| Method | Route | Purpose |
|---|---|---|
| GET | `/api/employees?pageNumber=1&pageSize=10` | Employees with pagination |
| GET | `/api/employees/5` | Employee by ID with department |
| POST | `/api/employees` | Create employee |
| PUT | `/api/employees/5` | Update employee |
| DELETE | `/api/employees/5` | Delete employee |
| GET | `/api/employees/department/2` | Employees by department |
| GET | `/api/employees/salary/10000` | Employees with exact salary |
| GET | `/api/employees/search` | Search route without name (returns all) |
| GET | `/api/employees/search/ahmed` | Search by name |
| GET | `/api/employees/filter?departmentId=2&minSalary=5000&maxSalary=15000` | Optional query filters |
| GET | `/api/employees/sort-by-salary?descending=true` | Salary sorting |
| GET | `/api/employees/by-name/Ahmed` | Alpha-constrained name route |

## Example request bodies

### Create department
```json
{
  "name": "IT",
  "description": "Information Technology",
  "location": "Cairo"
}
```

### Create employee
```json
{
  "fullName": "Ahmed Ali",
  "email": "ahmed.ali@example.com",
  "salary": 10000,
  "hireDate": "2026-11-19T00:00:00",
  "departmentId": 1
}
```

## HTTP responses
- `200 OK`: successful GET or update
- `201 Created`: successful creation
- `204 No Content`: successful deletion
- `400 Bad Request`: invalid input, duplicate email, missing DepartmentId, or blocked department deletion
- `404 Not Found`: requested resource does not exist

## Notes
- Exactly two API controllers are included: `DepartmentsController` and `EmployeesController`.
- Email is validated and uniquely indexed.
- Salary must be greater than zero.
- DepartmentId is checked before employee creation/update.
- EF Core database operations use async methods.
- Department deletion is restricted while employees are assigned to it.
