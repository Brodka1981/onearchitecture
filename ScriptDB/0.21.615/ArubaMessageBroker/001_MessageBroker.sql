SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaMessageBroker
GO

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'Contract', 
'CCInsertContractSignatures', 
1, 
'Aruba.Workflow.ArubaWF', 
'Aruba.Workflow.ArubaWF.WFContract.WFInsertContractSignatures'

GO

COMMIT 

EXEC USP_Infrastructure_PutReloadConfigCacheUpdate
GO