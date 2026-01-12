SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

-- ADD NEW USER
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = '_temp_CreateUserAndGrantToRole')
	DROP PROCEDURE [dbo].[_temp_CreateUserAndGrantToRole]
GO

CREATE PROCEDURE [dbo].[_temp_CreateUserAndGrantToRole]
	@UserName NVARCHAR(50),
	@RoleName VARCHAR(64) = NULL
AS
BEGIN
	DECLARE @CompanyId INT = 1
	DECLARE @SubjectId INT = 1
	DECLARE @CreatedBy VARCHAR(64) = 'system'

	DECLARE @UserId INT = (SELECT [UserId] FROM [Users] WHERE Username = @UserName AND CompanyId = @CompanyId)

	IF @UserId IS NULL
	BEGIN
		INSERT INTO Users (Username, SubjectId, StatusId, CompanyId, CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy)
		VALUES (@UserName, @SubjectId, 1, @CompanyId, GETDATE(), @CreatedBy, GETDATE(), @CreatedBy)  

		SELECT @UserId = SCOPE_IDENTITY()

		INSERT INTO ArubaCommSys.dbo.Users (UserId, Username, SubjectId, StatusId, CompanyId, CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy)
		VALUES (@UserId, @UserName, @SubjectId, 1, @CompanyId, GETDATE(), @CreatedBy, GETDATE(), @CreatedBy)  
	END

	IF(@RoleName IS NOT NULL AND @UserId IS NOT NULL)
	BEGIN
		DECLARE @RoleToAdd INT = (SELECT [RoleID] FROM [Roles] WHERE [Description] = @RoleName)

		/* *** ADD ROLE TO USER *************************************************** */
		IF @RoleToAdd IS NOT NULL AND NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleID = @RoleToAdd AND UserId = @UserId)
		BEGIN
			INSERT INTO UserRoles(Username, RoleID, UserId) VALUES (@UserName, @RoleToAdd, @UserId)
		END
	END
END
GO

EXEC [_temp_CreateUserAndGrantToRole] 'onearchitecture-ntfuser@aruba.it', 'NotificationsUser';

DROP PROCEDURE [dbo].[_temp_CreateUserAndGrantToRole]
GO

COMMIT
GO
