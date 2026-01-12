USE [ArubaCommSys]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_DeleteUser')
	DROP PROCEDURE [dbo].[Infrastructure_DeleteUser]
GO

CREATE PROCEDURE [dbo].[Infrastructure_DeleteUser]
	@UserId INT,
	@UserName VARCHAR(50),
	@ModifiedBy VARCHAR(64),
	@ModifyOnUtc DATETIME
AS
BEGIN
	DECLARE @uid INT = NULL, @user VARCHAR(50), @userDefined BIT
	SELECT @uid = [UserId], @user = [Username], @userDefined = [UserDefined]  FROM [Users] WHERE [UserId] = @UserId

	IF(@uid IS NULL OR @user != @UserName)
	BEGIN
		RAISERROR('VLD_OPERATOR_INCONSISTENT_DATA|Inconsistent data on ArubaCommSys.', 16, 1);
		RETURN;
	END

	IF(@userDefined = 0)
	BEGIN
		RAISERROR('VLD_OPERATOR_NOT_USERDEFINED_ENTITY|Cannot modify not User Defined entities.', 16, 1);
		RETURN;
	END

	UPDATE [Users]
	SET [StatusID] = 99 /* Deleted */,
		[ModifyOnUtc] = @ModifyOnUtc,
		[ModifiedBy] = @ModifiedBy
	WHERE [UserId] = @UserId
END
GO

COMMIT TRAN
