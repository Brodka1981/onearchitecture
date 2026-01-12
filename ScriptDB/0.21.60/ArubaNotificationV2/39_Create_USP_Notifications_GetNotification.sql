SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetNotification')
	DROP PROCEDURE [dbo].[USP_Notifications_GetNotification]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetNotification]
	@NotificationID INT,
	@UserName NVARCHAR(50) = NULL,
	@CheckScope BIT = 0
AS
BEGIN
	
	DECLARE @Allowed BIT = 0
	DECLARE @ServiceTypeID INT = NULL
	SELECT @ServiceTypeID = ServiceTypeID FROM [Notifications] WHERE [NotificationID] = @NotificationID

	IF(@ServiceTypeID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION|Notification does not exist.', 16, 1);
		RETURN;
	END

	IF EXISTS(SELECT * FROM [ServiceTypeUsers] WHERE [Username] = @Username AND [ServiceTypeID] = @ServiceTypeID)
	BEGIN
		SET @Allowed = 1
	END

	IF(@CheckScope = 1 AND @Allowed = 0)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NOT_ALLOWED_SERVICETYPE|Service type not allowed for current user.', 16, 1)
		RETURN 0;
	END

	SELECT
		[NotificationID],
		[ServiceTypeID],
		[NotificationTypeID],
		[Description],
		[Priority],
		[MaxRetries],
		[Sender],
		[CreatedOnUtc],
		[CreatedBy],
		[ModifiedOnUtc],
		[ModifiedBy],
		@Allowed As [Allowed]
	FROM [Notifications]
	WHERE 	
		[NotificationID] = @NotificationID

END
GO

COMMIT TRAN
GO
