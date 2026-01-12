SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO


/* *** ADD PERMISSION *************************************************** */
DECLARE @PermissionName VARCHAR(64) = 'DnsPermission'
IF NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [Description] = @PermissionName)
BEGIN
	INSERT INTO [Permissions] ([Description]) VALUES (@PermissionName)
END
DECLARE @PermissionID INT = (SELECT PermissionID FROM [Permissions] WHERE [Description] = @PermissionName)



/* *** ADD ROLE *************************************************** */
DECLARE @RoleName VARCHAR(64) = 'DnsAdmin'
IF NOT EXISTS (SELECT 1 FROM [Roles] WHERE [Description] = @RoleName)
BEGIN
	INSERT INTO [Roles] ([Description]) VALUES (@RoleName)
END
DECLARE @RoleToAdd INT = (SELECT [RoleID] FROM [Roles] WHERE [Description] = @RoleName)



/* *** ADD PERMISSION TO ROLE *************************************************** */
IF NOT EXISTS (SELECT 1 FROM [RolePermissions] WHERE [RoleID] = @RoleToAdd AND [PermissionID] = @PermissionID)
BEGIN
	INSERT INTO [RolePermissions] ([RoleID], [PermissionID]) VALUES (@RoleToAdd, @PermissionID)
END



/* *** ADD NEW USER *************************************************** */
DECLARE @UserName VARCHAR(64) = 'admin-dns@aruba.it'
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
IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleID = @RoleToAdd AND UserId = @UserId)
BEGIN
 INSERT INTO UserRoles(Username, RoleID, UserId) VALUES (@UserName, @RoleToAdd, @UserId)
END


GO

COMMIT
