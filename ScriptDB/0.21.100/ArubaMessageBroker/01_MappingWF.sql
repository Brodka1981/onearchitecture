set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end


exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PostNotificationTemplateDraft', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPostNotificationTemplateDraft'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PostScopedNotificationTemplateDraft', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPostNotificationTemplateDraft'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PutNotificationTemplateDraft', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPutNotificationTemplateDraft'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PutScopedNotificationTemplateDraft', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPutNotificationTemplateDraft'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'DeleteNotificationTemplateDraft', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFDeleteNotificationTemplateDraft'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'DeleteScopedNotificationTemplateDraft', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFDeleteNotificationTemplateDraft'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'ApproveNotificationTemplateDraft', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFApproveNotificationTemplateDraft'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'ApproveScopedNotificationTemplateDraft', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFApproveNotificationTemplateDraft'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'RejectNotificationTemplateDraft', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFRejectNotificationTemplateDraft'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'RejectScopedNotificationTemplateDraft', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFRejectNotificationTemplateDraft'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'SendNotificationTemplateDraft', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFSendNotificationTemplateDraft'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'SendNotificationTemplate', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFSendNotificationTemplate'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'DeleteResource', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFDeleteResource'


-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go