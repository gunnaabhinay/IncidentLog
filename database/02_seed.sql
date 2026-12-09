-- Adds made-up data. Never load real data into this project.
USE IncidentLogbook;
GO
INSERT dbo.Institution (Name) VALUES (N'North Facility'),(N'South Facility'),(N'East Facility'),(N'West Facility'),(N'Central Facility');
INSERT dbo.Category (Name) VALUES (N'Maintenance'),(N'Medical'),(N'Safety'),(N'Visitor');

DECLARE @Rows int = 1000000;   -- lower this if your machine is slow

;WITH n AS (
    SELECT TOP (@Rows) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS i
    FROM sys.all_objects a CROSS JOIN sys.all_objects b
)
INSERT dbo.Incident (InstitutionId, CategoryId, OccurredOn, Status, Summary)
SELECT i % 5 + 1,
       i % 4 + 1,
       DATEADD(MINUTE, -(i % 1051200), SYSDATETIME()),   -- spread over 2 years
       CASE WHEN i % 10 = 0 THEN 'Open' ELSE 'Closed' END,
       CONCAT(N'Sample incident ', i)
FROM n;
GO
