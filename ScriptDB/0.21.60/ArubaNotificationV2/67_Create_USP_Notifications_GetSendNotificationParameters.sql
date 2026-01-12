SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetSendNotificationParameters')
	DROP PROCEDURE [dbo].[USP_Notifications_GetSendNotificationParameters]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetSendNotificationParameters]
	@ServiceTypeCode VARCHAR(50),
	@NotificationTypeCode VARCHAR(50),
	@UserName NVARCHAR(50)
AS
BEGIN

	DECLARE @RC INT, 
		@ServiceTypeID INT = NULL, 
		@NotificationTypeID INT = NULL,
		@NotificationID INT = NULL;


	SELECT @ServiceTypeID = [ServiceTypeID] FROM [ServiceTypes] WHERE [ServiceTypeCode] = @ServiceTypeCode
	IF (@ServiceTypeID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END


	/* Check Scope */
	EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
	IF(@RC=0) RETURN;


	SELECT @NotificationTypeID = [NotificationTypeID] FROM [NotificationTypes] WHERE [NotificationTypeCode] = @NotificationTypeCode
	IF (@NotificationTypeID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TYPE|Notification type does not exist.', 16, 1);
		RETURN;
	END

	SELECT @NotificationID = [NotificationID] FROM [Notifications] WHERE [ServiceTypeID] = @ServiceTypeID AND [NotificationTypeID] = @NotificationTypeID
	IF (@NotificationID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION|Notification does not exist.', 16, 1);
		RETURN;
	END


	SELECT [ParameterName], [IsMandatory], [ToObfuscate] FROM [Parameters] WHERE [NotificationID] = @NotificationID

END
GO

COMMIT TRAN
GO
