USE ArubaMessageBroker
GO

SET XACT_ABORT ON
BEGIN TRANSACTION
GO

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContractCommunications', 'PostContractCommunication', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFInsertContractCommunication'
GO
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContractCommunications', 'PostContractCommunicationSendEmail', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFSendEmailContractCommunication'
GO

COMMIT 

EXEC USP_Infrastructure_PutReloadConfigCacheUpdate
GO