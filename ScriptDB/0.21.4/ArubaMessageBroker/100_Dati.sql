set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

exec USP_AddOrUpdate_ConfigQueue 'BlackListFast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'BlackListAsync', 1, 0, 5


-- MapperWebApiWorkflow (USP_AddOrUpdate_MapperWebApiWorkflow @Controller, @Action, @CompanyID, @WorkflowClassAssembly, @WorkflowClassName)
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Blacklist', 'PostCreateItem', 1, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFBlacklist.WFCreateBlacklistItem'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Blacklist', 'PostDeleteItem', 1, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFBlacklist.WFDeleteBlacklistItem'


-- MapperWorkflowQueue - (USP_AddOrUpdate_MapperWorkflowQueue @WorkflowClassAssembly, @WorkflowClassName, @CompanyID, @IsAsync, @ConfigQueueName)
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFBlacklist.WFCreateBlacklistItem', null, null, 'BlackListFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFBlacklist.WFDeleteBlacklistItem', null, null, 'BlackListFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFBlacklist.WFCreateBlacklistItem', null, 1, 'BlackListAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFBlacklist.WFDeleteBlacklistItem', null, 1, 'BlackListAsync'


-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go