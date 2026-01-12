USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceMigrationTypes')
BEGIN

	CREATE TABLE FiberServiceMigrationTypes(
		FiberServiceMigrationTypeId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL
	CONSTRAINT [PK_FiberServiceMigrationTypes] PRIMARY KEY (FiberServiceMigrationTypeId ASC))

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceMigrationTypes WHERE [Name] = 'IncomingOlo2oloPhase')
	INSERT INTO FiberServiceMigrationTypes(FiberServiceMigrationTypeId, [Name])
	VALUES (1, 'IncomingOlo2oloPhase')

IF NOT EXISTS (SELECT 1 FROM FiberServiceMigrationTypes WHERE [Name] = 'OutgoingOlo2oloPhase')
	INSERT INTO FiberServiceMigrationTypes(FiberServiceMigrationTypeId, [Name])
	VALUES (2, 'OutgoingOlo2oloPhase')

IF NOT EXISTS (SELECT 1 FROM FiberServiceMigrationTypes WHERE [Name] = 'OutgoingOpenFiberPhase')
	INSERT INTO FiberServiceMigrationTypes(FiberServiceMigrationTypeId, [Name])
	VALUES (3, 'OutgoingOpenFiberPhase')