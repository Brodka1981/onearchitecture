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

EXEC AddOperation 'CommercialContract', 'PostCommercialContractFromSAP', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'PutCommercialContractFromSAPSetRetryExecution', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'GetCommContractSAPRichieste', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'GetCommContractSAPRichiestePaginate', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'GetCommContractSAPOperazioni', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'GetCommContractSAPStatiRichieste', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'GetCommContractSAPSequenzaEsecuzione', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'GetCommContractSAPSequenzaEsecuzioneOperazioni', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'GetSearchSAPLookup', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'GetCommContractSAPRichiestaDetail', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'GetCommContractSAPInvioEsitoLog', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'PostDeleteCommContractsSAPSubentriPosizioniSAP', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'GetCommContractSAPExportContractsPaginato', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'PutCommContractSAPPreparaExport', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'PutCommContractSAPResetPrepara', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'GetCommContractSAPExportContracts', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'GetCommContractSAPExportContractsDetail', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'GetSAPMaterialMappings', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'GetCommContractSAPExportContractsPrepareAction', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContract', 'GetCommContractsSAPContractsCloudComputing', @FullControl,@OperatorPermission
EXEC AddOperation 'CommercialContract', 'SendCallbackToSAP', @FullControl,@OperatorPermission
GO


go

commit
