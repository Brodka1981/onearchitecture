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

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 
	'Payment', 
	'PostDeviceAutomaticPaymentsAuthorization', 
	1, 
	'Aruba.Workflow.ArubaWF',
	'Aruba.Workflow.ArubaWF.WFPayment.WFPostDeviceAutomaticPaymentsAuthorization'
GO

-- Force cache refresh
UPDATE ReloadConfigCache SET ReloadCacheKey = CONVERT(VARCHAR(50), GETDATE(), 126) WHERE ReloadConfigCacheID = 1
GO

COMMIT