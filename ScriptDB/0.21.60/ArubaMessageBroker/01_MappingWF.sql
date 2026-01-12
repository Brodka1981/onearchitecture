set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

exec USP_AddOrUpdate_ConfigQueue 'NotificationsFast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'NotificationsAsync', 1, 0, 5
exec USP_AddOrUpdate_ConfigQueue 'NotificationsLowAsync', 1, 0, 5
exec USP_AddOrUpdate_ConfigQueue 'NotificationsMediumAsync', 1, 0, 10
exec USP_AddOrUpdate_ConfigQueue 'NotificationsHighAsync', 1, 0, 20


exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Notifications', null, null, null, 'NotificationsFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Notifications', null, null, 1, 'NotificationsAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFSendNotificationLow', null, 1, 'NotificationsLowAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFSendNotificationMedium', null, 1, 'NotificationsMediumAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFSendNotificationHigh', null, 1, 'NotificationsHighAsync'


exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceTypes', 'PostServiceType', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.ServiceTypes.WFPostServiceType'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceTypes', 'PutServiceType', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.ServiceTypes.WFPutServiceType'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceTypes', 'PutScopedServiceType', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.ServiceTypes.WFPutServiceType'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceTypes', 'DeleteServiceType', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.ServiceTypes.WFDeleteServiceType'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceTypes', 'PostServiceTypeUser', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.ServiceTypes.WFPostServiceTypeUser'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceTypes', 'DeleteServiceTypeUser', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.ServiceTypes.WFDeleteServiceTypeUser'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PostNotificationType', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPostNotificationType'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PutNotificationType', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPutNotificationType'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'DeleteNotificationType', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFDeleteNotificationType'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PostNotification', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPostNotification'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PutNotification', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPutNotification'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'DeleteNotification', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFDeleteNotification'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PostNotificationTemplate', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPostNotificationTemplate'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PutNotificationTemplate', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPutNotificationTemplate'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'DeleteNotificationTemplate', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFDeleteNotificationTemplate'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PostResource', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPostResource'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PutResource', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPutResource'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'DeleteScopedNotification', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFDeleteNotification'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PostScopedNotification', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPostNotification'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PutScopedNotification', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPutNotification'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PostScopedNotificationTemplate', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPostNotificationTemplate'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PutScopedNotificationTemplate', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFPutNotificationTemplate'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'DeleteScopedNotificationTemplate', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFDeleteNotificationTemplate'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'SendNotification', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.Notifications.WFSendNotification'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'NotificationConfigs', 'PostDeliveryProvider', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.NotificationConfigs.WFPostDeliveryProvider'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'NotificationConfigs', 'PutDeliveryProvider', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.NotificationConfigs.WFPutDeliveryProvider'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'NotificationConfigs', 'DeleteDeliveryProvider', 1, 'Aruba.Workflow.Notifications', 'Aruba.Workflow.Notifications.NotificationConfigs.WFDeleteDeliveryProvider'



/* Increase Max Attempts */
exec USP_AddOrUpdate_WorkflowOperationOption 'Aruba.Workflow.Notifications.Notifications.WFSendNotificationLow', null, null, 10000, 600
exec USP_AddOrUpdate_WorkflowOperationOption 'Aruba.Workflow.Notifications.Notifications.WFSendNotificationMedium', null, null, 10000, 600
exec USP_AddOrUpdate_WorkflowOperationOption 'Aruba.Workflow.Notifications.Notifications.WFSendNotificationHigh', null, null, 10000, 600


-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go