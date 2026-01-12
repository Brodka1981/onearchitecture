USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceFastwebBulkRequestFileArchived')
    DROP PROCEDURE [dbo].[SetFiberServiceFastwebBulkRequestFileArchived]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceFastwebBulkRequestFileArchived]
(
	@FiberServiceFastwebBulkRequestFileId INT
)
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE FiberServiceFastwebBulkRequestFiles
		SET ArchivedAtUtc = GETUTCDATE()
		WHERE FiberServiceFastwebBulkRequestFileId = @FiberServiceFastwebBulkRequestFileId;
END
GO
