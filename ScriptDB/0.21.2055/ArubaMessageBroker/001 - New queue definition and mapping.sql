USE ArubaMessageBroker
GO

SET XACT_ABORT ON

BEGIN TRANSACTION
GO

-- ReloadConfigCache
IF NOT EXISTS (SELECT 1 FROM ReloadConfigCache WHERE ReloadConfigCacheID = 1) 
BEGIN
	INSERT INTO ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) VALUES (1, '1')
END


EXEC USP_AddOrUpdate_ConfigQueue @Name = 'ConnectivityRenew', @IsEnabled = 1, @IsDefault = 0, @ConsumerInstances = 1
GO

EXEC USP_AddOrUpdate_MapperWorkflowQueue @WorkflowClassAssembly = 'Aruba.Workflow.Connectivity', @WorkflowClassName = 'Aruba.Workflow.Connectivity.WFMakeConnectivityAutoRenew', @CompanyID = NULL, @IsAsync = NULL, @ConfigQueueName = 'ConnectivityRenew'
GO


-- Force cache refresh
UPDATE ReloadConfigCache SET ReloadCacheKey = CONVERT(VARCHAR(50), GETDATE(), 126) WHERE ReloadConfigCacheID = 1
GO

COMMIT
GO