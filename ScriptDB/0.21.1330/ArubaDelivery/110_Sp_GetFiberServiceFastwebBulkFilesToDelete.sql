USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceFastwebBulkFilesToDelete')
    DROP PROCEDURE [dbo].GetFiberServiceFastwebBulkFilesToDelete
GO

CREATE PROCEDURE [dbo].[GetFiberServiceFastwebBulkFilesToDelete](
    @ArchivationDaysLifetime INT
)
AS
BEGIN
    DECLARE @Request INT = 1;   
	DECLARE @Response INT = 2;

    SELECT tmp.Id, tmp.Tipo, tmp.FileName
    FROM (
        SELECT FSFBRQF.FiberServiceFastwebBulkRequestFileId AS Id, @Request AS Tipo, FSFBRQF.FileName 
        FROM FiberServiceFastwebBulkRequestFiles FSFBRQF
        WHERE FSFBRQF.ArchivedAtUtc IS NOT NULL
            AND DATEDIFF(DAY, FSFBRQF.ArchivedAtUtc, GETUTCDATE()) >= @ArchivationDaysLifetime
            AND FSFBRQF.DeletedAtUtc IS NULL

        UNION

        SELECT FSFBRSF.FiberServiceFastwebBulkResponseFileId AS Id, @Response AS Tipo, FSFBRSF.FileName 
        FROM FiberServiceFastwebBulkResponseFiles FSFBRSF
        WHERE FSFBRSF.ArchivedAtUtc IS NOT NULL
            AND DATEDIFF(DAY, FSFBRSF.ArchivedAtUtc, GETUTCDATE()) >= @ArchivationDaysLifetime
            AND FSFBRSF.DeletedAtUtc IS NULL
    ) AS tmp
    ORDER BY tmp.Id
    
END
GO
