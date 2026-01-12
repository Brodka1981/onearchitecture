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
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'CreateCostSummaryReport', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFCreateCostSummaryReport'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'DeleteCostSummaryReport', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFDeleteCostSummaryReport'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'ConfirmCostSummaryReport', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFConfirmCostSummaryReport'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'UploadCostSummaryReportInvoiceFile', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFUploadCostSummaryReportInvoiceFile'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'PassiveInvoice', 'ProcessCostSummaryReport', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.PassiveInvoice.WFProcessCostSummaryReport'

-- Force cache refresh
UPDATE ReloadConfigCache SET ReloadCacheKey = CONVERT(VARCHAR(50), GETDATE(), 126) WHERE ReloadConfigCacheID = 1
GO

COMMIT
GO