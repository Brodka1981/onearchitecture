SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE [ArubaRegistry]
GO

DECLARE @UserName_GestioneAccessiNotificationUser VARCHAR(50) = 'accessmanage-ntfuser@aruba.it'
DECLARE @UserName_SmsNotificationUser VARCHAR(50) = 'sms-ntfuser@aruba.it'

DECLARE @RoleName_NotificationUser VARCHAR(50) = 'NotificationsUser'


-------------------------------------------------------------------------------------
--------------------------- Insert Users --------------------------------------------
-------------------------------------------------------------------------------------

DECLARE @Operator VARCHAR(64) = 'system'
DECLARE @CurrentDate DATETIME = GETDATE()

DECLARE @UserID_GestioneAccessiNotificationUser INT

EXEC [AddUser]	@UserName_GestioneAccessiNotificationUser,	1,	1,	1,	@CurrentDate,	@Operator,	@CurrentDate,	@Operator,	0,	@UserID_GestioneAccessiNotificationUser OUTPUT
EXEC [ArubaCommSys].[dbo].[AddUser]	@UserID_GestioneAccessiNotificationUser,		@UserName_GestioneAccessiNotificationUser,	1,	1,	1,	@CurrentDate,	@Operator,	@CurrentDate,	@Operator,	0

DECLARE @UserID_SmsNotificationUser INT

EXEC [AddUser]	@UserName_SmsNotificationUser,	1,	1,	1,	@CurrentDate,	@Operator,	@CurrentDate,	@Operator,	0,	@UserID_SmsNotificationUser OUTPUT
EXEC [ArubaCommSys].[dbo].[AddUser]	@UserID_SmsNotificationUser,		@UserName_SmsNotificationUser,	1,	1,	1,	@CurrentDate,	@Operator,	@CurrentDate,	@Operator,	0

-------------------------------------------------------------------------------------
------------------------- Insert Users Roles ----------------------------------------
-------------------------------------------------------------------------------------

EXEC [AddUserRole]	@UserName_GestioneAccessiNotificationUser,	@RoleName_NotificationUser

EXEC [AddUserRole]	@UserName_SmsNotificationUser,	@RoleName_NotificationUser


COMMIT