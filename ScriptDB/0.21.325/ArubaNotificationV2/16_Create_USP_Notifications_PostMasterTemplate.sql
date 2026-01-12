SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PostMasterTemplate')
	DROP PROCEDURE [dbo].[USP_Notifications_PostMasterTemplate]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PostMasterTemplate]
	@MasterTemplateName VARCHAR(50),
	@Description NVARCHAR(255),
	@TemplateContent NVARCHAR(MAX),
	@Note NVARCHAR(250),
	@UsedResources VARCHAR(MAX), -- 'Res1|Res2|...'
	@UsedSnippets VARCHAR(MAX), -- 'Snippet1|Snippet2|...'
	@UserName NVARCHAR(50)
AS
BEGIN
	
	DECLARE @CurrentStatusID INT = NULL,
			@MasterTemplateID INT = NULL


	SELECT @MasterTemplateID = [MasterTemplateID], 
		   @CurrentStatusID = [StatusID]
	  FROM [MasterTemplates] 
	 WHERE [MasterTemplateName] = @MasterTemplateName

	IF (@CurrentStatusID IS NOT NULL AND @CurrentStatusID != 4 /* Deleted */)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_MASTER_TEMPLATE_ALREADY_EXISTS|Master Template already exists for the same name.', 16, 1);
		RETURN;
	END

	/* Resources validation */
	DECLARE @usedRes TABLE ([ResName] VARCHAR(50));
	INSERT INTO @usedRes SELECT [ID] FROM fnSplitter(@UsedResources, '|')

	IF EXISTS(SELECT TOP 1 1 FROM @usedRes WHERE [ResName] NOT IN (SELECT [ResourceName] FROM [Resources]))
	BEGIN
		RAISERROR('VLD_NOTIFICATION_INVALID_TEMPLATE_RESOURCES|Invalid resources.', 16, 1);
		RETURN;
	END

	/* Snippets validation */
	DECLARE @usedSnipt TABLE ([SniptName] VARCHAR(50));
	INSERT INTO @usedSnipt SELECT [ID] FROM fnSplitter(@UsedSnippets, '|')

	IF EXISTS(SELECT TOP 1 1 FROM @usedSnipt WHERE [SniptName] NOT IN (SELECT [SnippetName] FROM [Snippets] WHERE [Deleted] = 0))
	BEGIN
		RAISERROR('VLD_NOTIFICATION_INVALID_SNIPPETS|Invalid Snippets.', 16, 1);
		RETURN;
	END



	BEGIN TRANSACTION

	BEGIN TRY
		
		IF(@MasterTemplateID IS NOT NULL)
		BEGIN
			
			UPDATE [MasterTemplates]
			   SET [MasterTemplateName] = @MasterTemplateName
				  ,[Description] = @Description
				  ,[StatusID] = 1 /* Active */
				  ,[TemplateContent] = @TemplateContent
				  ,[Note] = @Note
				  ,[CreatedOnUtc] = GETUTCDATE()
				  ,[CreatedBy] = @UserName
				  ,[ModifiedOnUtc] = NULL
				  ,[ModifiedBy] = NULL
			 WHERE [MasterTemplateID] = @MasterTemplateID
		END
		ELSE
		BEGIN
			
			INSERT INTO [MasterTemplates]
					   ([MasterTemplateName]
					   ,[Description]
					   ,[StatusID]
					   ,[TemplateContent]
					   ,[Note]
					   ,[CreatedOnUtc]
					   ,[CreatedBy]
					   ,[ModifiedOnUtc]
					   ,[ModifiedBy])
				 VALUES
					   (@MasterTemplateName
					   ,@Description
					   ,1 /* Active */
					   ,@TemplateContent
					   ,@Note
					   ,GETUTCDATE()
					   ,@UserName
					   ,NULL
					   ,NULL)

			SELECT @MasterTemplateID = SCOPE_IDENTITY()
		END

		
		/* Used Resources and Snippets */
		DELETE [MasterTemplateUsedResources] WHERE [MasterTemplateID] = @MasterTemplateID
		INSERT INTO [MasterTemplateUsedResources] ([MasterTemplateID], [ResourceName])
			SELECT DISTINCT @MasterTemplateID, [ResName] FROM @usedRes


		DELETE [MasterTemplateUsedSnippets] WHERE [MasterTemplateID] = @MasterTemplateID
		INSERT INTO [MasterTemplateUsedSnippets] ([MasterTemplateID], [SnippetName])
			SELECT DISTINCT @MasterTemplateID, [SniptName] FROM @usedSnipt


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
