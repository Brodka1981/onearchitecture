USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateImportLog')
DROP PROCEDURE UpdateImportLog
GO

CREATE PROCEDURE [dbo].[UpdateImportLog]
	@ImportLogID int,	
	@LogText nvarchar(max) = null,
	@Error nvarchar(max) = null,
	@IsSuccess bit = null	
AS
BEGIN
	
	update ImportLogs 
	   set LogText = @LogText,
		   Error = @Error,
		   IsSuccess = @IsSuccess
	 where ImportLogID = @ImportLogID

END
GO


