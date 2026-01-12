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

exec AddOperation 'CommercialContract', 'GetCommercialContracts', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetCommercialContract', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetArticles', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetSearchLookup', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetInitialServerConfiguration', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'PostCommercialContract', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'PutCommercialContract', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'DeleteCommercialContract', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetAttachmentFile', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'PostAttachmentFile', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetEditorLookup', @FullControl, @OperatorPermission
exec AddOperation 'Order', 'PostOrderCommercialContract', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetMultiOrders', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetServices', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'PostGenerateCommercialContractOrders', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'PostCancelContractMultiorder', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetCommercialContractEvasion', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'PostContractEvasion', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'PostAssignServiceResources', @FullControl, @OperatorPermission
exec AddOperation 'CustomerCommercialContract', 'GetCommercialContracts', @FullControl,@ReadCustomer, @WriteCustomer
exec AddOperation 'CustomerCommercialContract', 'GetCommercialContract', @FullControl,@ReadCustomer, @WriteCustomer
exec AddOperation 'CustomerCommercialContract', 'PostContractRenew', @FullControl,@ReadCustomer, @WriteCustomer
exec AddOperation 'CommercialContract', 'PostContractRenew', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetOrderDetail', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetCommercialContractInvoicingDetails', @FullControl, @OperatorPermission
exec AddOperation 'CustomerCommercialContract', 'PutCommercialContractAutomaticRenewal', @FullControl,@ReadCustomer, @WriteCustomer
exec AddOperation 'CustomerCommercialContract', 'GetCommercialContractServiceAssociatedServices', @FullControl,@ReadCustomer, @WriteCustomer
exec AddOperation 'CommercialContract', 'GetAssignedServices', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'PutCommercialContractAttachmentAndNote', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'PutCommercialContractStatus', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'PostCancelContractMultiorder', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetInvoicingLookup', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetEvasionLookup', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'PostDuplicateCommercialContract', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'GetCommercialContractVision', @FullControl, @OperatorPermission
exec AddOperation 'CommercialContract', 'PostImportIntranetOperators', @FullControl

go

commit