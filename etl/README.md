# Build the import package (SSIS)

SSIS moves data from a file into the database. You build this one by hand, which is good interview practice.

1. In Visual Studio, install the extension **SQL Server Integration Services Projects**.
2. Create a new **Integration Services Project** inside the `etl` folder.
3. Add an **OLE DB connection** to the `IncidentLogbook` database on `localhost`.
4. Add a **Flat File connection** to `etl/incidents.csv`. Tick "column names in the first row".
   Under Advanced, set the text widths: Institution 100, Category 50, OccurredOn 30, Status 20, Summary 400.
5. On **Control Flow**, add three steps and connect them in this order:
   1. Execute SQL Task: `DELETE dbo.StagingIncident;`
   2. Data Flow Task: Flat File Source -> OLE DB Destination (`dbo.StagingIncident`)
   3. Execute SQL Task: `EXEC dbo.ImportIncidents;`
6. Press F5. All three steps should turn green.
7. Check the result in SSMS: `SELECT * FROM dbo.ImportError;`

You should see **3 rows imported and 4 rejected** (unknown institution, bad date, bad status, missing summary).
Running it again does not create duplicate incidents, but the 4 bad rows are logged again.

Commit your finished project to this folder.
