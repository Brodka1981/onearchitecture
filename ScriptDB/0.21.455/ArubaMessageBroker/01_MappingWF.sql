set XACT_ABORT on
begin tran
go

USE [ArubaMessageBroker]
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

-- UserDevices
exec USP_AddOrUpdate_MapperWebApiWorkflow 'UserDevices', 'SubscribeToTopic', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.UserDevices.WFSubscribeToTopic'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'UserDevices', 'UnsubscribeFromTopic', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.UserDevices.WFUnsubscribeFromTopic'


-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go