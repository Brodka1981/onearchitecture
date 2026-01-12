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
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'AGCOM', 'ExportComplianceCommunications', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.AGCOM.WFExportComplianceCommunications'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'AGCOM', 'SendNotifications', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.AGCOM.WFSendNotifications'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'AGCOM', 'SendNotificationsProcessingError', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.AGCOM.WFSendNotificationsProcessingError'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'AGCOM', 'SendNotificationsSendingError', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.AGCOM.WFSendNotificationsSendingError'

-- Force cache refresh
UPDATE ReloadConfigCache SET ReloadCacheKey = CONVERT(VARCHAR(50), GETDATE(), 126) WHERE ReloadConfigCacheID = 1
GO

COMMIT
GO
