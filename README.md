# FinFlow — Customer Onboarding Demo

FinFlow is an independent portfolio application demonstrating a basic customer onboarding workflow using ASP.NET Core MVC, Entity Framework Core and SQL Server.

> **Demo safety:** Use fictional data only. This project does not perform KYC, connect to government identity systems, verify documents, process payments, or provide financial services. Never enter Aadhaar, PAN, passport details, real customer data or actual identity documents.

## Current functionality
- Create customer onboarding records with server-side validation
- Search customers by name, email or demo identity reference
- Filter by onboarding status
- Update status: Draft, Submitted, InReview, Approved, Rejected
- Record basic audit entries for creation and status changes
- Unique indexes for email and demo identity reference
- EF Core SQL Server persistence and no-tracking read queries

## Tech stack
ASP.NET Core MVC · C# / .NET 10 · EF Core 10 · SQL Server · Bootstrap 5

## Prerequisites
- .NET 10 SDK
- SQL Server LocalDB, SQL Server Express or SQL Server
- EF Core CLI: `dotnet tool install --global dotnet-ef`

## Run locally
From the repository root:
```bash
dotnet restore
dotnet tool update --global dotnet-ef
dotnet ef migrations add InitialCreate --project src/FinFlow.Web
dotnet ef database update --project src/FinFlow.Web
dotnet run --project src/FinFlow.Web
```
The default connection string uses SQL Server LocalDB. Update `src/FinFlow.Web/appsettings.json` for your SQL Server instance.

## Planned milestones
1. Unit and integration tests
2. Pagination and dashboard aggregate queries
3. Authentication and role-based authorization
4. Safe demo document metadata workflow (no real identity uploads)
5. Audit history view
6. REST API and OpenAPI documentation
7. CI build workflow

## License
MIT — see [LICENSE](LICENSE).
