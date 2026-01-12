SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO



IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = '_temp_CreateRolePermission')
	DROP PROCEDURE [dbo].[_temp_CreateRolePermission]
GO

CREATE PROCEDURE [dbo].[_temp_CreateRolePermission]
	@PermissionName VARCHAR(64) = NULL,
	@RoleName VARCHAR(64) = NULL,
	@UserName NVARCHAR(50) = NULL
AS
BEGIN

	DECLARE @PermissionID INT
	DECLARE @RoleToAdd INT
	DECLARE @UserId INT
	DECLARE @CompanyId INT = 1
	DECLARE @SubjectId INT = 1
	DECLARE @CreatedBy VARCHAR(64) = 'system'


	IF(@PermissionName IS NOT NULL)
	BEGIN
		/* *** ADD PERMISSIONS *************************************************** */
		IF NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [Description] = @PermissionName)
		BEGIN
			INSERT INTO [Permissions] ([Description], [UserDefined]) VALUES (@PermissionName, 0)
		END
		SELECT @PermissionID = PermissionID FROM [Permissions] WHERE [Description] = @PermissionName
	END

	IF(@RoleName IS NOT NULL)
	BEGIN
		/* *** ADD ROLES *************************************************** */
		IF NOT EXISTS (SELECT 1 FROM [Roles] WHERE [Description] = @RoleName)
		BEGIN
			INSERT INTO [Roles] ([Description], [UserDefined]) VALUES (@RoleName, 0)
		END
		SELECT @RoleToAdd = [RoleID] FROM [Roles] WHERE [Description] = @RoleName
	
		
		IF(@PermissionName IS NOT NULL)
		BEGIN
			/* *** ADD PERMISSION TO ROLE *************************************************** */
			IF NOT EXISTS (SELECT 1 FROM [RolePermissions] WHERE [RoleID] = @RoleToAdd AND [PermissionID] = @PermissionID)
			BEGIN
				INSERT INTO [RolePermissions] ([RoleID], [PermissionID]) VALUES (@RoleToAdd, @PermissionID)
			END
		END
	END

	IF(@UserName IS NOT NULL)
	BEGIN

		/* *** ADD NEW USER *************************************************** */
		SELECT @UserId = [UserId] FROM [Users] WHERE Username = @UserName AND CompanyId = @CompanyId
		DECLARE @UserStatusId INT = 1
		IF @UserId IS NULL
		BEGIN
			INSERT INTO Users (Username, SubjectId, StatusId, CompanyId, CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy)
			VALUES (@UserName, @SubjectId, @UserStatusId, @CompanyId, GETDATE(), @CreatedBy, GETDATE(), @CreatedBy)  

			SELECT @UserId = SCOPE_IDENTITY()

			INSERT INTO ArubaCommSys.dbo.Users (UserId, Username, SubjectId, StatusId, CompanyId, CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy)
			VALUES (@UserId, @UserName, @SubjectId, @UserStatusId, @CompanyId, GETDATE(), @CreatedBy, GETDATE(), @CreatedBy)  
		END
		/* *** ADD NEW USER *************************************************** */


		IF(@RoleName IS NOT NULL)
		BEGIN
			/* *** ADD ROLE TO USER *************************************************** */
			IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleID = @RoleToAdd AND UserId = @UserId)
			BEGIN
				INSERT INTO UserRoles(Username, RoleID, UserId) VALUES (@UserName, @RoleToAdd, @UserId)
			END
		END
	END
END
GO

/* Richiamo la SP per creare Permissions, Roles e User */
--EXEC [_temp_CreateRolePermission] 'NotificationsUserPermission', 'NotificationsUser';
--EXEC [_temp_CreateRolePermission] 'NotificationsAdminPermission', 'NotificationsAdmin';
--EXEC [_temp_CreateRolePermission] 'NotificationsRootPermission', 'NotificationsRoot', 'admin-infrastructure@aruba.it';
--EXEC [_temp_CreateRolePermission] 'NotificationsReadOnlyPermission', 'NotificationsReadOnly';
--EXEC [_temp_CreateRolePermission] NULL, 'NotificationsRoot', 'admin-infrastructure@aruba.it';
EXEC [_temp_CreateRolePermission] NULL, 'CompanyAdmin', 'admin-cloud@aruba.it';


DROP PROCEDURE [dbo].[_temp_CreateRolePermission]
GO

COMMIT
GO
