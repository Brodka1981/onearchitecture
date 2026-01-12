USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCheckIfFileImported')
DROP PROCEDURE GetCheckIfFileImported
GO

CREATE PROCEDURE [dbo].[GetCheckIfFileImported]
	@ActionType varchar(50),
	@FileName nvarchar(255),
	@FileLastWriteDate datetime
AS
BEGIN
	
	select count(*) numRec
	  from ImportLogs 
	  inner join ImportLogFileDetails on ImportLogFileDetails.ImportLogId = ImportLogs.ImportLogId
	 where ImportLogs.ActionType = @ActionType
	   and ImportLogFileDetails.FileName = @FileName
	   --and ImportLogFileDetails.FileLastWriteDate = @FileLastWriteDate
	   and ImportLogs.IsSuccess = 1

END
GO


