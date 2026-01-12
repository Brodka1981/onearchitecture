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
	@ChannelIDs VARCHAR(500),
	@UserName NVARCHAR(50)
AS
BEGIN

	DECLARE @RC INT, 
		@ServiceTypeID INT = NULL, 
		@NotificationTypeID INT = NULL;

	SELECT @ServiceTypeID = [ServiceTypeID] FROM [ServiceTypes] WHERE [ServiceTypeCode] = @ServiceTypeCode
	IF (@ServiceTypeID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END

	/* Cannot use "_COMMON_" ServiceType directly */
	IF(@ServiceTypeID = 0)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_CANNOT_USE_COMMON_SERVICE_TYPE|Cannot use "_COMMON_" Service Type.', 16, 1);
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


	/* Calculate NotificationIDs according to _COMMON_ ServiceType */
	DECLARE @Notifications TABLE ([ServiceTypeID] INT, [NotificationID] INT, [ChannelID] INT)
	INSERT INTO @Notifications ([ServiceTypeID], [NotificationID], [ChannelID])
		(SELECT [ServiceTypeID], [NotificationID], [ChannelID]
		  FROM FN_Notifications_CalculateNotification(@ServiceTypeID, @NotificationTypeID, @ChannelIDs))

	
	SELECT   p.[ParameterName]
			,p.[IsMandatory]
			,p.[ToObfuscate]
			,p.[ParameterTypeID]
			,n.[ServiceTypeID]
			,n.[NotificationID]
			,n.[ChannelID]
	  FROM     [Parameters] p
INNER JOIN     @Notifications n
		ON   n.[NotificationID] = p.[NotificationID]
  ORDER BY   n.[ChannelID]

END
GO

COMMIT TRAN
GO
