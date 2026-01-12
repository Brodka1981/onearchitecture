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
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'OpenFiberIncomingMigrationNotice', 'PostCompletionOrder', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFProcessOFIncomingMigrationCompletionOrderNotice'
GO

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'OpenFiberIncomingMigrationNotice', 'PostReschedule', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFProcessOFIncomingMigrationRescheduleNotice'
GO

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'OpenFiberIncomingMigrationNotice', 'PostStatusUpdate', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFProcessOFIncomingMigrationStatusUpdateNotice'
GO

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'OpenFiberIncomingMigrationNotice', 'PostWhsEvent', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFProcessOFIncomingMigrationWhsEventNotice'
GO

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'OpenFiberIncomingMigrationNotice', 'PostOlo2oloEvent', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFProcessOFIncomingMigrationOlo2oloEventNotice'
GO


EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'OpenFiberOutgoingMigrationNotice', 'PostCheckSession', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFProcessOFOutgoingMigrationCheckSessionNotice'
GO

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'OpenFiberOutgoingMigrationNotice', 'PostWhsEvent', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFProcessOFOutgoingMigrationWhsEventNotice'
GO

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'OpenFiberOutgoingMigrationNotice', 'PostOlo2oloEvent', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFProcessOFOutgoingMigrationOlo2oloEventNotice'
GO


EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'FiberMigration', 'StartIncomingMigration', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFStartIncomingFiberMigration'
GO

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'FiberMigration', 'ResolveOutgoingMigrationSessionCodeCheck', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFResolveOutgoingFiberMigrationSessionCodeCheck'
GO

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'FiberMigration', 'ResolveOutgoingMigrationManagementCheck', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFResolveOutgoingFiberMigrationManagementCheck'
GO

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'FiberMigration', 'CancelIncomingMigration', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.WFCancelIncomingFiberMigration'
GO


-- Force cache refresh
UPDATE ReloadConfigCache SET ReloadCacheKey = CONVERT(VARCHAR(50), GETDATE(), 126) WHERE ReloadConfigCacheID = 1
GO

COMMIT
GO