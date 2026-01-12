USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceFastwebBulkResponseFileProcessed')
    DROP PROCEDURE [dbo].[SetFiberServiceFastwebBulkResponseFileProcessed]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceFastwebBulkResponseFileProcessed]
(
	@FiberServiceFastwebBulkResponseFileId INT
)
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE FiberServiceFastwebBulkResponseFiles
		SET ProcessedAtUtc = GETUTCDATE()
		WHERE FiberServiceFastwebBulkResponseFileId = @FiberServiceFastwebBulkResponseFileId;
END
GO
