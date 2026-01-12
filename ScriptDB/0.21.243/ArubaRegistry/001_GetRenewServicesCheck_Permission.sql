SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@CustAreaPecAdminPermission int = (select PermissionID from Permissions where Description = 'CustAreaPecAdminPermission'),
@ESecurityAdminPermission int = (select PermissionID from Permissions where Description = 'ESecurityAdminPermission'),
@FullControlPermission int = (select PermissionID from Permissions where Description = 'FullControl'),
@OperatorPermission int = (select PermissionID from Permissions where Description = 'OperatorPermission'),
@ReadCustomer int = (select PermissionID from Permissions where Description = 'ReadCustomer')

-- DocFly API
EXEC AddOperation 'Spid', 'GetRenewServicesCheck', @ESecurityAdminPermission, @CustAreaPecAdminPermission, @FullControlPermission, @ReadCustomer, @OperatorPermission

GO

COMMIT
