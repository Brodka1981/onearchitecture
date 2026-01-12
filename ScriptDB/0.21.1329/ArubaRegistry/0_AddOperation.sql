SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@InfrastructureAdminPermission int = (select PermissionID from Permissions where Description = 'InfrastructureAdminPermission'),

@NUser int = (select PermissionID from Permissions where Description = 'NotificationsUserPermission'),
@NAdmin int = (select PermissionID from Permissions where Description = 'NotificationsAdminPermission'),
@NRoot int = (select PermissionID from Permissions where Description = 'NotificationsRootPermission'),
@NReadOnly int = (select PermissionID from Permissions where Description = 'NotificationsReadOnlyPermission'),
@NDrafter int = (select PermissionID from Permissions where Description = 'NotificationsDrafterPermission'),
@DeliveryDataViewer int = (select PermissionID from Permissions where Description = 'NotificationsDeliveryDataViewerPermission');





/*+-----------------------------------------------------------------------------------+---------------+---------------+---------------+-------------------+------------------+*/
/*|    METHODS                                                                        |      USER     |     ADMIN     |      ROOT     |      READONLY     |      DRAFTER     |*/
/*+-----------------------------------------------------------------------------------+---------------+---------------+---------------+-------------------+------------------+*/
/*|    Release                                                                                                                                                               |*/
/*+-----------------------------------------------------------------------------------+---------------+---------------+---------------+-------------------+------------------+*/
/*|*/  EXEC AddOperation 'NotificationsLookup', 'GetProviderCodes'                    /*|*/   ,@NUser /*|*/ ,@NAdmin   /*|*/  ,@NRoot  /*|*/  ,@NReadOnly /*|*/  ,@NDrafter  /*|*/
/*|*/  EXEC AddOperation 'NotificationsLookup', 'GetProviderCodes'                    /*|*/   ,@DeliveryDataViewer;
/*+-----------------------------------------------------------------------------------+---------------+---------------+---------------+-------------------+------------------+*/

GO

COMMIT