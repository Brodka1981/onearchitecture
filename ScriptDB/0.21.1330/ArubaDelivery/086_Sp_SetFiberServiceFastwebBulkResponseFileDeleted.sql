USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceFastwebBulkResponseFileDeleted')
    DROP PROCEDURE [dbo].[SetFiberServiceFastwebBulkResponseFileDeleted]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceFastwebBulkResponseFileDeleted]
(
	@FiberServiceFastwebBulkResponseFileId INT
)
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE FiberServiceFastwebBulkResponseFiles
		SET DeletedAtUtc = GETUTCDATE()
		WHERE FiberServiceFastwebBulkResponseFileId = @FiberServiceFastwebBulkResponseFileId;
END
GO
