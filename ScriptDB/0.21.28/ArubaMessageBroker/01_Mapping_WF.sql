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
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Operator', 'PostOperator', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFOperator.WFPostOperator'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Operator', 'PutOperatorRoles', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFOperator.WFPutOperatorRoles'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Operator', 'PutOperatorStatus', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFOperator.WFPutOperatorStatus'




exec USP_AddOrUpdate_MapperWebApiWorkflow 'Permission', 'PostPermission', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFPermission.WFPostPermission'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Permission', 'PostRole', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFPermission.WFPostRole'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Permission', 'PutPermission', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFPermission.WFPutPermission'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Permission', 'PutRole', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFPermission.WFPutRole'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Permission', 'PutOperationPermissions', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFPermission.WFPutOperationPermissions'






-- MapperWorkflowQueue - (USP_AddOrUpdate_MapperWorkflowQueue @WorkflowClassAssembly, @WorkflowClassName, @CompanyID, @IsAsync, @ConfigQueueName)
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFOperator.WFPostOperator', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFOperator.WFPutOperatorRoles', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFOperator.WFPutOperatorStatus', null, null, 'InfrastructureFast'

exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFOperator.WFPostOperator', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFOperator.WFPutOperatorRoles', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFOperator.WFPutOperatorStatus', null, 1, 'InfrastructureAsync'




exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFPermission.WFPostPermission', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFPermission.WFPostRole', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFPermission.WFPutPermission', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFPermission.WFPutRole', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFPermission.WFPutOperationPermissions', null, null, 'InfrastructureFast'

exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFPermission.WFPostPermission', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFPermission.WFPostRole', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFPermission.WFPutPermission', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFPermission.WFPutRole', null, 1, 'InfrastructureAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFPermission.WFPutOperationPermissions', null, 1, 'InfrastructureAsync'



-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go