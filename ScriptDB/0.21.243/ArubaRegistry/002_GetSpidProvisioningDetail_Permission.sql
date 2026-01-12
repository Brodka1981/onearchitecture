SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@FullControl int = (select PermissionID from Permissions where Description = 'FullControl'),
@ReadCustomer int = (select PermissionID from Permissions where Description = 'ReadCustomer'),
@WriteCustomer int = (select PermissionID from Permissions where Description = 'WriteCustomer'),
@ESecurityAdminPermission int = (select PermissionID from Permissions where Description = 'ESecurityAdminPermission')

-- DocFly API
EXEC AddOperation 'Spid', 'GetSpidProvisioningDetail', @ESecurityAdminPermission, @FullControl, @ReadCustomer, @WriteCustomer

GO

COMMIT
