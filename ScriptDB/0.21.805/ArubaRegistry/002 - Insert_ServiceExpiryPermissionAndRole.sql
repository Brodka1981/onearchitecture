USE [ArubaRegistry]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
BEGIN TRANSACTION
GO

DECLARE @ServiceExpiry VARCHAR(64) = 'ServiceExpiry'
DECLARE @NotUserDefined BIT = 0
DECLARE @ServiceExpiryOperationID INT
DECLARE @ServiceExpiryPermissionID INT
DECLARE @ServiceExpiryPermissionDescription VARCHAR(64) = 'ExpiredNotificationPermission'
DECLARE @ServiceExpiryRoleID INT
DECLARE @ServiceExpiryRoleDescription VARCHAR(64) = 'ExpiredNotificationAdmin'

IF NOT EXISTS(SELECT 1 FROM Permissions WHERE Description = @ServiceExpiryPermissionDescription)
BEGIN
	EXEC AddPermission @ServiceExpiryPermissionDescription, @NotUserDefined, @ServiceExpiryPermissionID OUTPUT
	
	PRINT 'NEW PERMISSION ID: ' + CAST(@ServiceExpiryPermissionID as VARCHAR)
	
	DECLARE operation_cursor CURSOR FOR 
		SELECT OperationID 
		FROM   Operations 
		WHERE  ServiceName = @ServiceExpiry
	
	OPEN operation_cursor
	FETCH NEXT FROM operation_cursor INTO @ServiceExpiryOperationID
	
	WHILE @@FETCH_STATUS = 0
	BEGIN
		INSERT INTO OperationPermissions (OperationID, PermissionID)
		VALUES (@ServiceExpiryOperationID, @ServiceExpiryPermissionID)
		
		FETCH NEXT FROM operation_cursor INTO @ServiceExpiryOperationID
	END
END

IF NOT EXISTS(SELECT 1 FROM Roles WHERE Description = @ServiceExpiryRoleDescription) 
AND @ServiceExpiryPermissionID IS NOT NULL
BEGIN
	EXEC AddRole @ServiceExpiryRoleDescription, @NotUserDefined, @ServiceExpiryRoleID OUTPUT
	
	INSERT INTO RolePermissions (RoleID, PermissionID)
	VALUES (@ServiceExpiryRoleID, @ServiceExpiryPermissionID)
END

PRINT 'NEW ROLE ID: ' + CAST(@ServiceExpiryRoleID AS VARCHAR)

COMMIT
GO