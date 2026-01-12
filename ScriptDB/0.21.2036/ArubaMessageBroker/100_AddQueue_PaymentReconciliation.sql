USE ArubaMessageBroker

begin tran
 
-- ConfigQueue - (USP_AddOrUpdate_ConfigQueue @Name, @IsEnabled, @IsDefault, @ConsumerInstances, @DeadLetterQueueTTLSec = 600)
exec USP_AddOrUpdate_ConfigQueue 'PaymentReconciliation', 1, 0, 25
 
-- MapperWorkflowQueue - (USP_AddOrUpdate_MapperWorkflowQueue @WorkflowClassAssembly, @WorkflowClassName, @CompanyID, @IsAsync, @ConfigQueueName)
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.Operator.WFPostReconciliation', null, null, 'PaymentReconciliation'
 
-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO
 
commit