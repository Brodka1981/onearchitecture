SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaRegistry]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_GetUserById')
	DROP PROCEDURE dbo.[Infrastructure_GetUserById]
GO

CREATE PROCEDURE [dbo].[Infrastructure_GetUserById]
	@UserId INT
AS
BEGIN
	
    IF @UserId IS NOT NULL 
    BEGIN
		SELECT UserId, Username, CompanyId, StatusId, SubjectId, UserDefined
		FROM Users	   
		WHERE UserId = @UserId
     END
END
GO

COMMIT
GO