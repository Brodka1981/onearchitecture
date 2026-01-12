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
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'CloudMigration', 'ChangeCloudOwnership', 1, 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFChangeCloudOwnership'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'CloudMigration', 'AddCloudUser', 1, 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFAddCloudUser'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'CloudMigration', 'AddCloudServices', 1, 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFAddCloudServices'

-- Force cache refresh
UPDATE ReloadConfigCache SET ReloadCacheKey = CONVERT(VARCHAR(50), GETDATE(), 126) WHERE ReloadConfigCacheID = 1
GO

COMMIT
GO
