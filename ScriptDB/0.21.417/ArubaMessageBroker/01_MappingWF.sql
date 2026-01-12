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
exec USP_AddOrUpdate_MapperWebApiWorkflow 'UserDevices', 'SaveUserDevice', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.UserDevices.WFSaveUserDevice'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'UserDevices', 'RenewDeviceID', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.UserDevices.WFRenewDeviceID'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'UserDevices', 'DisconnectUserDevice', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.UserDevices.WFDisconnectDevice'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'UserDevices', 'DisconnectDevice', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.UserDevices.WFDisconnectDevice'

-- Save(Scoped)NotificationTemplates
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'SaveNotificationTemplates', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFSaveNotificationTemplates'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'SaveScopedNotificationTemplates', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFSaveNotificationTemplates'


-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go