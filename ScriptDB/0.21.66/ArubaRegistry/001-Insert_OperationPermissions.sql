SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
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
@ExportData int = (select PermissionID from Permissions where Description = 'ExportData'),
@DnsPermission int = (select PermissionID from Permissions where Description = 'DnsPermission'),


@BlackListAdminPermission int = (select PermissionID from Permissions where Description = 'BlackListAdminPermission'),
@BlackListUserPermission int = (select PermissionID from Permissions where Description = 'BlackListUserPermission')



EXEC AddOperation 'Sales', 'GetVatRateForCustomer', @FullControl, @ReadCustomer, @OperatorPermission

EXEC AddOperation 'Notifications', 'PostSendNotificationEvent', @FullControl, @ReadCustomer, @OperatorPermission

EXEC AddOperation 'Customer', 'GetCustomerByFiscalCodeForRelocate', @FullControl, @ReadCustomer, @OperatorPermission

EXEC AddOperation 'Customer', 'GetCustomerByVatNumberForRelocate', @FullControl, @ReadCustomer, @OperatorPermission

EXEC AddOperation 'Customer', 'CanRelocateLoginAnagrafica', @FullControl, @ReadCustomer, @OperatorPermission

EXEC AddOperation 'Customer', 'ValidateVatNumberVIES', @FullControl, @ReadCustomer, @OperatorPermission

EXEC AddOperation 'Customer', 'PutRelocateLoginAnagrafica', @FullControl, @ReadCustomer, @OperatorPermission

EXEC AddOperation 'Customer', 'PutCustomerDefaultLanguage', @FullControl, @WriteCustomer

EXEC AddOperation 'Customer', 'PostVIESVatNumberValidation', @FullControl, @WriteCustomer

EXEC AddOperation 'OrderPayment', 'PostArubaOrderPayment', @FullControl, @OperatorPermission, @WriteOrder, @Payment

EXEC AddOperation 'Order', 'GetTotalOfOrder', @FullControl, @ReadOrder, @Payment, @OperatorPermission

EXEC AddOperation 'Customer', 'GetCustomerLanguage', @FullControl, @ReadCustomer, @OperatorPermission

EXEC AddOperation 'Customer', 'IsCloudMigratedCustomer', @FullControl, @ReadCustomer, @OperatorPermission

EXEC AddOperation 'Customer', 'IsFiscalCodeValid', @FullControl, @ReadCustomer, @OperatorPermission

EXEC AddOperation 'Customer', 'GetCustomerCloudCompany', @FullControl, @ReadCustomer, @OperatorPermission

EXEC AddOperation 'Payment', 'GetPaymentTypesByServiceType', @FullControl, @ReadCustomer, @OperatorPermission

GO

COMMIT
