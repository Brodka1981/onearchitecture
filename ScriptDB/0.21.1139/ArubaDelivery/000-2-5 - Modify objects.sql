USE [ArubaDelivery]
GO

-- FiberServiceProfiles

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'MultiCos' AND is_nullable = 1)
BEGIN
	ALTER TABLE FiberServiceProfiles ALTER COLUMN MultiCos VARCHAR(50) NOT NULL
END