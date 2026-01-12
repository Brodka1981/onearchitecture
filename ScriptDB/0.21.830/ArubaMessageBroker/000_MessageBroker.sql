USE ArubaMessageBroker
GO

SET XACT_ABORT ON
BEGIN TRANSACTION
GO

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PutCommercialContractFlexible', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFUpdateCommercialContractFlexible'
GO

COMMIT 

EXEC USP_Infrastructure_PutReloadConfigCacheUpdate
GO