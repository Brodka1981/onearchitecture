USE [ArubaCommSys]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_EnableUser')
	DROP PROCEDURE [dbo].[Infrastructure_EnableUser]
GO

CREATE PROCEDURE [dbo].[Infrastructure_EnableUser]
	@UserId INT,
	@UserName VARCHAR(50),
	@Enable BIT,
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
	SET [StatusID] = CASE @Enable WHEN 1 THEN 1 /* Active */ ELSE 2 /* Inactive */ END,
		[ModifyOnUtc] = @ModifyOnUtc,
		[ModifiedBy] = @ModifiedBy
	WHERE [UserId] = @UserId
END
GO

COMMIT TRAN
