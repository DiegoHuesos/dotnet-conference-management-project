# Conference Management System

A 2020 database coursework project for managing conference submissions. The Windows desktop interface includes screens for looking up authors and articles, registering submissions, and reviewing results.

## Application workflow

**Search results.** Searching by author and date returns the article, its coauthors, their institution, and the conference.

![Search results for Database Design at Demo Data Conference](docs/screenshots/search-results.png)

| Register a presentation | Confirmation |
| --- | --- |
| <img src="docs/screenshots/registration-form.png" alt="Registration form for Query Optimization at Demo Data Conference" width="560"> | <img src="docs/screenshots/registration-confirmation.png" alt="Dialog confirming the presentation was saved" width="240"> |

## Requirements

| For | Required |
| --- | --- |
| Building and running the desktop app | Windows, Visual Studio with **.NET desktop development**, and the **.NET Framework 4.7.2 targeting pack**. |
| Restoring dependencies | NuGet access to restore **Entity Framework 6.4.0** from [packages.config](src/ConferenceManagement/packages.config). |
| Trying the database workflows | A local SQL Server instance and a Windows account that can create the demo database and read and write its data. The examples use SSMS to run the setup script. |

The project was built with Visual Studio Community 2026 and tested locally with SQL Server 2025 Standard Developer.

## Set up the demo database

1. In SSMS, connect to `localhost` using **Windows Authentication**.
2. Open [initialize-sistema-congresos.sql](database/initialize-sistema-congresos.sql) and press **F5**. The script initializes a new or empty `SistemaCongresos` database with ten tables and fictional sample data.
3. The [application configuration](src/ConferenceManagement/App.config) already points to `localhost` with Windows Authentication. If you use a named instance, update the server address in the connection strings before building.

## Build and run

1. Open [ConferenceManagement.sln](src/ConferenceManagement/ConferenceManagement.sln) in Visual Studio.
2. Restore NuGet packages if Visual Studio does not restore them automatically.
3. Press **F5** to build and open the app. The main window can open before database setup. Initialize the database before opening the search or registration forms.

## Try the sample workflows

- **Search**. Open **Artículos → Consulta**, choose **Ana Demo**, set **A partir de** to **November 1, 2026**, and click **Buscar**. The seeded **Database Design** presentation appears with both coauthors.
- **Register**. Open **Artículos → Registro** and choose **Query Optimization** and **Demo Data Conference**. Enter **November 13, 2026**, **10:00**, and **Ana Demo**, then click **Registrar evento**. The app saves the presentation in `dbo.Presenta`. Registering the same article at the same conference again displays a duplicate message.

## Architecture

| Component | Role |
| --- | --- |
| **C# and .NET Framework 4.7.2** | Language and runtime target for the desktop application. |
| **Windows Forms** | Provides the menus, forms, and data grids used to work with conference records. |
| **Entity Framework 6.4** | Maps database entities through the included [EDMX model](src/ConferenceManagement/ModeloCongreso.edmx). |
| **ADO.NET SqlClient** | Fills datasets for forms that use direct SQL queries. |
| **SQL Server** | Hosts the `SistemaCongresos` database used by both data access paths. |
