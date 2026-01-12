USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceFastwebBulkRequestFileDeleted')
    DROP PROCEDURE [dbo].[SetFiberServiceFastwebBulkRequestFileDeleted]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceFastwebBulkRequestFileDeleted]
(
	@FiberServiceFastwebBulkRequestFileId INT
)
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE FiberServiceFastwebBulkRequestFiles
		SET DeletedAtUtc = GETUTCDATE()
		WHERE FiberServiceFastwebBulkRequestFileId = @FiberServiceFastwebBulkRequestFileId;
END
GO
