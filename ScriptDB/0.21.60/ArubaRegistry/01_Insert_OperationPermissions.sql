SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@InfrastructureAdminPermission int = (select PermissionID from Permissions where Description = 'InfrastructureAdminPermission'),

@NotificationsUserPermission int = (select PermissionID from Permissions where Description = 'NotificationsUserPermission'),
@NotificationsAdminPermission int = (select PermissionID from Permissions where Description = 'NotificationsAdminPermission'),
@NotificationsRootPermission int = (select PermissionID from Permissions where Description = 'NotificationsRootPermission')

/* DeliveryData */
EXEC AddOperation 'DeliveryData', 'GetDeliveryDataSummary', @NotificationsAdminPermission, @NotificationsRootPermission
EXEC AddOperation 'DeliveryData', 'GetDeliveryDataSyncOperation', @NotificationsAdminPermission, @NotificationsRootPermission
EXEC AddOperation 'DeliveryData', 'GetDeliveryData', @NotificationsRootPermission
EXEC AddOperation 'DeliveryData', 'GetDeliveryDataDetails', @NotificationsRootPermission
EXEC AddOperation 'DeliveryData', 'GetScopedDeliveryData', @NotificationsAdminPermission
EXEC AddOperation 'DeliveryData', 'GetScopedDeliveryDataDetails', @NotificationsAdminPermission


/* ServiceTypes */
EXEC AddOperation 'ServiceTypes', 'GetServiceTypesBase', @NotificationsRootPermission
EXEC AddOperation 'ServiceTypes', 'GetScopedServiceTypesBase', @NotificationsAdminPermission
EXEC AddOperation 'ServiceTypes', 'GetServiceTypes', @NotificationsRootPermission
EXEC AddOperation 'ServiceTypes', 'GetScopedServiceTypes', @NotificationsAdminPermission
EXEC AddOperation 'ServiceTypes', 'GetServiceTypeDetails', @NotificationsRootPermission
EXEC AddOperation 'ServiceTypes', 'GetScopedServiceTypeDetails', @NotificationsAdminPermission	 
EXEC AddOperation 'ServiceTypes', 'PostServiceType', @NotificationsRootPermission
EXEC AddOperation 'ServiceTypes', 'PutServiceType', @NotificationsRootPermission
EXEC AddOperation 'ServiceTypes', 'PutScopedServiceType', @NotificationsAdminPermission	 
EXEC AddOperation 'ServiceTypes', 'DeleteServiceType', @NotificationsRootPermission
EXEC AddOperation 'ServiceTypes', 'GetUsers', @NotificationsAdminPermission, @NotificationsRootPermission
EXEC AddOperation 'ServiceTypes', 'GetServiceTypeUsers', @NotificationsRootPermission
EXEC AddOperation 'ServiceTypes', 'GetScopedServiceTypeUsers', @NotificationsAdminPermission	 
EXEC AddOperation 'ServiceTypes', 'PostServiceTypeUser', @NotificationsRootPermission
EXEC AddOperation 'ServiceTypes', 'DeleteServiceTypeUser', @NotificationsRootPermission


/* NotificationsLookup */
EXEC AddOperation 'NotificationsLookup', 'GetLanguages', @NotificationsUserPermission, @NotificationsAdminPermission, @NotificationsRootPermission


/* Notifications */
EXEC AddOperation 'Notifications', 'GetNotificationTypesBase', @NotificationsAdminPermission, @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'GetNotificationTypes', @NotificationsAdminPermission, @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'GetNotificationType', @NotificationsAdminPermission, @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'PostNotificationType', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'PutNotificationType', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'DeleteNotificationType', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'GetNotifications', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'GetNotification', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'GetParameterTypes', @NotificationsAdminPermission, @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'PostNotification', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'PutNotification', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'DeleteNotification', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'GetNotificationTemplate', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'PostNotificationTemplate', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'PutNotificationTemplate', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'DeleteNotificationTemplate', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'GetResources', @NotificationsAdminPermission, @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'PostGetResourcesByName', @NotificationsAdminPermission, @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'PostResource', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'PutResource', @NotificationsRootPermission
EXEC AddOperation 'Notifications', 'GetAttachableFiles', @NotificationsAdminPermission,	@NotificationsRootPermission
EXEC AddOperation 'Notifications', 'DeleteScopedNotification', @NotificationsAdminPermission
EXEC AddOperation 'Notifications', 'GetScopedNotification', @NotificationsAdminPermission
EXEC AddOperation 'Notifications', 'GetScopedNotifications', @NotificationsAdminPermission
EXEC AddOperation 'Notifications', 'PostScopedNotification', @NotificationsAdminPermission
EXEC AddOperation 'Notifications', 'PutScopedNotification', @NotificationsAdminPermission
EXEC AddOperation 'Notifications', 'GetScopedNotificationTemplate', @NotificationsAdminPermission
EXEC AddOperation 'Notifications', 'PostScopedNotificationTemplate', @NotificationsAdminPermission
EXEC AddOperation 'Notifications', 'PutScopedNotificationTemplate', @NotificationsAdminPermission
EXEC AddOperation 'Notifications', 'DeleteScopedNotificationTemplate', @NotificationsAdminPermission
EXEC AddOperation 'Notifications', 'SendNotification', @NotificationsUserPermission, @NotificationsAdminPermission, @NotificationsRootPermission

	 	 
/* NotificationConfigs */ 	 
EXEC AddOperation 'NotificationConfigs', 'GetDeliveryProviderTypes', @NotificationsAdminPermission,	@NotificationsRootPermission
EXEC AddOperation 'NotificationConfigs', 'GetDeliveryProvidersBase', @NotificationsAdminPermission,	@NotificationsRootPermission
EXEC AddOperation 'NotificationConfigs', 'GetDeliveryProviders', @NotificationsAdminPermission,	@NotificationsRootPermission
EXEC AddOperation 'NotificationConfigs', 'GetDeliveryProviderDetails', @NotificationsRootPermission
EXEC AddOperation 'NotificationConfigs', 'PostDeliveryProvider', @NotificationsRootPermission
EXEC AddOperation 'NotificationConfigs', 'PutDeliveryProvider', @NotificationsRootPermission
EXEC AddOperation 'NotificationConfigs', 'DeleteDeliveryProvider', @NotificationsRootPermission



GO

COMMIT
