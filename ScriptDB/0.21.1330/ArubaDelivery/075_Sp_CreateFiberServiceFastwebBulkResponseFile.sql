USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberServiceFastwebBulkResponseFile')
    DROP PROCEDURE [dbo].[CreateFiberServiceFastwebBulkResponseFile]
GO

CREATE PROCEDURE [dbo].[CreateFiberServiceFastwebBulkResponseFile]
(
	@FiberServiceFastwebBulkFileTypeId INT,
	@FileName VARCHAR(100),
	@FileNamePrefix VARCHAR(100)
)
AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO FiberServiceFastwebBulkResponseFiles (FiberServiceFastwebBulkFileTypeId, FileName, FileNamePrefix)
		VALUES (@FiberServiceFastwebBulkFileTypeId, @FileName, @FileNamePrefix)

	DECLARE @FiberServiceFastwebBulkResponseFileId INT;
	SET @FiberServiceFastwebBulkResponseFileId = SCOPE_IDENTITY();
	SELECT @FiberServiceFastwebBulkResponseFileId AS FiberServiceFastwebBulkResponseFileId
END
GO
