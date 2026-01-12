SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PutNotificationType')
	DROP PROCEDURE [dbo].[USP_Notifications_PutNotificationType]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PutNotificationType]
	@NotificationTypeID INT,
	@NotificationTypeCode VARCHAR(50),
	@Description NVARCHAR(255),
	@UserName NVARCHAR(50)
AS
BEGIN

	IF NOT EXISTS(SELECT * FROM NotificationTypes WHERE NotificationTypeID = @NotificationTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TYPE|Notification type does not exist.', 16, 1);
		RETURN;
	END

	IF EXISTS(SELECT * FROM NotificationTypes WHERE NotificationTypeCode = @NotificationTypeCode AND NotificationTypeID != @NotificationTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NOTIFICATION_TYPE_CODE_ALREADY_EXISTS|This Notification Type Code already exists.', 16, 1);
		RETURN;
	END


	UPDATE   [NotificationTypes]
	   SET   [NotificationTypeCode] = @NotificationTypeCode
		   , [Description] = @Description
		   , [ModifiedBy] = @UserName
		   , [ModifiedOnUtc] = GETUTCDATE()
	 WHERE   [NotificationTypeID] = @NotificationTypeID

END
GO

COMMIT TRAN
GO
