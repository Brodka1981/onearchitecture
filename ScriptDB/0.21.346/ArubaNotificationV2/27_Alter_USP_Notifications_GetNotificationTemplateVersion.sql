SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetNotificationTemplateVersion')
	DROP PROCEDURE [dbo].[USP_Notifications_GetNotificationTemplateVersion]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetNotificationTemplateVersion]
	@NotificationTemplateHistoryID INT,

	@UserName NVARCHAR(50) = NULL,
	@CheckScope BIT = 0
AS
BEGIN
	
	DECLARE @ServiceTypeID INT
	SELECT @ServiceTypeID = n.[ServiceTypeID]
	FROM [Notifications] n
	INNER JOIN [NotificationTemplateHistory] h ON h.[NotificationID] = n.[NotificationID]
	WHERE h.[NotificationTemplateHistoryID] = @NotificationTemplateHistoryID


	IF (@ServiceTypeID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE_VERSION|Notification Template Version does not exist.', 16, 1);
		RETURN;
	END


	IF(@CheckScope = 1)
	BEGIN
		DECLARE @RC INT
		EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
		IF(@RC=0) RETURN;
	END
	
	SELECT
		 [NotificationTemplateHistoryID]
		,[NotificationID]
		,[LanguageID]
		,[ChannelID]
		,[FormatID]
		,[TemplateTitle]
		,[TemplateContent]
		,[CreatedOnUtc]
		,[CreatedBy]
		,[ModifiedOnUtc]
		,[ModifiedBy]
		,[StatusID]
		,[Note]
		,[Attachments]
		,[MasterTemplateID]
	FROM [NotificationTemplateHistory]
	WHERE
		 [NotificationTemplateHistoryID] = @NotificationTemplateHistoryID

END
GO

COMMIT TRAN
GO
