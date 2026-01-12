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
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'MigrationKit', 'ValidateImportCsv', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.MigrationKit.WFValidateImportCsv'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'MigrationKit', 'CreateMigrationList', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.MigrationKit.WFCreateMigrationList'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'MigrationKit', 'StartMigration', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.MigrationKit.WFStartMigration'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'MigrationKit', 'DeleteMigrationList', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.MigrationKit.WFDeleteMigrationList'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'MigrationKit', 'ExportEligibleFiberServices', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.MigrationKit.WFExportEligibleFiberServices'
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'MigrationKit', 'ExportMigrationListStatus', 1, 'Aruba.Workflow.Connectivity', 'Aruba.Workflow.Connectivity.MigrationKit.WFExportMigrationListStatus'

-- Force cache refresh
UPDATE ReloadConfigCache SET ReloadCacheKey = CONVERT(VARCHAR(50), GETDATE(), 126) WHERE ReloadConfigCacheID = 1
GO

COMMIT
GO
