USE [ArubaRegistry]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'AddUserRole')
    DROP PROCEDURE [dbo].[AddUserRole]
GO

CREATE PROCEDURE [dbo].[AddUserRole]
	@UserName VARCHAR(64),
	@RoleName VARCHAR(64)
AS
BEGIN
	DECLARE @RoleId INT = (SELECT RoleId FROM Roles WHERE Description = @RoleName)
	DECLARE @UserId INT = (SELECT UserId FROM Users WHERE Username = @UserName)

	IF NOT EXISTS(SELECT 1 FROM UserRoles WHERE UserId = @UserId AND RoleID = @RoleId)
	BEGIN
		INSERT INTO UserRoles (Username, RoleID, UserId) 
		VALUES (@Username, @RoleId, @UserId)
	END
END