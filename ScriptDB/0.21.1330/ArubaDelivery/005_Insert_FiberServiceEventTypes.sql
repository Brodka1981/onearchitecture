USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

DECLARE @Id INT = 139

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'FastwebBulkProvisioningOrderExportCompleted')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'FastwebBulkProvisioningOrderExportCompleted', 'ARU', 'Fastweb Bulk Provisioning Order Export Completed', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'FastwebBulkProvisioningOrderExportFailed')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'FastwebBulkProvisioningOrderExportFailed', 'ARU', 'Fastweb Bulk Provisioning Order Export Failed', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'FastwebBulkProvisioningOrderUploadCompleted')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'FastwebBulkProvisioningOrderUploadCompleted', 'ARU', 'Fastweb Bulk Provisioning Order Upload Completed', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'FastwebBulkProvisioningOrderUploadFailed')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'FastwebBulkProvisioningOrderUploadFailed', 'ARU', 'Fastweb Bulk Provisioning Order Upload Failed', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'FastwebBulkProvisioningResponseImportCompleted')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'FastwebBulkProvisioningResponseImportCompleted', 'ARU', 'Fastweb Bulk Provisioning Response Import Completed', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'FastwebBulkProvisioningResponseImportFailed')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'FastwebBulkProvisioningResponseImportFailed', 'ARU', 'Fastweb Bulk Provisioning Response Import Failed', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'FastwebBulkProvisioningOrderArchiveCompleted')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'FastwebBulkProvisioningOrderArchiveCompleted', 'ARU', 'Fastweb Bulk Provisioning Order Archive Completed', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'FastwebBulkProvisioningOrderArchiveFailed')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'FastwebBulkProvisioningOrderArchiveFailed', 'ARU', 'Fastweb Bulk Provisioning Order Archive Failed', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'FastwebBulkProvisioningDownloadFailed')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'FastwebBulkProvisioningDownloadFailed', 'ARU', 'Fastweb Bulk Provisioning Order Archive Failed', 0)
SET @Id = @Id + 1