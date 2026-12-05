# Conference Management System

A 2020 database coursework project for managing conference submissions. The Windows desktop interface includes screens for looking up authors and articles, registering submissions, and reviewing results.

## Application workflow

**Search results.** Searching by author and date returns the article, its coauthors, their institution, and the conference.

![Search results for Database Design at Demo Data Conference](docs/screenshots/search-results.png)

| Register a presentation | Confirmation |
| --- | --- |
| <img src="docs/screenshots/registration-form.png" alt="Registration form for Query Optimization at Demo Data Conference" width="560"> | <img src="docs/screenshots/registration-confirmation.png" alt="Dialog confirming the presentation was saved" width="240"> |

## Architecture

| Component | Role |
| --- | --- |
| **C# and .NET Framework 4.7.2** | Language and runtime target for the desktop application. |
| **Windows Forms** | Provides the menus, forms, and data grids used to work with conference records. |
| **Entity Framework 6.4** | Maps database entities through the included [EDMX model](src/ConferenceManagement/ModeloCongreso.edmx). |
| **ADO.NET SqlClient** | Fills datasets for forms that use direct SQL queries. |
| **SQL Server** | Hosts the `SistemaCongresos` database used by both data access paths. |

## Build on Windows

1. Install Visual Studio with **.NET desktop development** and the **.NET Framework 4.7.2 targeting pack**.
2. Open [ConferenceManagement.sln](src/ConferenceManagement/ConferenceManagement.sln) and restore NuGet packages.
3. Build the solution. To launch the desktop application, press **F5**.

The build was verified with Visual Studio Community 2026 and Entity Framework restored from NuGet.

## Connect a local database

The [application configuration](src/ConferenceManagement/App.config) uses Windows Authentication and points to `SistemaCongresos` on `localhost`. Update the SQL Server address in the connection strings if you use a named instance. In SQL Server Management Studio, connect to your local instance with Windows Authentication and run [initialize-sistema-congresos.sql](database/initialize-sistema-congresos.sql) with F5. The script creates the ten tables and their relationships from the Entity Framework model and loads fictional sample records. Run it against a new or empty database.
