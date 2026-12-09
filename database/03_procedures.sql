-- Stored procedures used by the app, the reports and the import.
USE IncidentLogbook;
GO
CREATE OR ALTER PROCEDURE dbo.SearchIncidents
    @InstitutionId int, @From date, @To date
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (100) i.IncidentId, i.OccurredOn, c.Name AS Category, i.Status, i.Summary
    FROM dbo.Incident i
    JOIN dbo.Category c ON c.CategoryId = i.CategoryId
    WHERE i.InstitutionId = @InstitutionId
      AND i.OccurredOn >= @From
      AND i.OccurredOn < DATEADD(DAY, 1, CAST(@To AS datetime2(0)))
    ORDER BY i.OccurredOn DESC;
END
GO
CREATE OR ALTER PROCEDURE dbo.GetIncident @IncidentId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IncidentId, InstitutionId, CategoryId, OccurredOn, Status, Summary
    FROM dbo.Incident WHERE IncidentId = @IncidentId;
END
GO
CREATE OR ALTER PROCEDURE dbo.SaveIncident
    @IncidentId int, @InstitutionId int, @CategoryId int, @OccurredOn datetime2(0),
    @Status varchar(10), @Summary nvarchar(200), @User nvarchar(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @Action varchar(10) = 'Update';
    BEGIN TRANSACTION;
        IF @IncidentId = 0
        BEGIN
            INSERT dbo.Incident (InstitutionId, CategoryId, OccurredOn, Status, Summary)
            VALUES (@InstitutionId, @CategoryId, @OccurredOn, @Status, @Summary);
            SET @IncidentId = SCOPE_IDENTITY();
            SET @Action = 'Create';
        END
        ELSE
        BEGIN
            UPDATE dbo.Incident
            SET InstitutionId = @InstitutionId, CategoryId = @CategoryId,
                OccurredOn = @OccurredOn, Status = @Status, Summary = @Summary
            WHERE IncidentId = @IncidentId;
            IF @@ROWCOUNT = 0 THROW 50001, 'Incident not found.', 1;
        END
        INSERT dbo.AuditLog (IncidentId, Action, ChangedBy) VALUES (@IncidentId, @Action, @User);
    COMMIT;
    SELECT @IncidentId;
END
GO
CREATE OR ALTER PROCEDURE dbo.MonthlySummary @Year int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT n.InstitutionId, n.Name AS Institution, MONTH(i.OccurredOn) AS MonthNumber,
           COUNT(*) AS Total,
           SUM(CASE WHEN i.Status = 'Open' THEN 1 ELSE 0 END) AS OpenCount
    FROM dbo.Incident i
    JOIN dbo.Institution n ON n.InstitutionId = i.InstitutionId
    WHERE i.OccurredOn >= DATEFROMPARTS(@Year, 1, 1)
      AND i.OccurredOn < DATEFROMPARTS(@Year + 1, 1, 1)
    GROUP BY n.InstitutionId, n.Name, MONTH(i.OccurredOn);
END
GO
CREATE OR ALTER PROCEDURE dbo.IncidentDetail @InstitutionId int, @Year int, @Month int
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Start date = DATEFROMPARTS(@Year, @Month, 1);
    SELECT TOP (500) i.IncidentId, i.OccurredOn, c.Name AS Category, i.Status, i.Summary
    FROM dbo.Incident i
    JOIN dbo.Category c ON c.CategoryId = i.CategoryId
    WHERE i.InstitutionId = @InstitutionId
      AND i.OccurredOn >= @Start AND i.OccurredOn < DATEADD(MONTH, 1, @Start)
    ORDER BY i.OccurredOn DESC;
END
GO
-- Moves good staging rows into Incident and records why bad rows were rejected.
CREATE OR ALTER PROCEDURE dbo.ImportIncidents
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SELECT s.*, n.InstitutionId, c.CategoryId,
           TRY_CONVERT(datetime2(0), s.OccurredOn, 120) AS ParsedDate,
           CASE
             WHEN n.InstitutionId IS NULL THEN 'Unknown institution'
             WHEN c.CategoryId IS NULL THEN 'Unknown category'
             WHEN TRY_CONVERT(datetime2(0), s.OccurredOn, 120) IS NULL THEN 'Bad date'
             WHEN ISNULL(s.Status, '') NOT IN ('Open','Closed') THEN 'Bad status'
             WHEN ISNULL(LTRIM(RTRIM(s.Summary)), '') = '' THEN 'Missing summary'
             WHEN LEN(s.Summary) > 200 THEN 'Summary too long'
           END AS Reason
    INTO #Checked
    FROM dbo.StagingIncident s
    LEFT JOIN dbo.Institution n ON n.Name = s.Institution
    LEFT JOIN dbo.Category c ON c.Name = s.Category;

    BEGIN TRANSACTION;
        INSERT dbo.ImportError (Institution, Category, OccurredOn, Status, Summary, Reason)
        SELECT Institution, Category, OccurredOn, Status, Summary, Reason
        FROM #Checked WHERE Reason IS NOT NULL;

        INSERT dbo.Incident (InstitutionId, CategoryId, OccurredOn, Status, Summary)
        SELECT DISTINCT k.InstitutionId, k.CategoryId, k.ParsedDate, k.Status, k.Summary
        FROM #Checked k
        WHERE k.Reason IS NULL
          AND NOT EXISTS (SELECT 1 FROM dbo.Incident i
                          WHERE i.InstitutionId = k.InstitutionId
                            AND i.OccurredOn = k.ParsedDate AND i.Summary = k.Summary);

        DELETE dbo.StagingIncident;
    COMMIT;
END
GO
