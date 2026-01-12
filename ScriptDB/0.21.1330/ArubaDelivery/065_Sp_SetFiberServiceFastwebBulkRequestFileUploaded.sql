USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceFastwebBulkRequestFileUploaded')
    DROP PROCEDURE [dbo].[SetFiberServiceFastwebBulkRequestFileUploaded]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceFastwebBulkRequestFileUploaded]
(
	@FiberServiceFastwebBulkRequestFileId INT
)
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE FiberServiceFastwebBulkRequestFiles
		SET UploadedAtUtc = GETUTCDATE()
		WHERE FiberServiceFastwebBulkRequestFileId = @FiberServiceFastwebBulkRequestFileId;
END
GO
