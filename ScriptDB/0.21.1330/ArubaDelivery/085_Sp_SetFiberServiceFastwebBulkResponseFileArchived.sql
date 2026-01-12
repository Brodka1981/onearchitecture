USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceFastwebBulkResponseFileArchived')
    DROP PROCEDURE [dbo].[SetFiberServiceFastwebBulkResponseFileArchived]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceFastwebBulkResponseFileArchived]
(
	@FiberServiceFastwebBulkResponseFileId INT
)
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE FiberServiceFastwebBulkResponseFiles
		SET ArchivedAtUtc = GETUTCDATE()
		WHERE FiberServiceFastwebBulkResponseFileId = @FiberServiceFastwebBulkResponseFileId;
END
GO
