# CSV import (SSIS)

The package `etl/IntegrationServ/Package.dtsx` imports `etl/incidents.csv` into the database in three steps:

1. Clears the holding table `dbo.StagingIncident`.
2. Loads the CSV rows into the holding table.
3. Runs `dbo.ImportIncidents`, which adds the valid rows to `dbo.Incident` and saves the invalid rows in `dbo.ImportError`.

## How to run

1. In Visual Studio, install the **SQL Server Integration Services Projects** extension.
2. Open `etl/IntegrationServ/IntegrationServ.dtproj`.
3. If your SQL Server isn't `RAVALI\SQLEXPRESS`, change the database connection to point at it.
4. Press F5. All three steps should turn green.
5. Check the result in SSMS:

       SELECT * FROM dbo.ImportError;

Expected result: 3 rows imported and 4 rejected (unknown facility, bad date, bad status, missing summary).
Running the import again doesn't create duplicate incidents, but it logs the 4 bad rows again.
