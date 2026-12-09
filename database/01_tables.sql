-- Creates the database and tables. Run this first.
IF DB_ID('IncidentLogbook') IS NULL CREATE DATABASE IncidentLogbook;
GO
USE IncidentLogbook;
GO
CREATE TABLE dbo.Institution (
    InstitutionId int IDENTITY PRIMARY KEY,
    Name nvarchar(100) NOT NULL UNIQUE
);
CREATE TABLE dbo.Category (
    CategoryId int IDENTITY PRIMARY KEY,
    Name nvarchar(50) NOT NULL UNIQUE
);
CREATE TABLE dbo.Incident (
    IncidentId int IDENTITY PRIMARY KEY,
    InstitutionId int NOT NULL REFERENCES dbo.Institution,
    CategoryId int NOT NULL REFERENCES dbo.Category,
    OccurredOn datetime2(0) NOT NULL,
    Status varchar(10) NOT NULL CHECK (Status IN ('Open','Closed')),
    Summary nvarchar(200) NOT NULL
);
CREATE TABLE dbo.AuditLog (
    AuditId int IDENTITY PRIMARY KEY,
    IncidentId int NOT NULL,
    Action varchar(10) NOT NULL,
    ChangedBy nvarchar(100) NOT NULL,
    ChangedAt datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME()
);
-- Used by the SSIS import
CREATE TABLE dbo.StagingIncident (
    Institution nvarchar(100), Category nvarchar(50), OccurredOn nvarchar(30),
    Status nvarchar(20), Summary nvarchar(400)
);
CREATE TABLE dbo.ImportError (
    Institution nvarchar(100), Category nvarchar(50), OccurredOn nvarchar(30),
    Status nvarchar(20), Summary nvarchar(400), Reason varchar(50),
    LoggedAt datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME()
);
GO
