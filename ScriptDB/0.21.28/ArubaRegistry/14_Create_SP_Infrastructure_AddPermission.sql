USE [ArubaRegistry]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_AddPermission')
	DROP PROCEDURE [dbo].[Infrastructure_AddPermission]
GO

CREATE PROCEDURE [dbo].[Infrastructure_AddPermission]
	@Description VARCHAR(64),
	@OperationIDs VARCHAR(MAX),
	@PermissionID INT OUTPUT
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

	IF EXISTS (SELECT 1 FROM [Permissions] WHERE [Description] = @Description)
	BEGIN
		RAISERROR('VLD_PERMISSION_PERMISSION_ALREADY_EXISTS|There is already a Permission with same Description.', 16, 1);
		RETURN;
	END

	BEGIN TRANSACTION

	BEGIN TRY
		INSERT INTO [Permissions] ([Description], [UserDefined]) VALUES (@Description, 1)
		SELECT @PermissionID = SCOPE_IDENTITY()

		INSERT INTO [OperationPermissions] ([OperationID], [PermissionID]) (SELECT ID, @PermissionID FROM @oids)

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
