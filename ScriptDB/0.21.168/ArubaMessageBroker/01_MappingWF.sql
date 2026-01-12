set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end


exec USP_AddOrUpdate_MapperWebApiWorkflow 'Release', 'PostRelease', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPostRelease'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Release', 'PutRelease', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPutRelease'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Release', 'DeleteRelease', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFDeleteRelease'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Release', 'PostReleaseNotification', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPostReleaseNotification'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Release', 'DeleteReleaseNotification', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFDeleteReleaseNotification'


-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go