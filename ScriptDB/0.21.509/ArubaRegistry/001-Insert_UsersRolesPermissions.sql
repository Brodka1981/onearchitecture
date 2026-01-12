SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE [ArubaRegistry]
GO

DECLARE @UserName_ConnectivityOFGateway VARCHAR(50) = 'proxyapi-openfiber@aruba.it'
DECLARE @UserName_NotificationsDeliveryDataViewer VARCHAR(50) = 'notifications-deliverydataviewer@aruba.it'
DECLARE @UserName_ConnectivityNotificationUser VARCHAR(50) = 'connectivity-ntfuser@aruba.it'

DECLARE @RoleName_ConnectivityOFNoticeSender VARCHAR(64) = 'ConnectivityOFNoticeSender'
DECLARE @RoleName_NotificationsDeliveryDataViewer VARCHAR(64) = 'NotificationsDeliveryDataViewer'
DECLARE @RoleName_ConnectivityNotificationUser VARCHAR(50) = 'NotificationsUser'

DECLARE @PermissionDescription_ConnectivityOFDeliveryNoticeSending VARCHAR(64) = 'ConnectivityOFDeliveryNoticeSending'
DECLARE @PermissionDescription_NotificationsDeliveryDataViewerPermission VARCHAR(64) = 'NotificationsDeliveryDataViewerPermission'

-------------------------------------------------------------------------------------
--------------------------- Insert Users --------------------------------------------
-------------------------------------------------------------------------------------

DECLARE @Operator VARCHAR(64) = 'system'
DECLARE @CurrentDate DATETIME = GETDATE()

DECLARE @UserID_ConnectivityOFGateway INT

EXEC [AddUser]	@UserName_ConnectivityOFGateway,	1,	1,	1,	@CurrentDate,	@Operator,	@CurrentDate,	@Operator,	0,	@UserID_ConnectivityOFGateway OUTPUT
EXEC [ArubaCommSys].[dbo].[AddUser]	@UserID_ConnectivityOFGateway,		@UserName_ConnectivityOFGateway,	1,	1,	1,	@CurrentDate,	@Operator,	@CurrentDate,	@Operator,	0

DECLARE @UserID_NotificationsDeliveryDataViewer INT

EXEC [AddUser]	@UserName_NotificationsDeliveryDataViewer,	1,	1,	1,	@CurrentDate,	@Operator,	@CurrentDate,	@Operator,	0,	@UserID_NotificationsDeliveryDataViewer OUTPUT
EXEC [ArubaCommSys].[dbo].[AddUser]	@UserID_NotificationsDeliveryDataViewer,		@UserName_NotificationsDeliveryDataViewer,	1,	1,	1,	@CurrentDate,	@Operator,	@CurrentDate,	@Operator,	0

DECLARE @UserID_ConnectivityNotificationUser INT

EXEC [AddUser]	@UserName_ConnectivityNotificationUser,	1,	1,	1,	@CurrentDate,	@Operator,	@CurrentDate,	@Operator,	0,	@UserID_ConnectivityNotificationUser OUTPUT
EXEC [ArubaCommSys].[dbo].[AddUser]	@UserID_ConnectivityNotificationUser,		@UserName_ConnectivityNotificationUser,	1,	1,	1,	@CurrentDate,	@Operator,	@CurrentDate,	@Operator,	0

-------------------------------------------------------------------------------------
--------------------------- Insert Roles --------------------------------------------
-------------------------------------------------------------------------------------

DECLARE @RoleID_ConnectivityOFNoticeSender INT

EXEC [AddRole]	@RoleName_ConnectivityOFNoticeSender,	0,	@RoleID_ConnectivityOFNoticeSender OUTPUT

DECLARE @RoleID_NotificationsDeliveryDataViewer INT

EXEC [AddRole]	@RoleName_NotificationsDeliveryDataViewer,	0,	@RoleID_NotificationsDeliveryDataViewer OUTPUT

-------------------------------------------------------------------------------------
------------------------- Insert Users Roles ----------------------------------------
-------------------------------------------------------------------------------------

EXEC [AddUserRole]	@UserName_ConnectivityOFGateway,	@RoleName_ConnectivityOFNoticeSender

EXEC [AddUserRole]	@UserName_NotificationsDeliveryDataViewer,	@RoleName_NotificationsDeliveryDataViewer

EXEC [AddUserRole]	@UserName_ConnectivityNotificationUser,	@RoleName_ConnectivityNotificationUser

-------------------------------------------------------------------------------------
----------------------- Insert Permissions ------------------------------------------
-------------------------------------------------------------------------------------

EXEC [AddRolePermission]	@PermissionDescription_ConnectivityOFDeliveryNoticeSending,     @RoleID_ConnectivityOFNoticeSender

EXEC [AddRolePermission]	@PermissionDescription_NotificationsDeliveryDataViewerPermission,	@RoleID_NotificationsDeliveryDataViewer

COMMIT