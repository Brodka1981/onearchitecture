USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

DECLARE @Id INT = 69;

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'MigrationKitNotStarted')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (@Id, 'MigrationKitNotStarted')
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'MigrationKitVlanReserved')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (@Id, 'MigrationKitVlanReserved')
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'MigrationKitModificationStarted')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (@Id, 'MigrationKitModificationStarted')
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'MigrationKitModificationCompleted')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (@Id, 'MigrationKitModificationCompleted')
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'MigrationKitModificationFailed')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (@Id, 'MigrationKitModificationFailed')
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'MigrationKitLineInformationUpdated')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (@Id, 'MigrationKitLineInformationUpdated')
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'MigrationKitAcsUpdated')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (@Id, 'MigrationKitAcsUpdated')
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'MigrationKitCancelled')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (@Id, 'MigrationKitCancelled')
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'MigrationKitFailed')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (@Id, 'MigrationKitFailed')
SELECT @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'MigrationKitCompleted')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (@Id, 'MigrationKitCompleted')
SELECT @Id = @Id + 1
