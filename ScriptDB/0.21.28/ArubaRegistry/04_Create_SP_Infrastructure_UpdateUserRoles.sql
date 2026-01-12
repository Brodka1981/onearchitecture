USE [ArubaRegistry]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_UpdateUserRoles')
	DROP PROCEDURE [dbo].[Infrastructure_UpdateUserRoles]
GO

CREATE PROCEDURE [dbo].[Infrastructure_UpdateUserRoles]
	@UserID INT,
	@RoleIDs VARCHAR(MAX)
AS
BEGIN
	DECLARE @tmp TABLE(ID varchar(max))
	INSERT @tmp SELECT * FROM fnSplitter(@RoleIDs, '|')

	IF EXISTS(SELECT 1 FROM @tmp WHERE ISNUMERIC(ID) != 1)
	BEGIN
		RAISERROR('VLD_OPERATOR_INVALID_ROLEIDS|RoleIDs parameter contains one or more non numeric IDs.', 16, 1);
		RETURN;
	END

	DECLARE @rids TABLE(ID INT)
	INSERT @rids SELECT * FROM @tmp

	IF EXISTS(SELECT 1 FROM @rids WHERE ID NOT IN (SELECT RoleID FROM Roles))
	BEGIN
		RAISERROR('VLD_OPERATOR_MISSING_ROLE|One or more RoleIDs are missing on db.', 16, 1);
		RETURN;
	END

	DECLARE @userName VARCHAR(64), @statusID INT, @statusDesc VARCHAR(50), @userDefined BIT
	SELECT @userName = u.[Username], @statusID = u.[StatusId], @statusDesc = s.[Description], @userDefined = u.[UserDefined]
		FROM [Users] u
		INNER JOIN [UserStatus] s ON s.[StatusId] = u.[StatusId]
		WHERE u.[UserId] = @UserId

	IF(@userDefined = 0)
	BEGIN
		RAISERROR('VLD_OPERATOR_NOT_USERDEFINED_ENTITY|Cannot modify not User Defined entities.', 16, 1);
		RETURN;
	END

	IF(@statusID != 1 /* Active */)
	BEGIN
		DECLARE @ErrDesc NVARCHAR(2047) = 'VLD_OPERATOR_USER_STATUS_NOT_ALLOWED|Current status not allow this operation.|' + @statusDesc;
		RAISERROR(@ErrDesc, 16, 1);
		RETURN;
	END


	BEGIN TRANSACTION

	BEGIN TRY

		/* Cancello i RoleID mancanti */
		DELETE FROM UserRoles WHERE UserId = @UserID AND RoleID NOT IN (SELECT ID FROM @rids)
	
		/* Cancello dalla @rids quelli già presenti */
		DELETE FROM @rids WHERE ID IN (SELECT RoleID FROM UserRoles WHERE UserId = @UserID)

		/* Inserisco i rimanenti */
		IF EXISTS(SELECT 1 FROM @rids)
		BEGIN
			INSERT INTO UserRoles (Username, RoleID, UserId) (SELECT @userName, ID, @UserID FROM @rids)
		END

		COMMIT TRANSACTION
	END TRY
	BEGIN CATCH
		ROLLBACK TRANSACTION

		DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(), @ErrorSeverity = ERROR_SEVERITY(), @ErrorState = ERROR_STATE();
		RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
	END CATCH
END
GO

COMMIT TRAN
