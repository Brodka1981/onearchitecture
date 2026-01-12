SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE @ESecurityAdminPermission int = (select PermissionID from Permissions where Description = 'ESecurityAdminPermission')

EXEC AddOperation 'Spid', 'GetServiceStatus', @ESecurityAdminPermission

GO

COMMIT
