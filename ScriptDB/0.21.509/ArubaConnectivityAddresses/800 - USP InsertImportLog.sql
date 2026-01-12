USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertImportLog')
DROP PROCEDURE InsertImportLog
GO

CREATE PROCEDURE [dbo].[InsertImportLog]
	@ActionType varchar(50),
	@LogText nvarchar(max) = null,
	@Error nvarchar(max) = null,
	@IsSuccess bit = null,
	@ImportLogID INT = NULL OUTPUT
AS
BEGIN
	
	insert into ImportLogs (ActionType,LogText,Error,IsSuccess,InsertDate)
	values(@ActionType,@LogText,@Error,@IsSuccess,GETDATE())

	SET @ImportLogID = SCOPE_IDENTITY()		

END
GO


