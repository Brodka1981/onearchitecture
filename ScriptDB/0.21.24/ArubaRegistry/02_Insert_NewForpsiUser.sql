USE ArubaRegistry

BEGIN TRANSACTION


/* *** ADD NEW USER *************************************************** */
DECLARE @RoleUserName VARCHAR(64) = 'BlackListUser'
DECLARE @RoleUserToAdd INT = (SELECT [RoleID] FROM [Roles] WHERE [Description] = @RoleUserName)
DECLARE @UserName VARCHAR(64) = 'user-blacklist@forpsi.com'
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
IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleID = @RoleUserToAdd AND UserId = @UserId)
BEGIN
	INSERT INTO UserRoles(Username, RoleID, UserId) VALUES (@UserName, @RoleUserToAdd, @UserId)
END

COMMIT TRANSACTION

