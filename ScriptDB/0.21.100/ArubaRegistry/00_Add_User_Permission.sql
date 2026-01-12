SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO



IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = '_temp_CreateRolePermission')
	DROP PROCEDURE [dbo].[_temp_CreateRolePermission]
GO

CREATE PROCEDURE [dbo].[_temp_CreateRolePermission]
	@PermissionName VARCHAR(64),
	@RoleName VARCHAR(64),
	@UserName NVARCHAR(50) = NULL
AS
BEGIN

	/* *** ADD PERMISSIONS *************************************************** */
	IF NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [Description] = @PermissionName)
	BEGIN
		INSERT INTO [Permissions] ([Description], [UserDefined]) VALUES (@PermissionName, 0)
	END
	DECLARE @PermissionID INT = (SELECT PermissionID FROM [Permissions] WHERE [Description] = @PermissionName)


	/* *** ADD ROLES *************************************************** */
	IF NOT EXISTS (SELECT 1 FROM [Roles] WHERE [Description] = @RoleName)
	BEGIN
		INSERT INTO [Roles] ([Description], [UserDefined]) VALUES (@RoleName, 0)
	END
	DECLARE @RoleToAdd INT = (SELECT [RoleID] FROM [Roles] WHERE [Description] = @RoleName)


	/* *** ADD PERMISSION TO ROLE *************************************************** */
	IF NOT EXISTS (SELECT 1 FROM [RolePermissions] WHERE [RoleID] = @RoleToAdd AND [PermissionID] = @PermissionID)
	BEGIN
		INSERT INTO [RolePermissions] ([RoleID], [PermissionID]) VALUES (@RoleToAdd, @PermissionID)
	END


	IF(@UserName IS NOT NULL)
	BEGIN
		DECLARE @UserId INT = (SELECT [UserId] FROM [Users] WHERE Username = @UserName AND CompanyId = 1)

		/* *** ADD ROLE TO USER *************************************************** */
		IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleID = @RoleToAdd AND UserId = @UserId)
		BEGIN
			INSERT INTO UserRoles(Username, RoleID, UserId) VALUES (@UserName, @RoleToAdd, @UserId)
		END
	END
END
GO

/* Richiamo la SP per creare le 3 nuove Permissions e Roles e associo la Root ad admin-infrastructure */
--EXEC [_temp_CreateRolePermission] 'NotificationsUserPermission', 'NotificationsUser';
--EXEC [_temp_CreateRolePermission] 'NotificationsAdminPermission', 'NotificationsAdmin';
--EXEC [_temp_CreateRolePermission] 'NotificationsRootPermission', 'NotificationsRoot', 'admin-infrastructure@aruba.it';
--EXEC [_temp_CreateRolePermission] 'NotificationsReadOnlyPermission', 'NotificationsReadOnly';
EXEC [_temp_CreateRolePermission] 'NotificationsDrafterPermission', 'NotificationsDrafter';


DROP PROCEDURE [dbo].[_temp_CreateRolePermission]
GO

COMMIT
GO
