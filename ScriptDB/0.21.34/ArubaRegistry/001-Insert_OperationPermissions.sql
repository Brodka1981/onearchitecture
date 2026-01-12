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



EXEC AddOperation 'Coupons', 'GetCloudCoupon', @FullControl, @ReadCustomer, @OperatorPermission
EXEC AddOperation 'Order', 'PostOrderCloudRechargeCredit', @FullControl, @ReadCustomer, @OperatorPermission
EXEC AddOperation 'Customer', 'ExistsFiscalCode', @FullControl, @ReadCustomer, @OperatorPermission
EXEC AddOperation 'Customer', 'ExistsVatNumber', @FullControl, @ReadCustomer, @OperatorPermission
EXEC AddOperation 'Customer', 'GetSecretQuestions', @FullControl, @ReadCustomer, @OperatorPermission
EXEC AddOperation 'CustomerAreaCloud', 'GetCloudDetails', @FullControl, @ReadCustomer
EXEC AddOperation 'CustomerAreaCloud', 'ResetPassword', @FullControl, @WriteCustomer
EXEC AddOperation 'CustomerAreaCloud', 'ToggleSmsTresholdLimitAlert', @FullControl, @WriteCustomer
EXEC AddOperation 'CustomerAreaCloud', 'PutUserContacts', @FullControl, @WriteCustomer
EXEC AddOperation 'CustomerAreaCloud', 'PutCloudTresholdLimitAmount', @FullControl, @WriteCustomer
EXEC AddOperation 'CustomerAreaCloud', 'CreateFriendCode', @FullControl, @WriteCustomer
EXEC AddOperation 'Blacklist', 'GetCheckItem', @FullControl
EXEC AddOperation 'CustomerAreaCloud', 'PutSharedFriendCode', @FullControl, @ReadCustomer
EXEC AddOperation 'Discount', 'GetBestCloudDiscount', @FullControl, @ReadCustomer, @OperatorPermission

GO

COMMIT
