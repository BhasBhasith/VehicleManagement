-- 04_CreateTripTable.sql
-- Creates the Trips table for Vehicle Operation module

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Trips')
BEGIN
    CREATE TABLE [dbo].[Trips] (
        [TripId] INT IDENTITY(1,1) NOT NULL,
        [DriverName] NVARCHAR(200) NOT NULL,
        [VehicleName] NVARCHAR(200) NOT NULL,
        [SiteLocationAddress] NVARCHAR(500) NOT NULL,
        [FromDate] DATE NULL,
        [ToDate] DATE NULL,
        [FromTime] TIME NULL,
        [ToTime] TIME NULL,
        [MaterialType] NVARCHAR(200) NULL,
        [MaterialWeight] DECIMAL(18,2) NULL,
        [KmStart] DECIMAL(18,2) NULL,
        [KmEnd] DECIMAL(18,2) NULL,
        [TotalKmTravelled] DECIMAL(18,2) NULL,
        [FuelUsed] DECIMAL(18,2) NULL,
        [FuelConsumption] DECIMAL(18,2) NULL,
        [TollCharges] DECIMAL(18,2) NULL,
        [ExtraCharges] DECIMAL(18,2) NULL,
        [Remarks] NVARCHAR(500) NULL,
        [PayRate] DECIMAL(18,2) NULL,
        [DriverAdvancePayment] DECIMAL(18,2) NULL,
        [DriverAllowance] DECIMAL(18,2) NULL,
        [TotalDriverPay] DECIMAL(18,2) NULL,
        [ClientBillAmount] DECIMAL(18,2) NULL,
        [PaymentStatus] INT NOT NULL,
        [InvoiceNumber] NVARCHAR(100) NULL,
        CONSTRAINT [PK_Trips] PRIMARY KEY CLUSTERED ([TripId] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_Trips_FromDate] ON [dbo].[Trips]([FromDate]);
    CREATE NONCLUSTERED INDEX [IX_Trips_DriverName] ON [dbo].[Trips]([DriverName]);
END
GO
