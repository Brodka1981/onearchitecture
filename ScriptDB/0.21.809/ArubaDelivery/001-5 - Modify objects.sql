USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- FiberServices

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'MigrationCode')
BEGIN
	ALTER TABLE FiberServices ALTER COLUMN MigrationCode VARCHAR(50) NULL
END