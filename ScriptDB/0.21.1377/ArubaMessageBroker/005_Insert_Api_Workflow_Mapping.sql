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

-- @Controller, @Action, @CompanyID, @WorkflowClassAssembly, @WorkflowClassName
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'FiberServiceEmptyIntervention', 'ExportPins', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.EmptyIntervention.WFExportPins'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'FiberServiceEmptyIntervention', 'CreatePin', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.EmptyIntervention.WFCreatePin'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'FiberServiceEmptyIntervention', 'UpdatePin', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.EmptyIntervention.WFUpdatePin'

-- Force cache refresh
UPDATE ReloadConfigCache SET ReloadCacheKey = CONVERT(VARCHAR(50), GETDATE(), 126) WHERE ReloadConfigCacheID = 1
GO

COMMIT
GO
