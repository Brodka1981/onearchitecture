USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberServiceFastwebBulkProvisioning')
    DROP PROCEDURE [dbo].[CreateFiberServiceFastwebBulkProvisioning]
GO

CREATE PROCEDURE [dbo].[CreateFiberServiceFastwebBulkProvisioning]
(
	@ServiceId INT,
	@OLORequestId VARCHAR(100),
	@WorkOrderId INT
)
AS
BEGIN
	INSERT INTO FiberServiceFastwebBulkProvisionings (ServiceId, OLORequestId, WorkOrderId)
		VALUES (@ServiceId, @OLORequestId, @WorkOrderId)
END
GO
