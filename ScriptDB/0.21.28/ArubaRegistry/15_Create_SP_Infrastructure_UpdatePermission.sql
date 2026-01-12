USE [ArubaRegistry]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_UpdatePermission')
	DROP PROCEDURE [dbo].[Infrastructure_UpdatePermission]
GO

CREATE PROCEDURE [dbo].[Infrastructure_UpdatePermission]
	@PermissionID INT,
	@Description VARCHAR(64),
	@OperationIDs VARCHAR(MAX)
AS
BEGIN
	DECLARE @tmp TABLE(ID varchar(max))
	INSERT @tmp SELECT * FROM fnSplitter(@OperationIDs, '|')

	IF EXISTS(SELECT 1 FROM @tmp WHERE ISNUMERIC(ID) != 1)
	BEGIN
		RAISERROR('VLD_PERMISSION_INVALID_OPERATIONIDS|OperationIDs parameter contains one or more non numeric IDs.', 16, 1);
		RETURN;
	END

	DECLARE @oids TABLE(ID INT)
	INSERT @oids SELECT * FROM @tmp

	IF EXISTS(SELECT 1 FROM @oids WHERE ID NOT IN (SELECT [OperationID] FROM [Operations]))
	BEGIN
		RAISERROR('VLD_PERMISSION_MISSING_OPERATION|One or more OperationIDs are missing on db.', 16, 1);
		RETURN;
	END

	IF EXISTS (SELECT 1 FROM [Permissions] WHERE [Description] = @Description AND [PermissionID] != @PermissionID)
	BEGIN
		RAISERROR('VLD_PERMISSION_PERMISSION_ALREADY_EXISTS|There is already a Permission with same Description.', 16, 1);
		RETURN;
	END


	DECLARE @pid INT, @userDefined BIT
	SELECT @pid = [PermissionID], @userDefined = [UserDefined] FROM [Permissions] WHERE [PermissionID] = @PermissionID

	IF(@pid IS NULL)
	BEGIN
		RAISERROR('VLD_PERMISSION_PERMISSION_NOT_FOUND|Specified Permission does not exists.', 16, 1);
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
		UPDATE [Permissions] SET [Description] = @Description
		WHERE [PermissionID] = @PermissionID

		
		/* Cancello le OperationID mancanti */
		DELETE FROM [OperationPermissions] WHERE [PermissionID] = @PermissionID AND [OperationID] NOT IN (SELECT ID FROM @oids)
	
		/* Cancello dalla @oids quelli già presenti */
		DELETE FROM @oids WHERE ID IN (SELECT [OperationID] FROM [OperationPermissions] WHERE [PermissionID] = @PermissionID)

		/* Inserisco i rimanenti */
		IF EXISTS(SELECT 1 FROM @oids)
		BEGIN
			INSERT INTO [OperationPermissions] ([OperationID], [PermissionID]) (SELECT ID, @PermissionID FROM @oids)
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
