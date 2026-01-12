USE [ArubaRegistry]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DeleteUserRole')
    DROP PROCEDURE [dbo].[DeleteUserRole]
GO

CREATE PROCEDURE [dbo].[DeleteUserRole]
	@UserName VARCHAR(64),
	@RoleName VARCHAR(64)
AS
BEGIN
	DECLARE @RoleId INT = (SELECT RoleId FROM Roles WHERE Description = @RoleName)
	DECLARE @UserId INT = (SELECT UserId FROM Users WHERE Username = @UserName)

	DELETE FROM UserRoles 
	WHERE UserId = @UserId AND RoleID = @RoleId
END