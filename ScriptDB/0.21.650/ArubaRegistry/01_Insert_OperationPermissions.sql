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
@NDrafter int = (select PermissionID from Permissions where Description = 'NotificationsDrafterPermission')





/*+-----------------------------------------------------------------------------------+---------------+---------------+---------------+-------------------+------------------+*/
/*|    METHODS                                                                        |      USER     |     ADMIN     |      ROOT     |      READONLY     |      DRAFTER     |*/
/*+-----------------------------------------------------------------------------------+---------------+---------------+---------------+-------------------+------------------+*/
/*|                                                                                                                                                                          |*/
/*|    DeliveryData                                                                                                                                                          |*/
/*+-----------------------------------------------------------------------------------+---------------+---------------+---------------+-------------------+------------------+*/
/*|*/  EXEC AddOperation 'DeliveryData', 'GetDeliveryDataByReferenceID'             /*|*/           /*|*/           /*|*/  ,@NRoot  /*|*/  ,@NReadOnly  /*|*/              /*|*/
/*+-----------------------------------------------------------------------------------+---------------+---------------+---------------+-------------------+------------------+*/
/*|*/  EXEC AddOperation 'DeliveryData', 'GetScopedDeliveryDataByReferenceID'       /*|*/           /*|*/ ,@NAdmin  /*|*/           /*|*/               /*|*/  ,@NDrafter  /*|*/
/*+-----------------------------------------------------------------------------------+---------------+---------------+---------------+-------------------+------------------+*/


GO

COMMIT
