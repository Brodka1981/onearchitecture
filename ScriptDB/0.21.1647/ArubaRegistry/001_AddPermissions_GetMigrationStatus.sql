USE [ArubaRegistry]
GO

SET QUOTED_IDENTIFIER ON;

DECLARE @OperationName VARCHAR(64);
DECLARE @ServiceName VARCHAR(64);
DECLARE @PermissionDescription VARCHAR(64);
DECLARE @OperationID INT;
DECLARE @PermissionID INT;

BEGIN
	SET @OperationName = 'GetMigrationStatus'
	SET @ServiceName = 'DocFly'
	SET @PermissionDescription = 'CustAreaPecAdminPermission'

	BEGIN TRAN

	-- Operations
	IF NOT EXISTS (
			SELECT *
			FROM dbo.Operations
			WHERE OperationName = @OperationName
			)
	BEGIN
		INSERT INTO dbo.Operations (
			ServiceName
			,OperationName
			)
		VALUES (
			@ServiceName
			,@OperationName
			);

		IF (@@ERROR <> 0)
		BEGIN
			ROLLBACK TRAN

			RETURN
		END
	END

	SELECT @OperationID = OperationID
	FROM dbo.Operations
	WHERE OperationName = @OperationName

	SELECT @PermissionID = PermissionID
	FROM dbo.Permissions
	WHERE Description = @PermissionDescription

	-- OperationPermissions
	IF NOT EXISTS (
			SELECT *
			FROM dbo.OperationPermissions
			WHERE OperationID = @OperationID
				AND PermissionID = @PermissionID
			)
	BEGIN
		INSERT INTO dbo.OperationPermissions (
			OperationID
			,PermissionID
			)
		VALUES (
			@OperationID
			,@PermissionID
			);

		IF (@@ERROR <> 0)
		BEGIN
			ROLLBACK TRAN

			RETURN
		END
	END

	COMMIT TRAN
END
