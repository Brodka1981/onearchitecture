SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaRegistry]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_GetUserByUsername')
	DROP PROCEDURE dbo.[Infrastructure_GetUserByUsername]
GO

CREATE PROCEDURE [dbo].[Infrastructure_GetUserByUsername]
	@Username VARCHAR(50)
AS
BEGIN
	
    IF @Username IS NOT NULL 
    BEGIN
		SELECT UserId, Username, CompanyId, StatusId, SubjectId, UserDefined
		FROM Users	   
		WHERE Username = @Username
     END
END
GO

COMMIT
GO