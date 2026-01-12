USE ArubaMessageBroker
GO

SET XACT_ABORT ON
BEGIN TRANSACTION
GO

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PostCommercialContractFromSAP', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFCommercialContractFromSAP'
GO
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PutCommercialContractFromSAPSetRetryExecution', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFCommercialContractFromSAPSetRetryExecution'
GO
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PostDeleteCommContractsSAPSubentriPosizioniSAP', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFCommercialContractDeleteSubentriPosizioniSAP'
GO
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PutCommContractSAPPreparaExport', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFCommercialContractSAPPreparaExport'
GO
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PutCommContractSAPResetPrepara', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFCommercialContractSAPResetPrepara'
GO
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'DeleteSAPRequest', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFCommercialContractFromSAPDeleteRequest'
GO
COMMIT 

EXEC USP_Infrastructure_PutReloadConfigCacheUpdate
GO