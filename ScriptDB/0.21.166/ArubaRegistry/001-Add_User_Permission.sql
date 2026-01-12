SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO


/* *** ADD PERMISSIONS *************************************************** */
DECLARE @PermissionAdminName VARCHAR(64) = 'Payment'
IF NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [Description] = @PermissionAdminName)
BEGIN
	INSERT INTO [Permissions] ([Description]) VALUES (@PermissionAdminName)
END
DECLARE @PermissionAdminID INT = (SELECT PermissionID FROM [Permissions] WHERE [Description] = @PermissionAdminName)


/* *** ADD ROLES *************************************************** */
DECLARE @RoleAdminName VARCHAR(64) = 'PaymentRole'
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


/* *** ADD ROLE TO USER *************************************************** */
DECLARE @UserName VARCHAR(64) = 'admin-cart@aruba.it'
DECLARE @CompanyId INT = 1
DECLARE @UserId INT = (SELECT UserId FROM Users WHERE Username = @UserName AND CompanyId = @CompanyId)
IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleID = @RoleAdminToAdd AND UserId = @UserId)
BEGIN
	INSERT INTO UserRoles(Username, RoleID, UserId) VALUES (@UserName, @RoleAdminToAdd, @UserId)
END

GO

COMMIT
