USE [ArubaRegistry]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_UpdateRole')
	DROP PROCEDURE [dbo].[Infrastructure_UpdateRole]
GO

CREATE PROCEDURE [dbo].[Infrastructure_UpdateRole]
	@RoleID INT,
	@Description VARCHAR(64),
	@PermissionIDs VARCHAR(MAX)
AS
BEGIN
	DECLARE @tmp TABLE(ID varchar(max))
	INSERT @tmp SELECT * FROM fnSplitter(@PermissionIDs, '|')

	IF EXISTS(SELECT 1 FROM @tmp WHERE ISNUMERIC(ID) != 1)
	BEGIN
		RAISERROR('VLD_PERMISSION_INVALID_PERMISSIONIDS|PermissionIDs parameter contains one or more non numeric IDs.', 16, 1);
		RETURN;
	END

	DECLARE @pids TABLE(ID INT)
	INSERT @pids SELECT * FROM @tmp

	IF EXISTS(SELECT 1 FROM @pids WHERE ID NOT IN (SELECT [PermissionID] FROM [Permissions]))
	BEGIN
		RAISERROR('VLD_PERMISSION_MISSING_PERMISSION|One or more PermissionIDs are missing on db.', 16, 1);
		RETURN;
	END

	IF EXISTS (SELECT 1 FROM [Roles] WHERE [Description] = @Description AND [RoleID] != @RoleID)
	BEGIN
		RAISERROR('VLD_PERMISSION_ROLE_ALREADY_EXISTS|There is already a Role with same Description.', 16, 1);
		RETURN;
	END


	DECLARE @rid INT, @userDefined BIT
	SELECT @rid = [RoleID], @userDefined = [UserDefined] FROM [Roles] WHERE [RoleID] = @RoleID

	IF(@rid IS NULL)
	BEGIN
		RAISERROR('VLD_PERMISSION_ROLE_NOT_FOUND|Specified Role does not exists.', 16, 1);
		RETURN;
	END

	IF(@userDefined = 0)
	BEGIN
		RAISERROR('VLD_PERMISSION_NOT_USERDEFINED_ENTITY|Cannot modify not User Defined entities.', 16, 1);
		RETURN;
	END


	BEGIN TRANSACTION

	BEGIN TRY
		/* Aggiorno la Description */
		UPDATE [Roles] SET [Description] = @Description
		WHERE [RoleID] = @RoleID

		
		/* Cancello le PermissionID mancanti */
		DELETE FROM [RolePermissions] WHERE [RoleID] = @RoleID AND [PermissionID] NOT IN (SELECT ID FROM @pids)
	
		/* Cancello dalla @pids quelli già presenti */
		DELETE FROM @pids WHERE ID IN (SELECT [PermissionID] FROM [RolePermissions] WHERE [RoleID] = @RoleID)

		/* Inserisco i rimanenti */
		IF EXISTS(SELECT 1 FROM @pids)
		BEGIN
			INSERT INTO [RolePermissions] ([RoleID], [PermissionID]) (SELECT @RoleID, ID FROM @pids)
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
