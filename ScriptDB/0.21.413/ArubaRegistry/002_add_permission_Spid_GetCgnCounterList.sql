SET XACT_ABORT ON

USE ArubaRegistry
GO

DECLARE 
@FullControlPermission int = (select PermissionID from Permissions where Description = 'FullControl'),
@ReadCustomerPermission int = (select PermissionID from Permissions where Description = 'ReadCustomer'),
@ESecurityAdminPermission int = (select PermissionID from Permissions where Description = 'ESecurityAdminPermission')

-- DocFly API
EXEC AddOperation 'Spid', 'GetCgnCounterList', @ESecurityAdminPermission, @FullControlPermission, @ReadCustomerPermission 

GO
