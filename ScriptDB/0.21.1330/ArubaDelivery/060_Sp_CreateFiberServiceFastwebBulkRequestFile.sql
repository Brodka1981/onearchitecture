USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberServiceFastwebBulkRequestFile')
    DROP PROCEDURE [dbo].[CreateFiberServiceFastwebBulkRequestFile]
GO

CREATE PROCEDURE [dbo].[CreateFiberServiceFastwebBulkRequestFile]
(
	@FileName VARCHAR(100),
	@FileNamePrefix VARCHAR(100)
)
AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO FiberServiceFastwebBulkRequestFiles (FileName, FileNamePrefix)
		VALUES (@FileName, @FileNamePrefix)

	DECLARE @FiberServiceFastwebBulkRequestFileId INT;
	SET @FiberServiceFastwebBulkRequestFileId = SCOPE_IDENTITY();
	SELECT @FiberServiceFastwebBulkRequestFileId AS FiberServiceFastwebBulkRequestFileId
END
GO
