SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_DeleteNotificationType')
	DROP PROCEDURE [dbo].[USP_Notifications_DeleteNotificationType]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_DeleteNotificationType]
	@NotificationTypeID INT
AS
BEGIN

	IF NOT EXISTS(SELECT * FROM NotificationTypes WHERE [NotificationTypeID] = @NotificationTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TYPE|Notification Type does not exist.', 16, 1);
		RETURN;
	END

    IF EXISTS(SELECT * FROM [Notifications] WHERE [NotificationTypeID] = @NotificationTypeID)
	BEGIN
         RAISERROR('VLD_NOTIFICATION_CANNOT_DELETE_NOTIFICATION_TYPE_NOTIFICATIONS_EXIST|Cannot delete Notification Type because Notifications still exist.', 16, 1);
         RETURN;
    END

	DELETE [NotificationTypes] WHERE [NotificationTypeID] = @NotificationTypeID

END
GO

COMMIT TRAN
GO
