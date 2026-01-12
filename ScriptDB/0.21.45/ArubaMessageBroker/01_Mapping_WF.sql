set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

exec USP_AddOrUpdate_ConfigQueue 'InfrastructureFast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'InfrastructureAsync', 1, 0, 5


-- MapperWebApiWorkflow (USP_AddOrUpdate_MapperWebApiWorkflow @Controller, @Action, @CompanyID, @WorkflowClassAssembly, @WorkflowClassName)
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notification', 'PutTemplate', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFNotification.WFPutTemplate'


-- MapperWorkflowQueue - (USP_AddOrUpdate_MapperWorkflowQueue @WorkflowClassAssembly, @WorkflowClassName, @CompanyID, @IsAsync, @ConfigQueueName)
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFNotification.WFPutTemplate', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFNotification.WFPutTemplate', null, 1, 'InfrastructureAsync'

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go