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
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'CreateEntry', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFCreateEntry'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'UpdateEntry', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFUpdateEntry'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'DeleteEntry', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFDeleteEntry'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'CreateMatchCriteria', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFCreateMatchCriteria'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'UpdateMatchCriteria', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFUpdateMatchCriteria'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'DeleteMatchCriteria', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFDeleteMatchCriteria'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'CreateTemplate', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFCreateTemplate'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'UpdateTemplate', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFUpdateTemplate'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'DeleteTemplate', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFDeleteTemplate'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'CreateTemplateEntry', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFCreateTemplateEntry'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'UpdateTemplateEntry', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFUpdateTemplateEntry'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'DeleteTemplateEntry', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFDeleteTemplateEntry'

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'CreateInvoice', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFCreateInvoice'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'UpdateInvoice', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFUpdateInvoice'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'DeleteInvoice', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFDeleteInvoice'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'ValidateInvoiceFile', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFValidateInvoiceFile'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'EnqueueInvoiceReconciliationSchedule', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFEnqueueInvoiceReconciliationSchedule'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'CancelInvoiceReconciliationSchedule', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFCancelInvoiceReconciliationSchedule'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'ExportInvoiceItems', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFExportInvoiceItems'

-- così via per ogni coppia action-wf

-- Force cache refresh
UPDATE ReloadConfigCache SET ReloadCacheKey = CONVERT(VARCHAR(50), GETDATE(), 126) WHERE ReloadConfigCacheID = 1
GO

COMMIT
GO