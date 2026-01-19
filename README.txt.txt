# CoreCommerce API

Production-like backend project built with **.NET 8**, focused on **APIs**, **system integrations**, and **reliable backend design**.

## Tech Stack
- .NET 8 (Minimal APIs)
- PostgreSQL + EF Core
- Swagger / OpenAPI

## Running locally

### 1) Start PostgreSQL
Use your local Postgres or run it with Docker (coming soon).

### 2) Configure connection string
Edit:
`src/CoreCommerce.Api/appsettings.Development.json`

### 3) Run migrations
From the repository root:
```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate -p src/CoreCommerce.Infrastructure -s src/CoreCommerce.Api
dotnet ef database update -p src/CoreCommerce.Infrastructure -s src/CoreCommerce.Api
