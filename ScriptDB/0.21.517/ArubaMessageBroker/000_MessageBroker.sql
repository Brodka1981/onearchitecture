USE ArubaMessageBroker
GO

SET XACT_ABORT ON
BEGIN TRANSACTION
GO

UPDATE MapperWebApiWorkflow SET Action='PostContractCommunication' WHERE Controller ='CommercialContractCommunications' and Action='PostCommContractCommunication'
GO

COMMIT 

EXEC USP_Infrastructure_PutReloadConfigCacheUpdate
GO