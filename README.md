# Incident Logbook

A small demo app that records incidents at facilities. **All data is made up.**

## The parts, in simple words

| Folder | What it is | What it shows |
|---|---|---|
| `database/` | Tables, fake data, stored procedures (saved SQL commands) | SQL design and tuning |
| `etl/` | Imports a CSV file and rejects bad rows | SSIS |
| `reports/` | Monthly totals you can click into | SSRS |
| `src/` | Website and REST API (a way for other programs to use the app) | .NET, C#, HTML, Sass |
| `tests/` | A robot checks pages for accessibility problems | WCAG 2.1 AA, axe |
| `azure-pipelines.yml` | Builds and tests automatically | Azure DevOps |
| `docs/` | Your test notes and screenshots | Proof of your work |

## What you need (Windows)

- Visual Studio, .NET 10 SDK
- SQL Server 2022 Developer edition, with Integration Services and Reporting Services (SSRS is a separate download)
- SQL Server Management Studio (SSMS)

## Steps

**1. Database.** In SSMS, run these in order: `01_tables.sql`, `02_seed.sql`, `03_procedures.sql`.
Run 01 and 02 once only. The seed adds 1 million rows, so give it a few minutes.

**2. Tuning demo.** Turn on the actual execution plan (Ctrl+M) and run `04_tuning_demo.sql`.
Write down the "logical reads" before and after. Fewer reads means less work for the database.

**3. App.** In a terminal in this folder:

    dotnet run --project src/IncidentLogbook

Open http://localhost:5080. Sign in as Editor (can change data) or Viewer (can only read).

**4. Import.** Follow `etl/README.md`.

**5. Reports.** Follow `reports/README.md`.

**6. Accessibility tests.**

    dotnet build
    pwsh tests/IncidentLogbook.Tests/bin/Debug/net10.0/playwright.ps1 install chromium
    dotnet test

(`pwsh` is PowerShell 7. These tests use fake data, so SQL Server is not needed.)
Then test by hand with JAWS or NVDA and fill in `docs/accessibility-log.md`.

**7. GitHub.** Create an empty repository, then:

    git remote add origin <your-repository-address>
    git push -u origin main

**8. Pipeline.** In Azure DevOps, create a pipeline from your GitHub repository and pick `azure-pipelines.yml`.

## Say it in the interview

- **SQL:** "My search scanned the whole table. I added an index and compared the date column directly, so SQL Server could jump to the rows it needed."
- **SSIS:** "I load into a holding table first, so bad rows never reach the real table."
- **SSRS:** "The summary shows totals. Clicking a number shows the records behind it."
- **Accessibility:** "Every field has a label, errors are listed and linked, and the keyboard focus is visible. A scanner cannot catch everything, so I also test by hand."
- **Security:** "The app uses stored procedures with parameters, checks roles, and logs who changed what."

## What this demo does not do

- The sign-in has no password. It works only in Development mode and is not real security.
- The pipeline builds and tests. It does not deploy.
- Institution and category names are listed both in the seed script and in the C# code.
- The page style is Bootstrap and Sass. It does not use Material.
