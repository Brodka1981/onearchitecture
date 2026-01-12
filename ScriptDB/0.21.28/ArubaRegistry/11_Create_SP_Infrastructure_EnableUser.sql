USE [ArubaRegistry]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_EnableUser')
	DROP PROCEDURE [dbo].[Infrastructure_EnableUser]
GO

CREATE PROCEDURE [dbo].[Infrastructure_EnableUser]
	@UserId INT,
	@Enable BIT,
	@ModifiedBy VARCHAR(64),
	@ModifyOnUtc DATETIME
AS
BEGIN
	DECLARE @statusID INT, @statusDesc VARCHAR(50), @userDefined BIT
	SELECT @statusID = u.[StatusId], @statusDesc = s.[Description], @userDefined = u.[UserDefined]
		FROM [Users] u
		INNER JOIN [UserStatus] s ON s.[StatusId] = u.[StatusId]
		WHERE u.[UserId] = @UserId

	IF(@userDefined = 0)
	BEGIN
		RAISERROR('VLD_OPERATOR_NOT_USERDEFINED_ENTITY|Cannot modify not User Defined entities.', 16, 1);
		RETURN;
	END

	IF((@Enable = 1 AND @statusID != 2	/* Inactive */) OR
	   (@Enable = 0 AND @statusID != 1 /* Active */))
	BEGIN
		DECLARE @ErrDesc NVARCHAR(2047) = 'VLD_OPERATOR_USER_STATUS_NOT_ALLOWED|Current status not allow this operation.|' + @statusDesc;
		RAISERROR(@ErrDesc, 16, 1);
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
