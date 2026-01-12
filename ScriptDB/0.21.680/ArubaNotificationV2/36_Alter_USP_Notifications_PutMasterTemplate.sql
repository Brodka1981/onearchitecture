SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PutMasterTemplate')
	DROP PROCEDURE [dbo].[USP_Notifications_PutMasterTemplate]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PutMasterTemplate]
	@MasterTemplateID INT,
	@MasterTemplateName VARCHAR(50),
	@Description NVARCHAR(255),
	@TemplateContent NVARCHAR(MAX),
	@Note NVARCHAR(250),
	@UsedResources VARCHAR(MAX), -- 'Res1|Res2|...'
	@UsedSnippets XML,
	@UserName NVARCHAR(50),
	@UpdatedReleases XML OUTPUT
AS
BEGIN
	
	DECLARE @CurrentStatusID INT = NULL
	SELECT @CurrentStatusID = [StatusID]
	  FROM [MasterTemplates] 
	 WHERE [MasterTemplateID] = @MasterTemplateID


	IF (@CurrentStatusID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_MASTER_TEMPLATE|Master Template does not exist.', 16, 1);
		RETURN;
	END

	IF (@CurrentStatusID = 4 /* Deleted */)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_DELETED_MASTER_TEMPLATE|Cannot edit a deleted Master Template.', 16, 1);
		RETURN;
	END

	IF EXISTS (SELECT TOP 1 1 FROM [MasterTemplates] WHERE [MasterTemplateName] = @MasterTemplateName AND [MasterTemplateID] != @MasterTemplateID)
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



	BEGIN TRANSACTION

	BEGIN TRY
		
	   UPDATE [MasterTemplates]
		  SET [MasterTemplateName] = @MasterTemplateName
			 ,[Description] = @Description
			 ,[StatusID] = 1 /* Active */
			 ,[TemplateContent] = @TemplateContent
			 ,[Note] = @Note
			 ,[ModifiedOnUtc] = GETUTCDATE()
			 ,[ModifiedBy] = @UserName
		WHERE [MasterTemplateID] = @MasterTemplateID

		
		/* Used Resources and Snippets */
		DELETE [MasterTemplateUsedResources] WHERE [MasterTemplateID] = @MasterTemplateID
		INSERT INTO [MasterTemplateUsedResources] ([MasterTemplateID], [ResourceName])
			SELECT DISTINCT @MasterTemplateID, [ResName] FROM @usedRes


		DELETE [MasterTemplateUsedSnippets] WHERE [MasterTemplateID] = @MasterTemplateID
		INSERT INTO [MasterTemplateUsedSnippets] ([MasterTemplateID], [SnippetName], [Parameters])
			SELECT DISTINCT @MasterTemplateID, [SnippetName], [Parameters] FROM @usedSnipt


		/* Update Active Releases to Developing Status */
		SELECT @UpdatedReleases = [dbo].[FN_Notifications_GetMasterTemplateActiveReleasesXML](@MasterTemplateID);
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
