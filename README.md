# Customer Management

[![CI](https://github.com/JoseVidal-2295/TechnicalTest/actions/workflows/ci.yml/badge.svg)](https://github.com/JoseVidal-2295/TechnicalTest/actions/workflows/ci.yml)

Windows Forms application for managing customers, customer types and invoices with
ITBIS (Dominican Republic VAT) calculation. It started as a technical assessment and
was later refactored into a layered .NET 8 solution.

## Features

- Create, update, search and delete customer types and customers
- Activate or deactivate customers instead of deleting those with history
- Create invoices with multiple lines and ITBIS rates of 18%, 16% or exempt
- Totals calculated in the domain model and validated before saving

## Architecture

```
src/
├── CustomerManagement.Domain          Entities, invariants and tax calculation (no dependencies)
├── CustomerManagement.Application     Use-case services and repository interfaces
├── CustomerManagement.Infrastructure  EF Core 8 persistence for SQL Server
└── CustomerManagement.WinForms        Windows Forms UI hosted with the .NET Generic Host
tests/
└── CustomerManagement.UnitTests       xUnit tests for the domain and application layers
database/
└── schema.sql                         Idempotent database creation script
```

Dependencies point inwards: the UI depends on the application layer, the infrastructure
implements the application's repository interfaces, and the domain depends on nothing.

Design decisions:

- **Rich domain model.** Entities validate their own state, and invoice totals are
  calculated by `Invoice` and `TaxRate` rather than in the form.
- **Short-lived `DbContext`.** Repositories use `IDbContextFactory` so each operation gets a
  fresh context, which suits long-lived desktop windows.
- **Explicit business rules.** For example, a customer type cannot be deleted while it is
  assigned to customers, and a customer with invoices can only be deactivated.
- **Centralized error handling.** Validation errors are shown to the user, and unexpected
  errors are logged through `ILogger`.

## Tech stack

C# 12 · .NET 8 · Windows Forms · Entity Framework Core 8 · SQL Server · Microsoft.Extensions.Hosting · xUnit · GitHub Actions

## Getting started

### Prerequisites

- Windows 10 or later
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server, SQL Server Express or LocalDB (installed with Visual Studio)

### Setup

1. Create the database:

   ```powershell
   sqlcmd -S "(localdb)\MSSQLLocalDB" -i database/schema.sql
   ```

2. If you are not using LocalDB, update `ConnectionStrings:CustomerManagement` in
   `src/CustomerManagement.WinForms/appsettings.json`.

3. Run the application:

   ```powershell
   dotnet run --project src/CustomerManagement.WinForms
   ```

### Running the tests

```powershell
dotnet test
```
