SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PutNotificationTemplate')
	DROP PROCEDURE [dbo].[USP_Notifications_PutNotificationTemplate]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PutNotificationTemplate]
	@NotificationID INT,
	@LanguageID INT,
	@ChannelID INT,
	@FormatID INT,
	@TemplateTitle NVARCHAR(1000),
	@TemplateContent NVARCHAR(MAX),
	@UsedParameters VARCHAR(MAX), -- 'Par1|Par2|...'
	@UsedResources VARCHAR(MAX), -- 'Res1|Res2|...'
	@Attachments XML,
	@Note NVARCHAR(250),
	@UserName NVARCHAR(50),
	@CheckScope BIT = 0
AS
BEGIN
	
	DECLARE @NotificationTemplateStatusID INT;
	SELECT @NotificationTemplateStatusID = StatusID 
	  FROM NotificationTemplates 
	 WHERE [NotificationID] = @NotificationID AND [LanguageID] = @LanguageID AND [ChannelID] = @ChannelID


	IF (@NotificationTemplateStatusID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE|Notification Template does not exist.', 16, 1);
		RETURN;
	END

	IF (@NotificationTemplateStatusID = 4 /* Deleted */)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_DELETED_NOTIFICATION_TEMPLATE|Cannot edit a deleted notification template.', 16, 1);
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
		ParamName nvarchar(50) NULL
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
		
		UPDATE   [NotificationTemplates]
		   SET   [FormatID] = @FormatID
		   	   , [TemplateTitle] = @TemplateTitle
		   	   , [TemplateContent] = @TemplateContent
		   	   , [ModifiedBy] = @UserName
		   	   , [ModifiedOnUtc] = GETUTCDATE()
			   , [Note] = @Note
			   , [StatusID] = 1 /* Active */
		   WHERE [NotificationID] = @NotificationID 
		   AND   [LanguageID] = @LanguageID 
		   AND   [ChannelID] = @ChannelID


		/* Save Attachments */
		INSERT INTO [NotificationTemplateAttachments] ([NotificationID], [LanguageID], [ChannelID], [AttachmentPath], [CreatedBy], [CreatedOnUtc]) 
		SELECT @NotificationID, @LanguageID, @ChannelID, a.[Path], @UserName, GETUTCDATE() FROM @atts a	   
		WHERE NOT EXISTS(SELECT * FROM NotificationTemplateAttachments 
							WHERE [NotificationID] = @NotificationID 
								AND [LanguageId] = @LanguageID 
								AND [ChannelID] = @ChannelID 
								AND [AttachmentPath] = a.[Path])


		DELETE   [NotificationTemplateAttachments]
		 WHERE   [NotificationID] = @NotificationID 
		   AND   [LanguageId] = @LanguageID 
		   AND   [ChannelID] = @ChannelID 
		   AND   [AttachmentPath] NOT IN (SELECT [Path] AS AttachmentPath FROM @atts)


		
		/* Used Parameters and Resources */
		DELETE [UsedParameters] WHERE [NotificationID] = @NotificationID AND [LanguageID] = @LanguageID AND [ChannelID] = @ChannelID
		INSERT INTO [UsedParameters] ([NotificationID], [LanguageID], [ChannelID], [ParameterName])
		SELECT DISTINCT @NotificationID, @LanguageID, @ChannelID, [ParamName] FROM @usedParams


		DELETE [UsedResources] WHERE [NotificationID] = @NotificationID AND [LanguageID] = @LanguageID AND [ChannelID] = @ChannelID
		INSERT INTO [UsedResources] ([NotificationID], [LanguageID], [ChannelID], [ResourceName])
		SELECT DISTINCT @NotificationID, @LanguageID, @ChannelID, [ResName] FROM @usedRes


		/* Insert record in History */
		EXEC [dbo].[USP_Notifications_InsertNotificationTemplateHistory] @NotificationID, @LanguageID, @ChannelID;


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
