SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE [ArubaRegistry]
GO

DECLARE @OperationID INT;
SELECT @OperationID = [OperationID] FROM [Operations] WHERE [ServiceName] = 'Notifications' AND [OperationName] = 'GetResourceNotificationTemplates'

IF(@OperationID IS NOT NULL)
BEGIN
	DELETE FROM [OperationPermissions] WHERE [OperationID] = @OperationID
	DELETE FROM [Operations] WHERE [OperationID] = @OperationID
END

GO

COMMIT
GO
