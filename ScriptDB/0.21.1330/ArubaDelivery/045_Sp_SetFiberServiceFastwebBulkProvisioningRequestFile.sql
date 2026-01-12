use [ArubaDelivery]

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceFastwebBulkProvisioningRequestFile')
    DROP PROCEDURE [dbo].[SetFiberServiceFastwebBulkProvisioningRequestFile]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceFastwebBulkProvisioningRequestFile]
(
	@ServiceId INT,
	@OLORequestId VARCHAR(100),
	@FiberServiceFastwebBulkRequestFileId INT
)
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE FiberServiceFastwebBulkProvisionings
		SET FiberServiceFastwebBulkRequestFileId = @FiberServiceFastwebBulkRequestFileId
		WHERE ServiceId = @ServiceId
			AND OLORequestId = @OLORequestId;
END
GO
