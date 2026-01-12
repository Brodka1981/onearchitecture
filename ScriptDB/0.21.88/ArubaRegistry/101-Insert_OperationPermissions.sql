SET XACT_ABORT ON
BEGIN TRANSACTION
GO
 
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
 
exec AddOperation 'CommercialContract', 'GetContractsResourcesCloudExpired', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'PostContractServiceMetadata', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetItemSubstitutionLookup', @FullControl, @OperatorPermission

exec AddOperation 'CommercialContract', 'GetExpiredContracts', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetExpiredResources', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetServicesFromExpiredContract', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetServicesFromExpiredResource', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'PostMarkServiceExternal', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'PostCancelService', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'PostMarkItemExternal', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'PostCancelItem', @FullControl, @OperatorPermission

go

commit