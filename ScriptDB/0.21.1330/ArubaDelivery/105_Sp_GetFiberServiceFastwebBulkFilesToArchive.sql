USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceFastwebBulkFilesToArchive')
    DROP PROCEDURE [dbo].GetFiberServiceFastwebBulkFilesToArchive
GO

CREATE PROCEDURE [dbo].[GetFiberServiceFastwebBulkFilesToArchive]
AS
BEGIN
    DECLARE @Request INT = 1;   
	DECLARE @Response INT = 2;

    SELECT tmp.Id, tmp.Tipo, tmp.FileName
    FROM (
        SELECT FSFBRQF.FiberServiceFastwebBulkRequestFileId AS Id, @Request AS Tipo, FSFBRQF.FileName
        FROM FiberServiceFastwebBulkProvisionings FSFBP
        JOIN FiberServiceFastwebBulkRequestFiles FSFBRQF ON FSFBRQF.FiberServiceFastwebBulkRequestFileId = FSFBP.FiberServiceFastwebBulkRequestFileId
        JOIN FiberServiceFastwebBulkResponseFiles FSFBRSF ON FSFBRSF.FiberServiceFastwebBulkResponseFileId = FSFBP.FiberServiceFastwebBulkResponseFileId
        WHERE 1=1
            AND FSFBRQF.UploadedAtUtc IS NOT NULL AND FSFBRSF.ProcessedAtUtc IS NOT NULL
            AND FSFBRQF.ArchivedAtUtc IS NULL

        UNION

        SELECT FSFBRSF.FiberServiceFastwebBulkResponseFileId AS Id, @Response AS Tipo, FSFBRSF.FileName
        FROM FiberServiceFastwebBulkProvisionings FSFBP
        JOIN FiberServiceFastwebBulkRequestFiles FSFBRQF ON FSFBRQF.FiberServiceFastwebBulkRequestFileId = FSFBP.FiberServiceFastwebBulkRequestFileId
        JOIN FiberServiceFastwebBulkResponseFiles FSFBRSF ON FSFBRSF.FiberServiceFastwebBulkResponseFileId = FSFBP.FiberServiceFastwebBulkResponseFileId
        WHERE 1=1
            AND FSFBRQF.UploadedAtUtc IS NOT NULL AND FSFBRSF.ProcessedAtUtc IS NOT NULL
            AND FSFBRSF.ArchivedAtUtc IS NULL
    ) AS tmp
    ORDER BY tmp.Id
    
END
GO
