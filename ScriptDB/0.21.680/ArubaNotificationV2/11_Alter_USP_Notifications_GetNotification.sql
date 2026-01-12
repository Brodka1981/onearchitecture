SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetNotification')
	DROP PROCEDURE [dbo].[USP_Notifications_GetNotification]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetNotification]
	@NotificationID INT = NULL,
	@ServiceTypeCode VARCHAR(50) = NULL,
	@NotificationTypeCode VARCHAR(50) = NULL,
	@UserName NVARCHAR(50) = NULL,
	@CheckScope BIT = 0
AS
BEGIN
	
	DECLARE @Allowed BIT = 0
	DECLARE @ServiceTypeID INT = NULL

	IF (@NotificationID IS NOT NULL)
	BEGIN
		SELECT @ServiceTypeID = [ServiceTypeID] FROM [Notifications] WHERE [NotificationID] = @NotificationID
	END
	ELSE
	BEGIN
		SELECT    @NotificationID = n.[NotificationID]
			  ,   @ServiceTypeID = n.[ServiceTypeID]
		  FROM    [Notifications] n
	INNER JOIN    [ServiceTypes] st
			ON st.[ServiceTypeID] = n.[ServiceTypeID]
	INNER JOIN    [NotificationTypes] nt
			ON nt.[NotificationTypeID] = n.[NotificationTypeID]
		 WHERE st.[ServiceTypeCode] = @ServiceTypeCode
		   AND nt.[NotificationTypeCode] = @NotificationTypeCode
	END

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


	SELECT  n.[NotificationID]
		  , n.[ServiceTypeID]
		  ,st.[ServiceTypeCode]
		  , n.[NotificationTypeID]
		  ,nt.[NotificationTypeCode]
		  , n.[Description]
		  , n.[Priority]
		  , n.[MaxRetries]
		  , n.[CertificationTypeID]
		  ,   [dbo].[FN_Notifications_GetActiveReleasesXML]([st].[ServiceTypeCode], [nt].[NotificationTypeCode]) As [ActiveReleases]
		  , n.[CreatedOnUtc]
		  , n.[CreatedBy]
		  , n.[ModifiedOnUtc]
		  , n.[ModifiedBy]
		  ,   @Allowed As [Allowed]
	  FROM    [Notifications] n
INNER JOIN    [ServiceTypes] st
		ON st.[ServiceTypeID] = n.[ServiceTypeID]
INNER JOIN    [NotificationTypes] nt
		ON nt.[NotificationTypeID] = n.[NotificationTypeID]
	 WHERE  n.[NotificationID] = @NotificationID

END
GO

COMMIT TRAN
GO
