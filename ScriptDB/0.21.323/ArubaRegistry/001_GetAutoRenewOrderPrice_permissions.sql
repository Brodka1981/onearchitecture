SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@FullControl int = (select PermissionID from Permissions where Description = 'FullControl'),
@ReadCustomer int = (select PermissionID from Permissions where Description = 'ReadCustomer'),
@ESecurityAdminPermission int = (select PermissionID from Permissions where Description = 'ESecurityAdminPermission'),
@CustAreaPecAdminPermission int = (select PermissionID from Permissions where Description = 'CustAreaPecAdminPermission'),
@OperatorPermission int = (select PermissionID from Permissions where Description = 'OperatorPermission')

-- ESECURITY API
EXEC AddOperation 'Order', 'GetAutoRenewOrderPrice', @ESecurityAdminPermission, @FullControl, @ReadCustomer, @CustAreaPecAdminPermission, @OperatorPermission 

GO

COMMIT