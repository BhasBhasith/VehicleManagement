-- 02_UpdateVehicleTable.sql
-- Update script for Vehicles table (add new columns if needed in future)

-- Example: Add column if it doesn't exist
-- IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Vehicles]') AND name = 'NewColumn')
-- BEGIN
--     ALTER TABLE [dbo].[Vehicles] ADD [NewColumn] NVARCHAR(100) NULL;
-- END
-- GO

-- Placeholder for future schema updates
-- Run this script when you need to add new columns or modify the Vehicles table structure
SELECT 1 AS SchemaVersion;
GO
