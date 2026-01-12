SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@InfrastructureAdminPermission int = (select PermissionID from Permissions where Description = 'InfrastructureAdminPermission'),

@NotificationsReadOnlyPermission int = (select PermissionID from Permissions where Description = 'NotificationsReadOnlyPermission'),
@NotificationsUserPermission int = (select PermissionID from Permissions where Description = 'NotificationsUserPermission'),
@NotificationsAdminPermission int = (select PermissionID from Permissions where Description = 'NotificationsAdminPermission'),
@NotificationsRootPermission int = (select PermissionID from Permissions where Description = 'NotificationsRootPermission')


/* DeliveryData */
EXEC AddOperation 'DeliveryData', 'GetDeliveryDataSummary', @NotificationsReadOnlyPermission
EXEC AddOperation 'DeliveryData', 'GetDeliveryDataSyncOperation', @NotificationsReadOnlyPermission
EXEC AddOperation 'DeliveryData', 'GetDeliveryData', @NotificationsReadOnlyPermission
EXEC AddOperation 'DeliveryData', 'GetDeliveryDataDetails', @NotificationsReadOnlyPermission
--EXEC AddOperation 'DeliveryData', 'GetScopedDeliveryData', @NotificationsAdminPermission
--EXEC AddOperation 'DeliveryData', 'GetScopedDeliveryDataDetails', @NotificationsAdminPermission


/* ServiceTypes */
EXEC AddOperation 'ServiceTypes', 'GetServiceTypesBase', @NotificationsReadOnlyPermission
--EXEC AddOperation 'ServiceTypes', 'GetScopedServiceTypesBase', @NotificationsAdminPermission
EXEC AddOperation 'ServiceTypes', 'GetServiceTypes', @NotificationsReadOnlyPermission
--EXEC AddOperation 'ServiceTypes', 'GetScopedServiceTypes', @NotificationsAdminPermission
EXEC AddOperation 'ServiceTypes', 'GetServiceTypeDetails', @NotificationsReadOnlyPermission
--EXEC AddOperation 'ServiceTypes', 'GetScopedServiceTypeDetails', @NotificationsAdminPermission
--EXEC AddOperation 'ServiceTypes', 'PostServiceType', @NotificationsRootPermission
--EXEC AddOperation 'ServiceTypes', 'PutServiceType', @NotificationsRootPermission
--EXEC AddOperation 'ServiceTypes', 'PutScopedServiceType', @NotificationsAdminPermission	 
--EXEC AddOperation 'ServiceTypes', 'DeleteServiceType', @NotificationsRootPermission
EXEC AddOperation 'ServiceTypes', 'GetUsers', @NotificationsReadOnlyPermission
EXEC AddOperation 'ServiceTypes', 'GetServiceTypeUsers', @NotificationsReadOnlyPermission
--EXEC AddOperation 'ServiceTypes', 'GetScopedServiceTypeUsers', @NotificationsAdminPermission
--EXEC AddOperation 'ServiceTypes', 'PostServiceTypeUser', @NotificationsRootPermission
--EXEC AddOperation 'ServiceTypes', 'DeleteServiceTypeUser', @NotificationsRootPermission


/* NotificationsLookup */
EXEC AddOperation 'NotificationsLookup', 'GetLanguages', @NotificationsReadOnlyPermission


