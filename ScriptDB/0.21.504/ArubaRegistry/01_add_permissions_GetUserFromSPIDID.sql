SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@ESecurityAdminPermission int = (select PermissionID from Permissions where Description = 'ESecurityAdminPermission')

-- DocFly API
EXEC AddOperation 'Spid', 'GetUserFromSPIDID', @ESecurityAdminPermission

GO

COMMIT
