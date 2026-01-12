SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetNotificationType')
	DROP PROCEDURE [dbo].[USP_Notifications_GetNotificationType]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetNotificationType]
	@NotificationTypeID INT
AS
BEGIN

	IF NOT EXISTS(SELECT * FROM NotificationTypes WHERE NotificationTypeID = @NotificationTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TYPE|Notification type does not exist.', 16, 1);
		RETURN;
	END

	SELECT [NotificationTypeID], [NotificationTypeCode], [Description], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy]
	  FROM [NotificationTypes]
	 WHERE [NotificationTypeID] = @NotificationTypeID

END
GO

COMMIT TRAN
GO
