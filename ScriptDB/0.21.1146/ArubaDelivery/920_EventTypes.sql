USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

DECLARE @Id INT = 94;

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'MigrationKitVlanReserved')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (@Id, 'MigrationKitVlanReserved', 'ARU', 'Migration Kit', 0)
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'MigrationKitLineValidationFailed')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (@Id, 'MigrationKitLineValidationFailed', 'ARU', 'Migration Kit', 0)
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'MigrationKitVlanReservationFailed')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (@Id, 'MigrationKitVlanReservationFailed', 'ARU', 'Migration Kit', 0)
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'MigrationKitOpenFiberChangeRequested')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (@Id, 'MigrationKitOpenFiberChangeRequested', 'ARU', 'Migration Kit', 0)
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'MigrationKitOpenFiberChangeTransientError')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (@Id, 'MigrationKitOpenFiberChangeTransientError', 'ARU', 'Migration Kit', 0)
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'MigrationKitOpenFiberChangeFailed')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (@Id, 'MigrationKitOpenFiberChangeFailed', 'ARU', 'Migration Kit', 0)
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'MigrationKitOpenFiberChangeCompleted')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (@Id, 'MigrationKitOpenFiberChangeCompleted', 'ARU', 'Migration Kit', 0)
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'MigrationKitLineUpdated')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (@Id, 'MigrationKitLineUpdated', 'ARU', 'Migration Kit', 0)
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'MigrationKitLineUpdateFailed')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (@Id, 'MigrationKitLineUpdateFailed', 'ARU', 'Migration Kit', 0)
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'MigrationKitAcsUpdated')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (@Id, 'MigrationKitAcsUpdated', 'ARU', 'Migration Kit', 0)
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'MigrationKitAcsUpdateFailed')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (@Id, 'MigrationKitAcsUpdateFailed', 'ARU', 'Migration Kit', 0)
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'MigrationKitVlanReleased')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (@Id, 'MigrationKitVlanReleased', 'ARU', 'Migration Kit', 0)
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'MigrationKitVlanReleaseFailed')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (@Id, 'MigrationKitVlanReleaseFailed', 'ARU', 'Migration Kit', 0)
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'MigrationKitStartRequested ')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (@Id, 'MigrationKitStartRequested ', 'ARU', 'Migration Kit', 0)
SELECT @Id = @Id + 1
