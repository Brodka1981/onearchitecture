SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@FullControl int = (select PermissionID from Permissions where Description = 'FullControl'),
@ESecurityAdminPermission int = (select PermissionID from Permissions where Description = 'ESecurityAdminPermission'),
@OperatorPermission int = (select PermissionID from Permissions where Description = 'OperatorPermission'),
@ExternalSpidPermission int = (select PermissionID from Permissions where Description = 'ExternalSpidPermission')

-- DocFly API
EXEC AddOperation 'Spid', 'PostImportSpidService', @ESecurityAdminPermission, @FullControl, @OperatorPermission, @ExternalSpidPermission 

GO

COMMIT