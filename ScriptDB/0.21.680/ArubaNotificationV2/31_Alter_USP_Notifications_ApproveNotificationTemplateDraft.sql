SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_ApproveNotificationTemplateDraft')
	DROP PROCEDURE [dbo].[USP_Notifications_ApproveNotificationTemplateDraft]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_ApproveNotificationTemplateDraft]
	@NotificationTemplateDraftID INT,
	@Note VARCHAR(250) = NULL,
	@PostponedApproved BIT = 0,
	@PostponedToUtc DATETIME = NULL,
	@UpdatedReleases XML OUTPUT
AS
BEGIN
	
	DECLARE @NotificationID INT,
			@LanguageID INT,
			@ChannelID INT,
			@UserName NVARCHAR(50),
			@UsedParameters XML,
			@UsedResources VARCHAR(MAX),
			@Attachments XML,
			@MasterTemplateID INT,
			@UsedSnippets XML

	SELECT  @NotificationID = [NotificationID],
		    @LanguageID = [LanguageID],
		    @ChannelID = [ChannelID],
		    @UserName = [ModifiedBy],
		    @UsedParameters = [UsedParameters],
		    @UsedResources = [UsedResources],
		    @Attachments = [Attachments],
			@MasterTemplateID = [MasterTemplateID],
			@UsedSnippets = [UsedSnippets]
	  FROM  [NotificationTemplateDrafts] 
	 WHERE  [NotificationTemplateDraftID] = @NotificationTemplateDraftID


	IF (@MasterTemplateID IS NOT NULL AND NOT EXISTS (SELECT TOP 1 1 FROM [MasterTemplates] WHERE [MasterTemplateID] = @MasterTemplateID AND [StatusID] != 4 /* Deleted */))
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_MASTER_TEMPLATE|Master Template does not exist.', 16, 1);
		RETURN;
	END


	 /* 
	Parsing @UsedParameters 
	(See http://svn.ad.aruba.it/svn/aruba/branches/NotificationsV2_Rev5/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/UsedParametersCollection.cs)
	*/
	DECLARE @usedParams TABLE ([ParameterName] varchar(50), [ParameterTypeID] int);
	INSERT INTO @usedParams ([ParameterName], [ParameterTypeID])
	(SELECT
		UPPER(x.v.value('(ParameterName/text())[1]', 'varchar(50)')) [ParameterName],
			  x.v.value('(ParameterTypeID/text())[1]', 'int') [ParameterTypeID]
	FROM @UsedParameters.nodes('//UsedParametersCollection/Items/UsedParameter') x(v))

	/* Non existing Parameters */
	IF EXISTS (
		SELECT 1 FROM   @usedParams up 
		    LEFT JOIN   [Parameters] p 
				   ON p.[NotificationID] = @NotificationID
				  AND p.[ParameterName] = up.[ParameterName]
				WHERE p.[NotificationID] IS NULL
	)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_INVALID_TEMPLATE_PARAMETERS|Invalid parameters.', 16, 1);
		RETURN;
	END

	/* Section or Array Parameters used like other types 
	   or Child Array Parameters with unmanaged types (different from String, Int or DateTime) */
	IF EXISTS (
		SELECT 1 FROM [Parameters] 
				WHERE [NotificationID] = @NotificationID
				  AND [ParameterName] IN (SELECT [ParameterName] FROM @usedParams WHERE [ParameterTypeID] = 0 /* Different from Section or Array */)
				  AND [ParameterTypeID] != 1 /* String */
				  AND [ParameterTypeID] != 2 /* Int */
				  AND [ParameterTypeID] != 3 /* DateTime */
				  AND [ParameterTypeID] != 4 /* Decimal */
	)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_INVALID_TEMPLATE_PARAMETERS|Invalid parameters.', 16, 1);
		RETURN;
	END

	/* Different Type Parameters used like Section */
	IF EXISTS (
		SELECT 1 FROM [Parameters] 
				WHERE [NotificationID] = @NotificationID
				  AND [ParameterName] IN (SELECT [ParameterName] FROM @usedParams WHERE [ParameterTypeID] = 10 /* Section */)
				  AND [ParameterTypeID] != 10 /* Section */
	)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_INVALID_TEMPLATE_PARAMETERS|Invalid parameters.', 16, 1);
		RETURN;
	END

	/* Different Type Parameters used like Array */
	IF EXISTS (
		SELECT 1 FROM [Parameters] 
				WHERE [NotificationID] = @NotificationID
				  AND [ParameterName] IN (SELECT [ParameterName] FROM @usedParams WHERE [ParameterTypeID] = 11 /* Array */)
				  AND [ParameterTypeID] != 11 /* Array */
	)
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
	

	/* 
	Parsing @UsedSnippets
	(See http://svn.ad.aruba.it/svn/aruba/branches/ESec_Spid_MigrToNtfV2/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/UsedSnippetsCollection.cs)
	*/
	DECLARE @usedSnipt TABLE ([SnippetName] VARCHAR(50), [Parameters] INT);
	INSERT INTO @usedSnipt ([SnippetName], [Parameters])
	(SELECT
		x.v.value('(SnippetName/text())[1]', 'varchar(50)') [SnippetName],
		x.v.value('(Parameters/text())[1]', 'int') [Parameters]
	FROM @UsedSnippets.nodes('//UsedSnippetsCollection/Items/UsedSnippet') x(v))


	/* Snippets validation */
	IF EXISTS(SELECT TOP 1 1 FROM @usedSnipt WHERE [SnippetName] NOT IN (SELECT [SnippetName] FROM [Snippets] WHERE [Deleted] = 0))
	BEGIN
		RAISERROR('VLD_NOTIFICATION_INVALID_SNIPPETS|Invalid Snippets.', 16, 1);
		RETURN;
	END

	IF EXISTS (
		  SELECT   TOP 1 1
			FROM   @usedSnipt u
	  INNER JOIN   [Snippets] s
			  ON s.[SnippetName] = u.[SnippetName]
		   WHERE s.[Deleted] = 0
			 AND s.[Parameters] != u.[Parameters]
	)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_INVALID_SNIPPET_PARAMETERS|One or more Snippets have invalid number of Parameters.', 16, 1);
		RETURN;
	END


	/* Attachments */
	DECLARE @atts TABLE ([Path] NVARCHAR(MAX))
	INSERT INTO @atts ([Path])
	(SELECT
		x.v.value('(Path/text())[1]', 'NVARCHAR(MAX)') [Path]
	FROM @Attachments.nodes('//AttachmentsCollection/Items/Attachment') x(v))




	DECLARE @ServiceTypeCode VARCHAR(50), @NotificationTypeCode VARCHAR(50)
	SELECT    @ServiceTypeCode = s.[ServiceTypeCode]
		  ,   @NotificationTypeCode = nt.[NotificationTypeCode]
	  FROM    [Notifications] n
