USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertEGONLog')
DROP PROCEDURE InsertEGONLog
GO

CREATE PROCEDURE [dbo].[InsertEGONLog]
	@ActionType varchar(50),
	@Parameters nvarchar(max)		
AS
BEGIN
	
	insert into EGONLogs (ActionType,Parameters,InsertDate)
	values(@ActionType,@Parameters,GETDATE())	

END
GO


