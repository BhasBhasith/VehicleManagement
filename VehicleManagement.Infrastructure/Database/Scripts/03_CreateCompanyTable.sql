-- 03_CreateCompanyTable.sql
-- Creates the Companies table for Vehicle Management System

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Companies')
BEGIN
    CREATE TABLE [dbo].[Companies] (
        [CompanyId] INT IDENTITY(1,1) NOT NULL,
        [CompanyName] NVARCHAR(200) NOT NULL,
        [CompanyLogo] NVARCHAR(500) NULL,
        [CompanySeal] NVARCHAR(500) NULL,
        [CompanyPhoneNumber] NVARCHAR(20) NULL,
        [CompanyEmailId] NVARCHAR(200) NULL,
        [SupportEmail] NVARCHAR(200) NULL,
        [CompanyAddress] NVARCHAR(500) NULL,
        [Pincode] NVARCHAR(20) NULL,
        [Website] NVARCHAR(200) NULL,
        [GstNumber] NVARCHAR(50) NULL,
        [PanNumber] NVARCHAR(20) NULL,
        [BankName] NVARCHAR(200) NULL,
        [BankAccountNumber] NVARCHAR(50) NULL,
        [IfscCode] NVARCHAR(20) NULL,
        [BranchName] NVARCHAR(200) NULL,
        [AuthorizedSignatoryName] NVARCHAR(200) NULL,
        [AuthorizedSignatureImage] NVARCHAR(500) NULL,
        CONSTRAINT [PK_Companies] PRIMARY KEY CLUSTERED ([CompanyId] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_Companies_CompanyName] ON [dbo].[Companies]([CompanyName]);
END
GO