INNER JOIN    [ServiceTypes] s
		ON  s.[ServiceTypeID] = n.[ServiceTypeID]
INNER JOIN    [NotificationTypes] nt
		ON nt.[NotificationTypeID] = n.[NotificationTypeID]
	 WHERE  n.[NotificationID] = @NotificationID



	BEGIN TRANSACTION

	BEGIN TRY

		IF(@PostponedToUtc IS NOT NULL)
		BEGIN

			/* Postpone Approving */
			UPDATE [NotificationTemplateDrafts]
			   SET [StatusID] = 4 /* Approved */
				  ,[PostponedToUtc] = @PostponedToUtc
				  ,[Note] = @Note
				  ,[ModifiedOnUtc] = GETUTCDATE()
			 WHERE [NotificationTemplateDraftID] = @NotificationTemplateDraftID

		END
		ELSE
		BEGIN

			/* Approve */

			DECLARE @CurrentStatus INT
			SELECT @CurrentStatus = [StatusID] FROM [NotificationTemplates] WHERE [NotificationID] = @NotificationID AND [LanguageID] = @LanguageID AND [ChannelID] = @ChannelID


			IF (@CurrentStatus IS NOT NULL)
			BEGIN
				/* Tamplate exists */
					UPDATE   t
					   SET   t.[FormatID] = d.[FormatID]
		   				   , t.[TemplateTitle] = d.[TemplateTitle]
		   				   , t.[TemplateContent] = d.[TemplateContent]
						   , t.[CreatedBy] = CASE @CurrentStatus WHEN 4 /* Deleted */ THEN d.[ModifiedBy] ELSE t.[CreatedBy] END
						   , t.[CreatedOnUtc] = CASE @CurrentStatus WHEN 4 /* Deleted */ THEN GETUTCDATE() ELSE t.[CreatedOnUtc] END
		   				   , t.[ModifiedBy] = CASE @CurrentStatus WHEN 4 /* Deleted */ THEN NULL ELSE d.[ModifiedBy] END
		   				   , t.[ModifiedOnUtc] = CASE @CurrentStatus WHEN 4 /* Deleted */ THEN NULL ELSE GETUTCDATE() END
						   , t.[Note] = ISNULL(@Note, d.[Note])
						   , t.[StatusID] = CASE @PostponedApproved WHEN 1 THEN 3 /* PostponedApprovedFromDraft */ ELSE 2 /* ApprovedFromDraft */ END
						   , t.[MasterTemplateID] = d.[MasterTemplateID]
					  FROM   [NotificationTemplates] t
				INNER JOIN   [NotificationTemplateDrafts] d
						ON d.[NotificationID] = t.[NotificationID]
					   AND d.[LanguageID] = t.[LanguageID]
					   AND d.[ChannelID] = t.[ChannelID]
					 WHERE d.[NotificationTemplateDraftID] = @NotificationTemplateDraftID

			END
			ELSE
			BEGIN

				INSERT INTO  [NotificationTemplates] (
							 [NotificationID], 
							 [LanguageID], 
							 [ChannelID], 
							 [FormatID], 
							 [TemplateTitle], 
							 [TemplateContent], 
							 [CreatedBy], 
							 [CreatedOnUtc], 
							 [StatusID], 
							 [Note],
							 [MasterTemplateID])
					 SELECT	 
							 [NotificationID], 
							 [LanguageID], 
							 [ChannelID], 
							 [FormatID], 
							 [TemplateTitle], 
							 [TemplateContent], 
							 [ModifiedBy], 
							 GETUTCDATE(), 
							 CASE @PostponedApproved WHEN 1 THEN 3 /* PostponedApprovedFromDraft */ ELSE 2 /* ApprovedFromDraft */ END, 
							 ISNULL(@Note, [Note]), /* When WF Scheduled postponed approve Note is null, must use previous saved Note */
							 [MasterTemplateID]
					   FROM  [NotificationTemplateDrafts]
					  WHERE  [NotificationTemplateDraftID] = @NotificationTemplateDraftID
			END

			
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
			INSERT INTO [UsedParameters] ([NotificationID], [LanguageID], [ChannelID], [ParameterName], [ParameterTypeID])
				SELECT DISTINCT @NotificationID, @LanguageID, @ChannelID, [ParameterName], [ParameterTypeID] FROM @usedParams

			DELETE [UsedResources] WHERE [NotificationID] = @NotificationID AND [LanguageID] = @LanguageID AND [ChannelID] = @ChannelID
			INSERT INTO [UsedResources] ([NotificationID], [LanguageID], [ChannelID], [ResourceName])
				SELECT DISTINCT @NotificationID, @LanguageID, @ChannelID, [ResName] FROM @usedRes

			DELETE [UsedSnippets] WHERE [NotificationID] = @NotificationID AND [LanguageID] = @LanguageID AND [ChannelID] = @ChannelID
			INSERT INTO [UsedSnippets] ([NotificationID], [LanguageID], [ChannelID], [SnippetName], [Parameters])
				SELECT DISTINCT @NotificationID, @LanguageID, @ChannelID, [SnippetName], [Parameters] FROM @usedSnipt


			/* Insert record in History */
			EXEC [dbo].[USP_Notifications_InsertNotificationTemplateHistory] @NotificationID, @LanguageID, @ChannelID;


			/* Remove From Draft */
			DELETE [NotificationTemplateDrafts] WHERE [NotificationTemplateDraftID] = @NotificationTemplateDraftID

		END


		/* Update Active Releases to Developing Status */
		SELECT @UpdatedReleases = [dbo].[FN_Notifications_GetActiveReleasesXML](@ServiceTypeCode,@NotificationTypeCode);
		EXEC [dbo].[USP_Notifications_SetDevelopingReleases] @UserName, @UpdatedReleases OUTPUT;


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
