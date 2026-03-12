-- 03_CreateMaterialTable.sql
-- Creates the Material table for Vehicle Management System

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Material')
BEGIN
    CREATE TABLE [dbo].[Material] (
        [MaterialId] INT IDENTITY(1,1) NOT NULL,
        [MaterialName] NVARCHAR(200) NOT NULL,
        [Unit] INT NOT NULL,
        [StandardRatePerUnit] DECIMAL(18,2) NULL,
        [Description] NVARCHAR(500) NULL,
        CONSTRAINT [PK_Material] PRIMARY KEY CLUSTERED ([MaterialId] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_Material_MaterialName] ON [dbo].[Material]([MaterialName]);
END
GO
