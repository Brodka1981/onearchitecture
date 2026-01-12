SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@ESecurityAdminPermission int = (select PermissionID from Permissions where Description = 'ESecurityAdminPermission'),
@OperatorPermission int = (select PermissionID from Permissions where Description = 'OperatorPermission')

-- DocFly API
EXEC AddOperation 'Order', 'PostValidateEsecurityOrder', @ESecurityAdminPermission, @OperatorPermission 

GO

COMMIT