USE [ArubaRegistry]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_DeleteUser')
	DROP PROCEDURE [dbo].[Infrastructure_DeleteUser]
GO

CREATE PROCEDURE [dbo].[Infrastructure_DeleteUser]
	@UserId INT,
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

	IF(@statusID != 1 /* Active */ AND @statusID != 2 /* Inactive */)
	BEGIN
		DECLARE @ErrDesc NVARCHAR(2047) = 'VLD_OPERATOR_USER_STATUS_NOT_ALLOWED|Current status not allow this operation.|' + @statusDesc;
		RAISERROR(@ErrDesc, 16, 1);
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
