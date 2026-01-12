SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PostNotificationTemplate')
	DROP PROCEDURE [dbo].[USP_Notifications_PostNotificationTemplate]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PostNotificationTemplate]
	@NotificationID INT,
	@LanguageID INT,
	@ChannelID INT,
	@FormatID INT,
	@TemplateTitle NVARCHAR(1000),
	@TemplateContent NVARCHAR(MAX),
	@UsedParameters VARCHAR(MAX), -- 'Par1|Par2|...'
	@UsedResources VARCHAR(MAX), -- 'Res1|Res2|...'
	@Attachments XML,
	@UserName NVARCHAR(50),
	@CheckScope BIT = 0
AS
BEGIN
	

	IF NOT EXISTS(SELECT * FROM Notifications WHERE NotificationID = @NotificationID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION|Notification does not exist.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT * FROM Languages WHERE LanguageID = @LanguageID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_LANGUAGE|Language does not exist.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT * FROM DeliveryChannels WHERE ChannelID = @ChannelID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_DELIVERY_CHANNEL|Delivery Channel does not exist.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT * FROM TemplateFormats WHERE FormatID = @FormatID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_TEMPLATE_FORMAT|Template Format does not exist.', 16, 1);
		RETURN;
	END


	IF(@CheckScope = 1)
	BEGIN
		DECLARE @ServiceTypeID INT
		SELECT @ServiceTypeID = ServiceTypeID FROM [Notifications] WHERE [NotificationID] = @NotificationID
		DECLARE @RC INT
		EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
		IF(@RC=0) RETURN;
	END


	/* Parameters validation */
	DECLARE @usedParams TABLE (ParamName varchar(50));
	DECLARE @paramTemp TABLE (
		NotificationID int NULL,
		IsMandatory bit NULL,
		ParamName varchar(50) NULL
	);

	INSERT INTO @usedParams SELECT ID FROM fnSplitter(@UsedParameters, '|')

	INSERT INTO @paramTemp(NotificationID, IsMandatory, ParamName)
	 SELECT NotificationID, IsMandatory, ParameterName
	   FROM [Parameters] p FULL OUTER JOIN @usedParams cp
				ON (p.ParameterName = cp.ParamName) 
      WHERE p.NotificationID = @NotificationId OR p.NotificationID IS NULL

	IF EXISTS(SELECT * FROM @paramTemp WHERE NotificationID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_INVALID_TEMPLATE_PARAMETERS|Invalid parameters.', 16, 1);
		RETURN;
	END


	/* Resources validation */
	DECLARE @usedRes TABLE (ResName varchar(50));
	INSERT INTO @usedRes SELECT ID FROM fnSplitter(@UsedResources, '|')

	IF EXISTS(SELECT * FROM @usedRes WHERE [ResName] NOT IN (SELECT [ResourceName] FROM [Resources]))
	BEGIN
		RAISERROR('VLD_NOTIFICATION_INVALID_TEMPLATE_RESOURCES|Invalid resources.', 16, 1);
		RETURN;
	END


	DECLARE @atts TABLE ([Path] NVARCHAR(MAX))
	INSERT INTO @atts ([Path])
	(SELECT
		x.v.value('(Path/text())[1]', 'NVARCHAR(MAX)') [Path]
	FROM @Attachments.nodes('//AttachmentsCollection/Items/Attachment') x(v))



	BEGIN TRANSACTION

	BEGIN TRY
		
		INSERT INTO [NotificationTemplates] ([NotificationID], [LanguageID], [ChannelID], [FormatID], [TemplateTitle], [TemplateContent], [CreatedBy], [CreatedOnUtc])
		VALUES (@NotificationID, @LanguageID, @ChannelID, @FormatID, @TemplateTitle, @TemplateContent, @UserName, GETUTCDATE())

		INSERT INTO [NotificationTemplateAttachments] ([NotificationID], [LanguageID], [ChannelID], [AttachmentPath], [CreatedBy], [CreatedOnUtc]) 
		SELECT @NotificationID, @LanguageID, @ChannelID, [Path], @UserName, GETUTCDATE() FROM @atts


		INSERT INTO [UsedParameters] ([NotificationID], [LanguageID], [ChannelID], [ParameterName])
		SELECT DISTINCT @NotificationID, @LanguageID, @ChannelID, [ParamName] FROM @usedParams


		INSERT INTO [UsedResources] ([NotificationID], [LanguageID], [ChannelID], [ResourceName])
		SELECT DISTINCT @NotificationID, @LanguageID, @ChannelID, [ResName] FROM @usedRes


		COMMIT TRANSACTION

	END TRY
	BEGIN CATCH

		ROLLBACK TRANSACTION

		DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(), @ErrorSeverity = ERROR_SEVERITY(), @ErrorState = ERROR_STATE();
		RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

	END CATCH

END
GO

COMMIT TRAN
GO
