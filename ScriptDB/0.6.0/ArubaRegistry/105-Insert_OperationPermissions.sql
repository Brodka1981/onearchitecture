set XACT_ABORT on
BEGIN TRANSACTION
go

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

exec AddOperation 'Order', 'GetOrders', @ReadCustomer, @FullControl, @OperatorPermission
exec AddOperation 'DedicatedServer', 'GetServers', @FullControl, @ReadDedicatedServer, @OperatorPermission
exec AddOperation 'Housing', 'GetServers', @FullControl, @ReadDedicatedServer, @OperatorPermission
exec AddOperation 'Housing', 'GetServerDetails', @FullControl, @ReadDedicatedServer, @OperatorPermission
exec AddOperation 'ServerGroup', 'GetGroups', @FullControl, @ReadDedicatedServer, @OperatorPermission
exec AddOperation 'ServerGroup', 'GetDetails', @FullControl, @ReadDedicatedServer, @OperatorPermission
exec AddOperation 'ServerGroup', 'GetServers', @FullControl, @ReadDedicatedServer, @OperatorPermission
exec AddOperation 'DedicatedServer', 'RebootServer', @FullControl, @ReadDedicatedServer, @OperatorPermission
exec AddOperation 'Housing', 'RebootServer', @FullControl, @ReadDedicatedServer, @OperatorPermission
exec AddOperation 'Order', 'PutOrder', @FullControl, @ReadDedicatedServer, @OperatorPermission
exec AddOperation 'Offer', 'PostImportOffersRequest', @FullControl, @OperatorPermission
exec AddOperation 'Vps', 'GetServers', @FullControl, @ReadDedicatedServer, @OperatorPermission
exec AddOperation 'Vps', 'GetServerDetails', @FullControl, @ReadDedicatedServer, @OperatorPermission

go

commit