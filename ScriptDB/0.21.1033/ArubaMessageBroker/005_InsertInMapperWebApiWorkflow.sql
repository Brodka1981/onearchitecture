SET XACT_ABORT ON
BEGIN TRAN
GO 

USE [ArubaMessageBroker]
GO

-- ReloadConfigCache
IF NOT EXISTS (SELECT 1 FROM ReloadConfigCache WHERE ReloadConfigCacheID = 1) 
BEGIN
	INSERT INTO ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) VALUES (1, '1')
END


-- MapperWebApiWorkflow (USP_AddOrUpdate_MapperWebApiWorkflow @Controller, @Action, @CompanyID, @WorkflowClassAssembly, @WorkflowClassName)
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'FiberService', 'UpdateFiberServiceVoiceProvisioning', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFUpdateFiberServiceVoiceProvisioning'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'FiberService', 'FiberServiceVoiceDeactivate', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFFiberServiceVoiceDeactivate'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'FiberService', 'FiberServiceVoiceConfigureRouter', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFFiberServiceVoiceConfigureRouter'


-- Force cache refresh
UPDATE ReloadConfigCache SET ReloadCacheKey = CONVERT(VARCHAR(50), GETDATE(), 126) WHERE ReloadConfigCacheID = 1
GO

COMMIT
GO