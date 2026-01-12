set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

-- Snippets
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Snippets', 'PostSnippet', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Snippets.WFPostSnippet'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Snippets', 'PutSnippet', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Snippets.WFPutSnippet'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Snippets', 'DeleteSnippet', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Snippets.WFDeleteSnippet'

-- Master Templates
exec USP_AddOrUpdate_MapperWebApiWorkflow 'MasterTemplates', 'PostMasterTemplate', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.MasterTemplates.WFPostMasterTemplate'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'MasterTemplates', 'PutMasterTemplate', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.MasterTemplates.WFPutMasterTemplate'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'MasterTemplates', 'DeleteMasterTemplate', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.MasterTemplates.WFDeleteMasterTemplate'

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go