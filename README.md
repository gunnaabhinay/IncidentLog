# IncidentLog

IncidentLog is a web app for recording incidents at facilities. All the data in it is made up.

## What it does

- **Web app (.NET 10, Razor Pages):** sign in, search incidents by facility and date range, and add or edit incidents.
- **Roles:** an Editor can add and change incidents. A Viewer can only read them.
- **REST API:** `GET /api/incidents`, `GET /api/incidents/{id}` and `POST /api/incidents` (Editors only).
- **SQL Server database:** the tables, 1 million rows of sample data, and stored procedures for every read and write. Each change is saved in an audit log.
- **CSV import (SSIS):** loads `etl/incidents.csv` into a holding table, imports the valid rows, and saves the bad rows in `dbo.ImportError`.
- **Reports (SSRS):** a monthly summary per facility. Select a total to see the incidents behind it.
- **Accessibility tests:** automated axe checks against WCAG 2.1 AA, using Playwright.
- **Azure DevOps pipeline:** builds the app and runs the tests on every push to `main`.

## Folders

| Folder | Contents |
|---|---|
| `src/` | Web app and REST API |
| `database/` | SQL scripts for the tables, sample data, procedures and the index demo |
| `etl/` | SSIS import project and the sample CSV file |
| `ReportingProj/` | SSRS report project |
| `tests/` | Accessibility tests |
| `azure-pipelines.yml` | Build and test pipeline |

## Requirements (Windows)

- Visual Studio 2022 or later
- .NET 10 SDK
- SQL Server 2022 with Integration Services, plus SQL Server Reporting Services
- SQL Server Management Studio (SSMS)

## How to run

1. **Create the database.** In SSMS, run `database/01_tables.sql`, then `02_seed.sql`, then `03_procedures.sql`. Run them only once. The seed script takes a few minutes.
2. **Optional: see the effect of the index.** Turn on the actual execution plan (Ctrl+M) and run `database/04_tuning_demo.sql`. Compare the logical reads before and after the index.
3. **Point the app at your server.** In `src/IncidentLog/appsettings.json`, set `ConnectionStrings:IncidentLog` to your SQL Server.
4. **Start the app.**

       dotnet run --project src/IncidentLog

   Open http://localhost:5080 and sign in as Editor or Viewer.
5. **Run the import.** Follow `etl/README.md`.
6. **Open the reports.** Follow `ReportingProj/README.md`.
7. **Run the tests.** The tests use sample data, so SQL Server isn't needed.

       dotnet build
       pwsh tests/IncidentLog.Tests/bin/Debug/net10.0/playwright.ps1 install chromium
       dotnet test

## Limitations

- Sign-in has no password. It works only in Development mode and doesn't provide real security.
- The pipeline builds and tests the app, but doesn't deploy it.
- The facility and category names appear in both the seed script and the C# code.
