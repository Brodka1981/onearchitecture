SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE @UserName VARCHAR(64) = 'admin-intranet@aruba.it'
DECLARE @RoleId INT = (SELECT [RoleId] FROM [Roles] WHERE [Description] = 'NotificationsUser')
DECLARE @UserId INT = (SELECT [UserId] FROM [Users] WHERE Username = @UserName)


/* *** ADD ROLE TO USER *************************************************** */
IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleID = @RoleId AND UserId = @UserId)
BEGIN
	INSERT INTO UserRoles(Username, RoleID, UserId) VALUES (@UserName, @RoleId, @UserId)
END

GO

COMMIT
