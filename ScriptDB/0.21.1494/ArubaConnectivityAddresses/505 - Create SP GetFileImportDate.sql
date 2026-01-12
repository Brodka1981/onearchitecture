USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFileImportDate')
    DROP PROCEDURE [dbo].[GetFileImportDate]
GO

CREATE PROCEDURE [dbo].[GetFileImportDate]
(
    @ActionType VARCHAR(50),
    @FileName NVARCHAR(255)
)
AS
BEGIN

    SELECT TOP 1 IL.InsertDate
    FROM ImportLogFileDetails ILFD
    JOIN ImportLogs IL ON IL.ImportLogId = ILFD.ImportLogId
    WHERE IL.ActionType = @ActionType AND ILFD.[FileName] = @FileName
    ORDER BY IL.InsertDate DESC 

END