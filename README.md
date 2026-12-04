# PharmaPro

PharmaPro is a pharmacy sales and inventory management system built with ASP.NET Core 8, Entity Framework Core, and a lightweight HTML/CSS/JavaScript frontend.

It covers:

- JWT authentication and role-based access (`Admin`, `SalesClerk`, `StockManager`)
- Medicine catalog, categories, and suppliers
- Stock-in deliveries with batch numbers, expiry dates, and cost prices
- FEFO (First Expired, First Out) sales allocation at the POS
- Sale voiding with stock restoration
- Inventory movement history and low-stock / near-expiry alerts
- Dashboard summaries, sales trends, and best-selling products

## Technology stack

| Layer | Technology |
|---|---|
| Backend | .NET 8 / ASP.NET Core Web API |
| Data access | Entity Framework Core 8 |
| Database | SQLite by default; SQL Server supported |
| Frontend | HTML5, CSS3, vanilla JavaScript |
| Authentication | JWT Bearer tokens |
| Tests | xUnit, Moq, SQLite test database |

## Repository layout

```text
PharmaPro.sln
src/
  PharmaPro.API/             Web API, static frontend, Swagger
  PharmaPro.Core/            Entities, DTOs, enums, interfaces, settings
  PharmaPro.Infrastructure/  EF Core DbContext, configurations, migrations, seed data
  PharmaPro.Services/        Business logic and transaction handling
tests/
  PharmaPro.Tests/           Service-level unit tests
docs/
  requirements/              Functional and non-functional requirements
  design/                    Data model, sequence diagrams, wireframes
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Optional: SQL Server (LocalDB, Docker, or a full instance) if you do not want to use SQLite

## Quick start

The default configuration uses SQLite, so no database server is required.

```bash
dotnet restore PharmaPro.sln
dotnet build PharmaPro.sln
dotnet test PharmaPro.sln
dotnet run --project src/PharmaPro.API --launch-profile http
```

Then open:

- Application: <http://localhost:5144/>
- Swagger UI: <http://localhost:5144/swagger>
- OpenAPI JSON: <http://localhost:5144/swagger/v1/swagger.json>

The SQLite database is created automatically at `src/PharmaPro.API/pharmapro.db` on first run. It is ignored by Git.

## Seeded demo accounts

The database seeder creates these accounts when the database is empty:

| Role | Email | Password |
|---|---|---|
| Admin | `admin@pharmacy.local` | `Admin@123` |
| Sales Clerk | `sara@pharmacy.local` | `Clerk@123` |
| Stock Manager | `omar@pharmacy.local` | `Stock@123` |

The login page also provides quick-autofill buttons for these accounts. Change or remove the demo accounts before any non-demo deployment.

## Configuration

### JWT secret

Local development uses a fallback key when no secret is configured. For shared or production deployments, set a real key with User Secrets or an environment variable.

User Secrets:

```bash
cd src/PharmaPro.API
dotnet user-secrets init
dotnet user-secrets set "JwtSettings:SecretKey" "YourLongSecretAtLeast32Chars!"
```

Environment variable:

```bash
export JwtSettings__SecretKey="YourLongSecretAtLeast32Chars!"
```

The JWT issuer and audience are configured in `src/PharmaPro.API/appsettings.json`.

### SQL Server

To use SQL Server instead of SQLite, update `src/PharmaPro.API/appsettings.json`:

```json
{
  "DatabaseProvider": "SqlServer",
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PharmaProDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
  }
}
```

On Linux or Docker, use SQL authentication (`User Id` / `Password`) instead of `Trusted_Connection=True`, or configure an appropriate integrated-security provider.

SQL Server databases are migrated automatically at startup. SQLite databases are created with `EnsureCreated`; delete `pharmapro.db` if you need a clean local database.

### Other settings

| Key | Purpose | Default |
|---|---|---|
| `DatabaseProvider` | `Sqlite` or `SqlServer` | `Sqlite` |
| `ConnectionStrings:SqliteConnection` | SQLite database file | `Data Source=pharmapro.db` |
| `ConnectionStrings:DefaultConnection` | SQL Server connection string | `PharmaProDB` on localhost |
| `JwtSettings:ExpiryMinutes` | Access-token lifetime | `60` |
| `AppSettings:LowStockThresholdDefault` | Default low-stock threshold | `10` |
| `AppSettings:NearExpiryDays` | Near-expiry alert window | `30` |

## API overview

All endpoints except login require a bearer token. Responses use a consistent envelope with `success`, `data`, `message`, `errors`, and optional pagination metadata.

| Area | Base route |
|---|---|
| Authentication | `/api/auth` |
| Dashboard | `/api/dashboard` |
| Products | `/api/products` |
| Categories | `/api/categories` |
| Suppliers | `/api/suppliers` |
| Stock-in deliveries | `/api/stock-ins` |
| Batches and adjustments | `/api/batches` |
| Stock movements | `/api/stock-movements` |
| Sales / POS | `/api/sales` |
| Users (Admin only) | `/api/users` |

Use Swagger UI for the complete request/response contract.

## Build and test

```bash
dotnet build PharmaPro.sln --no-restore -warnaserror
dotnet test PharmaPro.sln --no-build
```

The current suite contains service-level tests for catalog rules, stock-in validation, FEFO sales allocation, sale voiding, and dashboard calculations.

## Documentation

- Product vision: `project-vision.md`
- Requirements: `docs/requirements/`
- Data model and design notes: `docs/design/`
- User stories: `docs/user-stories/`

## Production notes

- Set a real JWT secret; do not rely on the development fallback.
- Restrict CORS origins and consider disabling Swagger outside Development.
- Replace the seeded demo accounts or gate seeding by environment.
- Use HTTPS and a production-grade database backup strategy.
