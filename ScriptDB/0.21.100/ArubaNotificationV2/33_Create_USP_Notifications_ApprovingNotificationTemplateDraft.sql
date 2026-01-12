SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_ApprovingNotificationTemplateDraft')
	DROP PROCEDURE [dbo].[USP_Notifications_ApprovingNotificationTemplateDraft]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_ApprovingNotificationTemplateDraft]
	@NotificationTemplateDraftID INT,

	@UserName NVARCHAR(50) = NULL,
	@CheckScope BIT = 0
AS
BEGIN
	
	DECLARE @NotificationID INT, @CurrentStatus INT

	SELECT @NotificationID = [NotificationID], @CurrentStatus = [StatusID]
	  FROM [NotificationTemplateDrafts] 
	 WHERE [NotificationTemplateDraftID] = @NotificationTemplateDraftID


	IF (@NotificationID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE_DRAFT|Notification Template Draft does not exist.', 16, 1);
		RETURN;
	END


	IF(@CheckScope = 1)
	BEGIN
		DECLARE @ServiceTypeID INT
		SELECT @ServiceTypeID = [ServiceTypeID] FROM [Notifications] WHERE [NotificationID] = @NotificationID
		DECLARE @RC INT
		EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
		IF(@RC=0) RETURN;
	END


	IF (@CurrentStatus = 3 /* Approving */)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_TEMPLATE_DRAFT_STATUS_APPROVING|Notification Template Draft in Approving Status.', 16, 1);
		RETURN;
	END

	UPDATE [NotificationTemplateDrafts]
	   SET [StatusID] = 3 /* Approving */
		  ,[ModifiedOnUtc] = GETUTCDATE()
		  ,[ModifiedBy] = @UserName
	 WHERE [NotificationTemplateDraftID] = @NotificationTemplateDraftID


	SELECT d.[NotificationTemplateDraftID]
		  ,d.[NotificationID]
		  ,d.[LanguageID]
		  ,d.[ChannelID]
		  ,d.[FormatID]
		  ,d.[TemplateTitle]
		  ,d.[TemplateContent]
		  ,d.[CreatedOnUtc]
		  ,d.[CreatedBy]
		  ,d.[ModifiedOnUtc]
		  ,d.[ModifiedBy]
		  ,d.[StatusID]
		  ,d.[Note]
		  ,d.[Attachments]
		  ,d.[PostponedToUtc]
	  FROM [NotificationTemplateDrafts] d
	 WHERE d.[NotificationTemplateDraftID] = @NotificationTemplateDraftID

END
GO

COMMIT TRAN
GO
