SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@ESecurityAdmin int = (select PermissionID from Permissions where Description = 'ESecurityAdminPermission'),
@FullControl int = (select PermissionID from Permissions where Description = 'FullControl'),
@OperatorPermission int = (select PermissionID from Permissions where Description = 'OperatorPermission'),
@ExternalSpidPermission int = (select PermissionID from Permissions where Description = 'ExternalSpidPermission')

EXEC AddOperation 'Spid', 'UpdateSpidData', @ESecurityAdmin, @FullControl, @OperatorPermission, @ExternalSpidPermission

GO

COMMIT