-- The before-and-after demo. In SSMS turn on "Include Actual Execution Plan" (Ctrl+M).
USE IncidentLogbook;
GO
DROP INDEX IF EXISTS IX_Incident_Institution_Date ON dbo.Incident;
GO
SET STATISTICS IO, TIME ON;
GO
-- BEFORE: functions on the column stop SQL Server from seeking, and there is no index.
SELECT TOP (100) IncidentId, OccurredOn, CategoryId, Status, Summary
FROM dbo.Incident
WHERE InstitutionId = 2
  AND CONVERT(char(7), OccurredOn, 126) = CONVERT(char(7), SYSDATETIME(), 126)
ORDER BY OccurredOn DESC;
GO
CREATE INDEX IX_Incident_Institution_Date
ON dbo.Incident (InstitutionId, OccurredOn DESC)
INCLUDE (CategoryId, Status, Summary);
GO
-- AFTER: compare the column directly with a date range.
DECLARE @Start date = DATEFROMPARTS(YEAR(SYSDATETIME()), MONTH(SYSDATETIME()), 1);
SELECT TOP (100) IncidentId, OccurredOn, CategoryId, Status, Summary
FROM dbo.Incident
WHERE InstitutionId = 2
  AND OccurredOn >= @Start AND OccurredOn < DATEADD(MONTH, 1, @Start)
ORDER BY OccurredOn DESC;
GO
SET STATISTICS IO, TIME OFF;
GO
