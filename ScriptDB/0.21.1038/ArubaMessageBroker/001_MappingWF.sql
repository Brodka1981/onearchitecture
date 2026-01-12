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
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'FastwebDeliveryNotice', 'PostManualActivationStart', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFProcessFWManualActivationStartNotice'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'FastwebDeliveryNotice', 'PostManualActivationStatusUpdate', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFProcessFWManualActivationStatusUpdateNotice'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'FastwebDeliveryNotice', 'PostManualActivationSuccess', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFProcessFWManualActivationSuccessNotice'


-- Force cache refresh
UPDATE ReloadConfigCache SET ReloadCacheKey = CONVERT(VARCHAR(50), GETDATE(), 126) WHERE ReloadConfigCacheID = 1
GO

COMMIT
GO