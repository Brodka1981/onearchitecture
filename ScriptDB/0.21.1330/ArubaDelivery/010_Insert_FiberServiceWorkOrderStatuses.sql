USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

DECLARE @Id INT = 81

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceWorkOrderStatuses WHERE [Name] = 'FastwebBulkProvisioningFiberServiceCreated')
	INSERT INTO dbo.FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name]) VALUES (@Id, 'FastwebBulkProvisioningFiberServiceCreated')
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceWorkOrderStatuses WHERE [Name] = 'FastwebBulkProvisioningOrderExported')
	INSERT INTO dbo.FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name]) VALUES (@Id, 'FastwebBulkProvisioningOrderExported')
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceWorkOrderStatuses WHERE [Name] = 'FastwebBulkProvisioningOrderUploaded')
	INSERT INTO dbo.FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name]) VALUES (@Id, 'FastwebBulkProvisioningOrderUploaded')
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceWorkOrderStatuses WHERE [Name] = 'FastwebBulkProvisioningResponseImported')
	INSERT INTO dbo.FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name]) VALUES (@Id, 'FastwebBulkProvisioningResponseImported')
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceWorkOrderStatuses WHERE [Name] = 'FastwebBulkProvisioningOrderArchived')
	INSERT INTO dbo.FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name]) VALUES (@Id, 'FastwebBulkProvisioningOrderArchived')
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceWorkOrderStatuses WHERE [Name] = 'FastwebBulkProvisioningCompleted')
	INSERT INTO dbo.FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name]) VALUES (@Id, 'FastwebBulkProvisioningCompleted')
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceWorkOrderStatuses WHERE [Name] = 'FastwebBulkProvisioningFailed')
	INSERT INTO dbo.FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name]) VALUES (@Id, 'FastwebBulkProvisioningFailed')
SET @Id = @Id + 1
