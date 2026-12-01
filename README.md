# .NET Web API with Oracle Database
## Prerequisites

Before running the project, make sure you have installed:

- [.NET SDK](https://dotnet.microsoft.com/download)
- [Oracle Database XE 21c](https://www.oracle.com/database/technologies/xe-downloads.html)
- [Oracle SQL Developer](https://www.oracle.com/database/sqldeveloper/)
- [Git](https://git-scm.com/downloads)

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/YOUR_REPOSITORY.git
```

Navigate to the project directory:

```bash
cd YOUR_REPOSITORY
```

### 2. Restore Dependencies

Restore the required NuGet packages:

```bash
dotnet restore
```

### 3. Configure Oracle Database

Make sure your Oracle Database instance is running.

Create a dedicated database user for the application.

Example:

```sql
CREATE USER MVC_APP IDENTIFIED BY YourPassword;

GRANT CREATE SESSION TO MVC_APP;
GRANT CREATE TABLE TO MVC_APP;
GRANT CREATE SEQUENCE TO MVC_APP;
GRANT CREATE TRIGGER TO MVC_APP;
```

Adjust the privileges according to the application's requirements.

### 4. Configure the Connection String

This project does not include actual database credentials for security reasons.

Configure your local connection string using .NET User Secrets.

Initialize User Secrets:

```bash
dotnet user-secrets init
```

Set the Oracle connection string:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "User Id=MVC_APP;Password=YourPassword;Data Source=localhost:1521/xe"
```

Update the connection string name if your application uses a different configuration key.

**Example Oracle connection string:**

```text
User Id=MVC_APP;Password=YourPassword;Data Source=localhost:1521/xe
```

### 5. Apply Entity Framework Core Migrations

Install the EF Core command-line tools if they are not already installed:

```bash
dotnet tool install --global dotnet-ef
```

Apply the existing database migrations:

```bash
dotnet ef database update
```

This will create the required database tables based on the project's existing migrations.

> Make sure the Oracle EF Core provider and EF Core tools are compatible with the project's installed EF Core version.

### 6. Run the Application

Start the API:

```bash
dotnet run
```

The application will start using the configured launch profile.

### 7. Test the API

Once the application is running, open the Scalar URL displayed in your terminal.

Example:

```text
https://localhost:7001/scalar
```

You can use Scalar UI to explore and test the available API endpoints.

## API Endpoints

The following is an example of the CRUD endpoint structure. Refer to the actual controllers for the complete endpoint list.

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/fruits` | Retrieve all fruits |
| GET | `/api/fruits/{id}` | Retrieve a fruit by ID |
| POST | `/api/fruits` | Create a new fruit |
| PUT | `/api/fruits/{id}` | Update an existing fruit |
| DELETE | `/api/fruits/{id}` | Delete a fruit |

## Troubleshooting

**1. Unable to connect to Oracle Database**

- Verify that Oracle Database is running.
- Check the hostname, port, and service name.
- Verify your database username and password.

**2. Database tables are missing**

Run:

```bash
dotnet ef database update
```

**3. Entity Framework Core command not found**

Install the EF Core CLI:

```bash
dotnet tool install --global dotnet-ef
```
