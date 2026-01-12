SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PostNotificationType')
	DROP PROCEDURE [dbo].[USP_Notifications_PostNotificationType]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PostNotificationType]
	@NotificationTypeCode VARCHAR(50),
	@Description NVARCHAR(255),
	@UserName NVARCHAR(50),
	@ID INT OUTPUT
AS
BEGIN
	
	IF EXISTS(SELECT * FROM NotificationTypes WHERE NotificationTypeCode = @NotificationTypeCode)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NOTIFICATION_TYPE_CODE_ALREADY_EXISTS|This Notification Type Code already exists.', 16, 1);
		RETURN;
	END

	INSERT INTO [NotificationTypes] ([NotificationTypeCode], [Description], [CreatedBy], [CreatedOnUtc])
		 VALUES (@NotificationTypeCode, @Description, @UserName, GETUTCDATE())

	SELECT @ID = SCOPE_IDENTITY()
END
GO

COMMIT TRAN
GO
