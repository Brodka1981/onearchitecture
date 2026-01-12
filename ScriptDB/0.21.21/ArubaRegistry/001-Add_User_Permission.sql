SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO


/* *** ADD PERMISSIONS *************************************************** */
DECLARE @PermissionAdminName VARCHAR(64) = 'InfrastructureAdminPermission'
IF NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [Description] = @PermissionAdminName)
BEGIN
	INSERT INTO [Permissions] ([Description]) VALUES (@PermissionAdminName)
END
DECLARE @PermissionAdminID INT = (SELECT PermissionID FROM [Permissions] WHERE [Description] = @PermissionAdminName)


/* *** ADD ROLES *************************************************** */
DECLARE @RoleAdminName VARCHAR(64) = 'InfrastructureAdmin'
IF NOT EXISTS (SELECT 1 FROM [Roles] WHERE [Description] = @RoleAdminName)
BEGIN
	INSERT INTO [Roles] ([Description]) VALUES (@RoleAdminName)
END
DECLARE @RoleAdminToAdd INT = (SELECT [RoleID] FROM [Roles] WHERE [Description] = @RoleAdminName)


/* *** ADD PERMISSION TO ROLE *************************************************** */
IF NOT EXISTS (SELECT 1 FROM [RolePermissions] WHERE [RoleID] = @RoleAdminToAdd AND [PermissionID] = @PermissionAdminID)
BEGIN
	INSERT INTO [RolePermissions] ([RoleID], [PermissionID]) VALUES (@RoleAdminToAdd, @PermissionAdminID)
END


/* *** ADD NEW USER *************************************************** */
DECLARE @UserName VARCHAR(64) = 'admin-infrastructure@aruba.it'
DECLARE @CompanyId INT = 1
DECLARE @SubjectId INT = 1
DECLARE @CreatedBy VARCHAR(64) = 'system'


DECLARE @UserId INT = (SELECT [UserId] FROM [Users] WHERE Username = @UserName AND CompanyId = @CompanyId)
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



/* *** ADD ROLE TO USER *************************************************** */
IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleID = @RoleAdminToAdd AND UserId = @UserId)
BEGIN
	INSERT INTO UserRoles(Username, RoleID, UserId) VALUES (@UserName, @RoleAdminToAdd, @UserId)
END



/* *** ADD NEW USER *************************************************** */
SET @UserName = 'dario.solera@aruba.it'
SET @UserId = (SELECT [UserId] FROM [Users] WHERE Username = @UserName AND CompanyId = @CompanyId)

IF @UserId IS NULL
BEGIN
	INSERT INTO Users (Username, SubjectId, StatusId, CompanyId, CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy)
	VALUES (@UserName, @SubjectId, @UserStatusId, @CompanyId, GETDATE(), @CreatedBy, GETDATE(), @CreatedBy)  

	SELECT @UserId = SCOPE_IDENTITY()

	INSERT INTO ArubaCommSys.dbo.Users (UserId, Username, SubjectId, StatusId, CompanyId, CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy)
	VALUES (@UserId, @UserName, @SubjectId, @UserStatusId, @CompanyId, GETDATE(), @CreatedBy, GETDATE(), @CreatedBy)  
END
/* *** ADD NEW USER *************************************************** */


/* *** ADD ROLE TO USER *************************************************** */
IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleID = @RoleAdminToAdd AND UserId = @UserId)
BEGIN
	INSERT INTO UserRoles(Username, RoleID, UserId) VALUES (@UserName, @RoleAdminToAdd, @UserId)
END

GO

COMMIT
