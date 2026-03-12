-- 01_CreateVehicleTable.sql
-- Creates the Vehicles table for Vehicle Management System

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Vehicles')
BEGIN
    CREATE TABLE [dbo].[Vehicles] (
        [VehicleId] INT IDENTITY(1,1) NOT NULL,
        [VehicleName] NVARCHAR(200) NOT NULL,
        [VehicleType] INT NOT NULL,
        [LoadCapacity] DECIMAL(18,2) NOT NULL,
        [FuelType] INT NOT NULL,
        [RegistrationNumber] NVARCHAR(50) NOT NULL,
        [VehicleNumber] NVARCHAR(50) NOT NULL,
        [OwnerType] INT NOT NULL,
        [InsuranceExpiryDate] DATETIME2 NULL,
        [PollutionCertificateExpiry] DATETIME2 NULL,
        [PermitValidityDate] DATETIME2 NULL,
        [FitnessCertificateExpiry] DATETIME2 NULL,
        [RoadTaxValidity] DATETIME2 NULL,
        [OdometerReadingInitial] DECIMAL(18,2) NULL,
        [VehicleModelYear] INT NULL,
        [AssignedDriver] NVARCHAR(200) NULL,
        CONSTRAINT [PK_Vehicles] PRIMARY KEY CLUSTERED ([VehicleId] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_Vehicles_RegistrationNumber] ON [dbo].[Vehicles]([RegistrationNumber]);
    CREATE NONCLUSTERED INDEX [IX_Vehicles_VehicleNumber] ON [dbo].[Vehicles]([VehicleNumber]);
END
GO
