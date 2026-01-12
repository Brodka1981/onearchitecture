SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaRegistry]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_GetUserRoles')
	DROP PROCEDURE dbo.[Infrastructure_GetUserRoles]
GO

CREATE PROCEDURE [dbo].[Infrastructure_GetUserRoles] (
	@UserIds VARCHAR(MAX)
)
AS
BEGIN
	DECLARE @ids TABLE(ID varchar(max))
	INSERT @ids SELECT * FROM fnSplitter(@UserIds, '|')

	IF EXISTS(SELECT 1 FROM @ids WHERE ISNUMERIC(ID) != 1)
	BEGIN
		RAISERROR('VLD_OPERATOR_INVALID_USERIDS|UserIDs parameter contains one or more non numeric IDs.', 16, 1);
		RETURN;
	END

	SELECT userroles.[UserId], roles.[RoleID], roles.[Description], roles.[UserDefined]
	FROM [ArubaRegistry].[dbo].[UserRoles] userroles
	JOIN [ArubaRegistry].[dbo].[Roles] roles ON userroles.RoleID = roles.RoleID
	WHERE (@UserIds IS NULL OR userroles.UserId IN (SELECT ID FROM @ids) )
END
GO

COMMIT
GO