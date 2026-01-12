USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetLastImportedFiles')
    DROP PROCEDURE [dbo].[GetLastImportedFiles]
GO

CREATE PROCEDURE [dbo].[GetLastImportedFiles]
(
    @ActionType VARCHAR(50),
    @LastImportDate DATETIME
)
AS
BEGIN

    SELECT ILFD.[FileName]
    FROM ImportLogFileDetails ILFD
    JOIN ImportLogs IL ON IL.ImportLogId = ILFD.ImportLogId
    WHERE IL.InsertDate >= @LastImportDate AND IL.ActionType = @ActionType

END