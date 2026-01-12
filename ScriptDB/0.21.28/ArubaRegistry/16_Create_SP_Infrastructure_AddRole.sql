USE [ArubaRegistry]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_AddRole')
	DROP PROCEDURE [dbo].[Infrastructure_AddRole]
GO

CREATE PROCEDURE [dbo].[Infrastructure_AddRole]
	@Description VARCHAR(64),
	@PermissionIDs VARCHAR(MAX),
	@RoleID INT OUTPUT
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

	IF EXISTS (SELECT 1 FROM [Roles] WHERE [Description] = @Description)
	BEGIN
		RAISERROR('VLD_PERMISSION_ROLE_ALREADY_EXISTS|There is already a Role with same Description.', 16, 1);
		RETURN;
	END

	BEGIN TRANSACTION

	BEGIN TRY
		INSERT INTO [Roles] ([Description], [UserDefined]) VALUES (@Description, 1)
		SELECT @RoleID = SCOPE_IDENTITY()

		INSERT INTO [RolePermissions] ([RoleID], [PermissionID]) (SELECT @RoleID, ID FROM @pids)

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
