SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAuthUserRoles')
    DROP PROCEDURE dbo.[GetAuthUserRoles]
GO

CREATE PROCEDURE [dbo].[GetAuthUserRoles]
	@UserId INT
AS
BEGIN
	SELECT	UserRoles.UserRoleID,
		UserRoles.Username,
		UserRoles.RoleID,
		Roles.Description,
		UserRoles.UserId
	FROM	UserRoles
		inner join Roles
			on Roles.RoleID = UserRoles.RoleID
	WHERE	UserId = @UserId
END

GO
COMMIT
GO
