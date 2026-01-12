SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PostNotificationTemplateDraft')
	DROP PROCEDURE [dbo].[USP_Notifications_PostNotificationTemplateDraft]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PostNotificationTemplateDraft]
	@NotificationID INT,
	@LanguageID INT,
	@ChannelID INT,
	@FormatID INT,
	@TemplateTitle NVARCHAR(1000),
	@TemplateContent NVARCHAR(MAX),
	@StatusID INT,
	@UsedParameters VARCHAR(MAX),
	@UsedResources VARCHAR(MAX),
	@Attachments NVARCHAR(MAX),
	@Note NVARCHAR(250),

	@UserName NVARCHAR(50),
	@CheckScope BIT = 0
AS
BEGIN
	

	IF NOT EXISTS(SELECT * FROM [Notifications] WHERE [NotificationID] = @NotificationID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION|Notification does not exist.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT * FROM [Languages] WHERE [LanguageID] = @LanguageID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_LANGUAGE|Language does not exist.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT * FROM [DeliveryChannels] WHERE [ChannelID] = @ChannelID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_DELIVERY_CHANNEL|Delivery Channel does not exist.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT * FROM [TemplateFormats] WHERE [FormatID] = @FormatID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_TEMPLATE_FORMAT|Template Format does not exist.', 16, 1);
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


	IF (@StatusID != 1 /* Editing */ AND @StatusID != 2 /* ToApprove */)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_TEMPLATE_DRAFT_STATUS_INPUT_NOT_ALLOWED|Notification Template Draft Status in input not allowed.', 16, 1);
		RETURN;
	END


	INSERT INTO [NotificationTemplateDrafts]
           ([NotificationID]
           ,[LanguageID]
           ,[ChannelID]
           ,[FormatID]
           ,[TemplateTitle]
           ,[TemplateContent]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[StatusID]
           ,[Note]
           ,[UsedParameters]
           ,[UsedResources]
           ,[Attachments])
     VALUES
           (@NotificationID
           ,@LanguageID
           ,@ChannelID
           ,@FormatID
           ,@TemplateTitle
           ,@TemplateContent
           ,GETUTCDATE()
           ,@UserName
           ,@StatusID
           ,@Note
           ,@UsedParameters
           ,@UsedResources
           ,@Attachments)

END
GO

COMMIT TRAN
GO
