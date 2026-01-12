SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PutNotificationTemplateDraft')
	DROP PROCEDURE [dbo].[USP_Notifications_PutNotificationTemplateDraft]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PutNotificationTemplateDraft]
	@NotificationTemplateDraftID INT,
	@NotificationID INT,
	@LanguageID INT,
	@ChannelID INT,
	@FormatID INT,
	@TemplateTitle NVARCHAR(1000),
	@TemplateContent NVARCHAR(MAX),
	@StatusID INT,
	@UsedParameters NVARCHAR(MAX),
	@UsedResources VARCHAR(MAX),
	@UsedSnippets NVARCHAR(MAX),
	@MasterTemplateID INT = NULL,
	@Attachments NVARCHAR(MAX),
	@Note NVARCHAR(250),

	@UserName NVARCHAR(50),
	@CheckScope BIT = 0
AS
BEGIN
	

	IF NOT EXISTS(SELECT TOP 1 1 FROM [NotificationTemplateDrafts] WHERE [NotificationTemplateDraftID] = @NotificationTemplateDraftID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE_DRAFT|Notification Template Draft does not exist.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT TOP 1 1 FROM [Notifications] WHERE [NotificationID] = @NotificationID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION|Notification does not exist.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT TOP 1 1 FROM [Languages] WHERE [LanguageID] = @LanguageID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_LANGUAGE|Language does not exist.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT TOP 1 1 FROM [DeliveryChannels] WHERE [ChannelID] = @ChannelID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_DELIVERY_CHANNEL|Delivery Channel does not exist.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT TOP 1 1 FROM [TemplateFormats] WHERE [FormatID] = @FormatID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_TEMPLATE_FORMAT|Template Format does not exist.', 16, 1);
		RETURN;
	END

	IF (@MasterTemplateID IS NOT NULL AND NOT EXISTS (SELECT TOP 1 1 FROM [MasterTemplates] WHERE [MasterTemplateID] = @MasterTemplateID AND [StatusID] != 4 /* Deleted */))
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_MASTER_TEMPLATE|Master Template does not exist.', 16, 1);
		RETURN;
	END


	IF(@CheckScope = 1)
	BEGIN
		DECLARE @CurrentServiceTypeID INT, @ServiceTypeID INT, @RC INT

		/* Validate Permissions on current ServiceType */
		SELECT @CurrentServiceTypeID = n.[ServiceTypeID] FROM [Notifications] n
		INNER JOIN NotificationTemplateDrafts d ON d.[NotificationID] = n.[NotificationID]
		WHERE d.[NotificationTemplateDraftID] = @NotificationTemplateDraftID

		EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @CurrentServiceTypeID;
		IF(@RC=0) RETURN;


		/* Validate Permissions on new ServiceType */
		SELECT @ServiceTypeID = [ServiceTypeID] FROM [Notifications] WHERE [NotificationID] = @NotificationID

		IF (@ServiceTypeID != @CurrentServiceTypeID)
		BEGIN
			EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
			IF(@RC=0) RETURN;
		END
	END


	IF (@StatusID != 1 /* Editing */ AND @StatusID != 2 /* ToApprove */)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_TEMPLATE_DRAFT_STATUS_INPUT_NOT_ALLOWED|Notification Template Draft Status in input not allowed.', 16, 1);
		RETURN;
	END

	
	DECLARE @CurrentStatus INT
	SELECT @CurrentStatus = [StatusID] FROM [NotificationTemplateDrafts] WHERE [NotificationTemplateDraftID] = @NotificationTemplateDraftID

	IF (@CurrentStatus = 3 /* Approving */ OR @CurrentStatus = 4 /* Approved */)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_TEMPLATE_DRAFT_STATUS_NOT_ALLOWED|Notification Template Draft Status not allowed.', 16, 1);
		RETURN;
	END


	UPDATE [NotificationTemplateDrafts]
	   SET [NotificationID] = @NotificationID
		  ,[LanguageID] = @LanguageID
		  ,[ChannelID] = @ChannelID
		  ,[FormatID] = @FormatID
		  ,[TemplateTitle] = @TemplateTitle
		  ,[TemplateContent] = @TemplateContent
		  ,[ModifiedOnUtc] = GETUTCDATE()
		  ,[ModifiedBy] = @UserName
		  ,[StatusID] = @StatusID
		  ,[Note] = @Note
		  ,[UsedParameters] = @UsedParameters
		  ,[UsedResources] = @UsedResources
		  ,[Attachments] = @Attachments
		  ,[UsedSnippets] = @UsedSnippets
		  ,[MasterTemplateID] = @MasterTemplateID
	 WHERE [NotificationTemplateDraftID] = @NotificationTemplateDraftID

END
GO

COMMIT TRAN
GO
