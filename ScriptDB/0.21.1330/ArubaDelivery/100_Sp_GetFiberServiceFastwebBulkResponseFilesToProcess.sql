USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceFastwebBulkResponseFilesToProcess')
    DROP PROCEDURE [dbo].GetFiberServiceFastwebBulkResponseFilesToProcess
GO

CREATE PROCEDURE [dbo].[GetFiberServiceFastwebBulkResponseFilesToProcess]
AS
BEGIN

    SELECT
		FSFBRSF.FiberServiceFastwebBulkResponseFileId,
        FSFBRSF.FileName AS ResponseFileName,
        FSFBRSF.FileNamePrefix AS ResponseFileNamePrefix,
        FSFBRSF.FiberServiceFastwebBulkFileTypeId

    FROM FiberServiceFastwebBulkResponseFiles FSFBRSF 

    WHERE FSFBRSF.ProcessedAtUtc IS NULL
    
END
GO
