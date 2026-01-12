USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceFastwebBulkProvisioningResponseFile')
    DROP PROCEDURE [dbo].[SetFiberServiceFastwebBulkProvisioningResponseFile]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceFastwebBulkProvisioningResponseFile]
(
	@ServiceId INT,
	@OLORequestId VARCHAR(100),
	@FiberServiceFastwebBulkResponseFileId INT
)
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE FiberServiceFastwebBulkProvisionings
		SET FiberServiceFastwebBulkResponseFileId = @FiberServiceFastwebBulkResponseFileId
		WHERE ServiceId = @ServiceId
			AND OLORequestId = @OLORequestId;
END
GO
