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
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceExpiry', 'PostConfiguration', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPostConfiguration'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceExpiry', 'PutConfiguration', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPutConfiguration'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceExpiry', 'DeleteConfiguration', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFDeleteConfiguration'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceExpiry', 'PostAvailableLanguage', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPostAvailableLanguage'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceExpiry', 'PutAvailableLanguage', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPutAvailableLanguage'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceExpiry', 'DeleteAvailableLanguage', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFDeleteAvailableLanguage'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceExpiry', 'PostChannel', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPostChannel'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceExpiry', 'PutChannel', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPutChannel'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceExpiry', 'DeleteChannel', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFDeleteChannel'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceExpiry', 'PostChannelRecipient', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPostChannelRecipient'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceExpiry', 'PutChannelRecipient', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPutChannelRecipient'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceExpiry', 'DeleteChannelRecipient', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFDeleteChannelRecipient'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceExpiry', 'PostWindow', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPostWindow'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceExpiry', 'PutWindow', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPutWindow'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceExpiry', 'DeleteWindow', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFDeleteWindow'


-- MapperWorkflowQueue - (USP_AddOrUpdate_MapperWorkflowQueue @WorkflowClassAssembly, @WorkflowClassName, @CompanyID, @IsAsync, @ConfigQueueName)
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPostConfiguration', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPutConfiguration', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFDeleteConfiguration', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPostAvailableLanguage', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPutAvailableLanguage', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFDeleteAvailableLanguage', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPostChannel', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPutChannel', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFDeleteChannel', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPostChannelRecipient', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPutChannelRecipient', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFDeleteChannelRecipient', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPostWindow', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPutWindow', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFDeleteWindow', null, null, 'InfrastructureFast'


exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPostConfiguration', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPutConfiguration', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFDeleteConfiguration', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPostAvailableLanguage', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPutAvailableLanguage', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFDeleteAvailableLanguage', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPostChannel', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPutChannel', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFDeleteChannel', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPostChannelRecipient', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPutChannelRecipient', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFDeleteChannelRecipient', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPostWindow', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFPutWindow', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.WFDeleteWindow', null, 1, 'InfrastructureAsync'

update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go