/* Notifications */
EXEC AddOperation 'Notifications', 'GetNotificationTypesBase', @NotificationsReadOnlyPermission
EXEC AddOperation 'Notifications', 'GetNotificationTypes', @NotificationsReadOnlyPermission
EXEC AddOperation 'Notifications', 'GetNotificationType', @NotificationsReadOnlyPermission
--EXEC AddOperation 'Notifications', 'PostNotificationType', @NotificationsRootPermission
--EXEC AddOperation 'Notifications', 'PutNotificationType', @NotificationsRootPermission
--EXEC AddOperation 'Notifications', 'DeleteNotificationType', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'GetNotifications', @NotificationsReadOnlyPermission
EXEC AddOperation 'Notifications', 'GetNotification', @NotificationsReadOnlyPermission
EXEC AddOperation 'Notifications', 'GetParameterTypes', @NotificationsReadOnlyPermission
--EXEC AddOperation 'Notifications', 'PostNotification', @NotificationsRootPermission
--EXEC AddOperation 'Notifications', 'PutNotification', @NotificationsRootPermission
--EXEC AddOperation 'Notifications', 'DeleteNotification', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'GetNotificationTemplate', @NotificationsReadOnlyPermission
--EXEC AddOperation 'Notifications', 'PostNotificationTemplate', @NotificationsRootPermission
--EXEC AddOperation 'Notifications', 'PutNotificationTemplate', @NotificationsRootPermission
--EXEC AddOperation 'Notifications', 'DeleteNotificationTemplate', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'GetResources', @NotificationsReadOnlyPermission
EXEC AddOperation 'Notifications', 'PostGetResourcesByName', @NotificationsReadOnlyPermission
--EXEC AddOperation 'Notifications', 'PostResource', @NotificationsRootPermission
--EXEC AddOperation 'Notifications', 'PutResource', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'GetAttachableFiles', @NotificationsReadOnlyPermission
--EXEC AddOperation 'Notifications', 'DeleteScopedNotification', @NotificationsAdminPermission
--EXEC AddOperation 'Notifications', 'GetScopedNotification', @NotificationsAdminPermission
--EXEC AddOperation 'Notifications', 'GetScopedNotifications', @NotificationsAdminPermission
--EXEC AddOperation 'Notifications', 'PostScopedNotification', @NotificationsAdminPermission
--EXEC AddOperation 'Notifications', 'PutScopedNotification', @NotificationsAdminPermission
--EXEC AddOperation 'Notifications', 'GetScopedNotificationTemplate', @NotificationsAdminPermission
--EXEC AddOperation 'Notifications', 'PostScopedNotificationTemplate', @NotificationsAdminPermission
--EXEC AddOperation 'Notifications', 'PutScopedNotificationTemplate', @NotificationsAdminPermission
--EXEC AddOperation 'Notifications', 'DeleteScopedNotificationTemplate', @NotificationsAdminPermission
--EXEC AddOperation 'Notifications', 'SendNotification', @NotificationsUserPermission, @NotificationsAdminPermission, @NotificationsRootPermission

	 	 
/* NotificationConfigs */ 	 
EXEC AddOperation 'NotificationConfigs', 'GetDeliveryProviderTypes', @NotificationsReadOnlyPermission
EXEC AddOperation 'NotificationConfigs', 'GetDeliveryProvidersBase', @NotificationsReadOnlyPermission
EXEC AddOperation 'NotificationConfigs', 'GetDeliveryProviders', @NotificationsReadOnlyPermission
--EXEC AddOperation 'NotificationConfigs', 'GetDeliveryProviderDetails', @NotificationsRootPermission
--EXEC AddOperation 'NotificationConfigs', 'PostDeliveryProvider', @NotificationsRootPermission
--EXEC AddOperation 'NotificationConfigs', 'PutDeliveryProvider', @NotificationsRootPermission
--EXEC AddOperation 'NotificationConfigs', 'DeleteDeliveryProvider', @NotificationsRootPermission



/* ** OLD Notifications V1 ************************************************************************** */
EXEC AddOperation 'Notification', 'GetTemplates', @NotificationsReadOnlyPermission
EXEC AddOperation 'Notification', 'GetTemplateDetails', @NotificationsReadOnlyPermission
EXEC AddOperation 'Notification', 'GetDeliveryData', @NotificationsReadOnlyPermission
EXEC AddOperation 'Notification', 'GetLookupValues', @NotificationsReadOnlyPermission
--EXEC AddOperation 'Notification', 'PutTemplate', @InfrastructureAdminPermission
EXEC AddOperation 'Notification', 'GetDeliveryDataDetails', @NotificationsReadOnlyPermission
EXEC AddOperation 'Notification', 'GetDeliveryDataSummary', @NotificationsReadOnlyPermission
EXEC AddOperation 'Notification', 'GetDeliveryDataSyncOperation', @NotificationsReadOnlyPermission


GO

COMMIT
