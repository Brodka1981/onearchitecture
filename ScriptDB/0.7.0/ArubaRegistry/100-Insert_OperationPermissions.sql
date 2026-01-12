set XACT_ABORT on
BEGIN TRANSACTION
go

USE ArubaRegistry
GO

declare 
@FullControl int = (select PermissionID from Permissions where Description = 'FullControl'),
@Common int = (select PermissionID from Permissions where Description = 'Common'),
@WriteAuthentication int = (select PermissionID from Permissions where Description = 'WriteAuthentication'),
@ReadGeneric int = (select PermissionID from Permissions where Description = 'ReadGeneric'),
@ReadContract int = (select PermissionID from Permissions where Description = 'ReadContract'),
@WriteContract int = (select PermissionID from Permissions where Description = 'WriteContract'),
@ReadCustomer int = (select PermissionID from Permissions where Description = 'ReadCustomer'),
@WriteCustomer int = (select PermissionID from Permissions where Description = 'WriteCustomer'),
@InsertCustomer int = (select PermissionID from Permissions where Description = 'InsertCustomer'),
@CustomerHints int = (select PermissionID from Permissions where Description = 'CustomerHints'),
@ReadNotification int = (select PermissionID from Permissions where Description = 'ReadNotification'),
@WriteNotification int = (select PermissionID from Permissions where Description = 'WriteNotification'),
@Payment int = (select PermissionID from Permissions where Description = 'Payment'),
@ReadProduct int = (select PermissionID from Permissions where Description = 'ReadProduct'),
@WriteProduct int = (select PermissionID from Permissions where Description = 'WriteProduct'),
@WriteOrder int = (select PermissionID from Permissions where Description = 'WriteOrder'),
@ReadOrder int = (select PermissionID from Permissions where Description = 'ReadOrder'),
@ReadServiceContract int = (select PermissionID from Permissions where Description = 'ReadServiceContract'),
@ReadDedicatedServer int = (select PermissionID from Permissions where Description = 'ReadDedicatedServer'),
@Pec int = (select PermissionID from Permissions where Description = 'Pec'),
@ReadTermsConditions int = (select PermissionID from Permissions where Description = 'ReadTermsConditions'),
@WriteTermsConditions int = (select PermissionID from Permissions where Description = 'WriteTermsConditions'),
@OperatorPermission int = (select PermissionID from Permissions where Description = 'OperatorPermission'),
@ExportData int = (select PermissionID from Permissions where Description = 'ExportData')

exec AddOperation 'Contact', 'PostContactRequest', @WriteNotification, @FullControl, @OperatorPermission
exec AddOperation 'Services', 'GetServices', @ReadDedicatedServer, @FullControl, @OperatorPermission
exec AddOperation 'ServerGroup', 'GetIsRenewable', @ReadDedicatedServer, @FullControl, @OperatorPermission
exec AddOperation 'DedicatedServer', 'GetIsRenewable', @ReadDedicatedServer, @FullControl, @OperatorPermission
exec AddOperation 'Housing', 'GetIsRenewable', @ReadDedicatedServer, @FullControl, @OperatorPermission
exec AddOperation 'Vps', 'GetIsRenewable', @ReadDedicatedServer, @FullControl, @OperatorPermission

go

commit