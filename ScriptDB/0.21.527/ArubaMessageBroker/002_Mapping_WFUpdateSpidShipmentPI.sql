USE ArubaMessageBroker
GO

SET XACT_ABORT on
BEGIN TRAN
GO
 
-- ReloadConfigCache
IF NOT EXISTS (
                SELECT 1 
                  FROM ReloadConfigCache 
                 WHERE ReloadConfigCacheID = 1
            ) 
            BEGIN
                INSERT INTO ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) 
                     VALUES (1, '1')
            END
 
 
-- MapperWebApiWorkflow (USP_AddOrUpdate_MapperWebApiWorkflow @Controller, @Action, @CompanyID, @WorkflowClassAssembly, @WorkflowClassName)
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'Spid', 'GetListOfSpidShipmentFilteredPI', 1, 'Aruba.Workflow.ESecurity', 'Aruba.Workflow.ESecurity.Spid.WFUpdateSpidShipmentPI'
 
-- Force cache refresh
UPDATE ReloadConfigCache 
   SET ReloadCacheKey = CONVERT(varchar(50), GETDATE(), 126) 
 WHERE ReloadConfigCacheID = 1
GO
 
COMMIT
GO