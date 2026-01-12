USE [ArubaRegistry]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_UpdateOperationPermissions')
	DROP PROCEDURE [dbo].[Infrastructure_UpdateOperationPermissions]
GO

CREATE PROCEDURE [dbo].[Infrastructure_UpdateOperationPermissions]
	@OperationID INT,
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

	IF NOT EXISTS(SELECT 1 FROM [Operations] WHERE [OperationID] = @OperationID)
	BEGIN
		RAISERROR('VLD_PERMISSION_OPERATION_NOT_FOUND|Specified Operation does not exists.', 16, 1);
		RETURN;
	END

	/* Non posso eliminare l'operation da permission non UserDefined */
	IF EXISTS(SELECT 1 FROM [OperationPermissions] op INNER JOIN [Permissions] p ON p.[PermissionID] = op.[PermissionID]
		WHERE op.[OperationID] = @OperationID AND p.[UserDefined] = 0 AND op.[PermissionID] NOT IN (SELECT ID FROM @pids))
	BEGIN
		RAISERROR('VLD_PERMISSION_NOT_USERDEFINED_ENTITY|Cannot modify not User Defined entities.', 16, 1);
		RETURN;
	END

	/* Non aggiungere l'operation a permission non UserDefined */
	IF EXISTS(SELECT 1 FROM [Permissions] WHERE [UserDefined] = 0 AND [PermissionID] IN (
		SELECT ID FROM @pids WHERE ID NOT IN (SELECT [PermissionID] FROM [OperationPermissions] WHERE [OperationID] = @OperationID)))
	BEGIN
		RAISERROR('VLD_PERMISSION_NOT_USERDEFINED_ENTITY|Cannot modify not User Defined entities.', 16, 1);
		RETURN;
	END


	BEGIN TRANSACTION

	BEGIN TRY

		/* Cancello le PermissionID mancanti */
		DELETE FROM [OperationPermissions] WHERE [OperationID] = @OperationID AND [PermissionID] NOT IN (SELECT ID FROM @pids)
	
		/* Cancello dalla @pids quelli già presenti */
		DELETE FROM @pids WHERE ID IN (SELECT [PermissionID] FROM [OperationPermissions] WHERE [OperationID] = @OperationID)

		/* Inserisco i rimanenti */
		IF EXISTS(SELECT 1 FROM @pids)
		BEGIN
			INSERT INTO [OperationPermissions] ([OperationID], [PermissionID]) (SELECT @OperationID, ID FROM @pids)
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
