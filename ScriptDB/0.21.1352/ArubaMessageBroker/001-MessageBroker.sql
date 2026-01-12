USE [ArubaMessageBroker]
GO

SET XACT_ABORT ON
BEGIN TRANSACTION
GO 

-- ReloadConfigCache
IF NOT EXISTS (SELECT 1 FROM ReloadConfigCache WHERE ReloadConfigCacheID = 1) 
BEGIN
	INSERT INTO ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) VALUES (1, '1')
END


-- MapperWebApiWorkflow (USP_AddOrUpdate_MapperWebApiWorkflow @Controller, @Action, @CompanyID, @WorkflowClassAssembly, @WorkflowClassName)
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'FiberService', 'SendNewOfferAvailabilityNotification', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFNotifyNewOfferAvailabilityToCustomer'

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'FiberServiceOffer', 'ChangeOffer', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFChangeFiberOffer'


-- Force cache refresh
UPDATE ReloadConfigCache SET ReloadCacheKey = CONVERT(VARCHAR(50), GETDATE(), 126) WHERE ReloadConfigCacheID = 1
GO

COMMIT
GO