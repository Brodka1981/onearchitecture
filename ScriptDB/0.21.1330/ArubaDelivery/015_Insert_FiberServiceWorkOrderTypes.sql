USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

DECLARE @Id INT = 16

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceWorkOrderTypes WHERE [Name] = 'FastwebBulkProvisioning')
	INSERT INTO dbo.FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name]) VALUES (@Id, 'FastwebBulkProvisioning')
