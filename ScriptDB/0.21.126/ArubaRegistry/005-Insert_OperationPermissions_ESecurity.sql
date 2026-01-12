SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@ESecurityAdminPermission int = (select PermissionID from Permissions where Description = 'ESecurityAdminPermission')

-- DocFly API
EXEC AddOperation 'DocFly', 'AllineaAnagrafica', @ESecurityAdminPermission

EXEC AddOperation 'Spid', 'GetTokenFromSpidID', @ESecurityAdminPermission

EXEC AddOperation 'Notifications', 'PostSendNotificationEvent', @ESecurityAdminPermission

GO

COMMIT
