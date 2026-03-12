-- 03_CreateProjectTable.sql
-- Creates the Projects table for Vehicle Management System

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Projects')
BEGIN
    CREATE TABLE [dbo].[Projects] (
        [ProjectId] INT IDENTITY(1,1) NOT NULL,
        [ClientName] NVARCHAR(200) NOT NULL,
        [ClientContactPerson] NVARCHAR(200) NOT NULL,
        [ClientPhoneNumber] NVARCHAR(50) NOT NULL,
        [ClientEmail] NVARCHAR(200) NOT NULL,
        [ProjectName] NVARCHAR(200) NOT NULL,
        [SiteAddress] NVARCHAR(500) NOT NULL,
        [GpsLocation] NVARCHAR(200) NULL,
        [AgreementDate] DATETIME2 NULL,
        [ProjectEstimationFrom] DATETIME2 NULL,
        [ProjectEstimationTo] DATETIME2 NULL,
        [ProjectEstimatedBudget] DECIMAL(18,2) NULL,
        [ProjectDescription] NVARCHAR(2000) NULL,
        [ProjectManagerName] NVARCHAR(200) NOT NULL,
        [ProjectManagerContact] NVARCHAR(50) NOT NULL,
        [ProjectTeamMembers] NVARCHAR(1000) NULL,
        [BillingCycle] INT NOT NULL,
        [ProjectStatus] INT NOT NULL,
        CONSTRAINT [PK_Projects] PRIMARY KEY CLUSTERED ([ProjectId] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_Projects_ProjectName] ON [dbo].[Projects]([ProjectName]);
    CREATE NONCLUSTERED INDEX [IX_Projects_ProjectStatus] ON [dbo].[Projects]([ProjectStatus]);
END
GO
