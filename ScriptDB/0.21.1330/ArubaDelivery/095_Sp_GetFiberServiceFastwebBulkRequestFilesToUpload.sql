USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceFastwebBulkRequestFilesToUpload')
    DROP PROCEDURE [dbo].GetFiberServiceFastwebBulkRequestFilesToUpload
GO

CREATE PROCEDURE [dbo].[GetFiberServiceFastwebBulkRequestFilesToUpload]
AS
BEGIN

    SELECT
		FSFBRQF.FiberServiceFastwebBulkRequestFileId,
        FSFBRQF.FileName AS RequestFileName,
        FSFBRQF.FileNamePrefix AS RequestFileNamePrefix

    FROM FiberServiceFastwebBulkRequestFiles FSFBRQF 

    WHERE FSFBRQF.UploadedAtUtc IS NULL

END
GO
