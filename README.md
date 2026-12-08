# Customer CRUD (Technical Test)

Desktop application for managing customers and customer types, built as a technical assessment.

## Features
- Create, read, update and delete customers and customer types
- SQL Server database with a setup script (`DB/DB.sql`)
- Data access with Entity Framework Core

## Tech stack
- C# / .NET 5 (Windows Forms)
- Entity Framework Core 5 + SQL Server
- **Model-View-Presenter (MVP)** architecture: `Model/`, `View/`, `Presenter/`

## Getting started
1. Run `DB/DB.sql` on a SQL Server instance (run it more than once if needed so every database object is created).
2. Update the connection string in `App.config`.
3. Open `TechnicalTest.sln` in Visual Studio and run the `CustomerCrudTest` project.
