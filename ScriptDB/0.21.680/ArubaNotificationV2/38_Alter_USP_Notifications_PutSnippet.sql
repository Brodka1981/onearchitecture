SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PutSnippet')
	DROP PROCEDURE [dbo].[USP_Notifications_PutSnippet]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PutSnippet]
	@SnippetID INT,
	@SnippetName VARCHAR(50),
	@Description NVARCHAR(255),
	@Snippet NVARCHAR(MAX),
	@Parameters INT,
	@Note NVARCHAR(250),
	@UserName NVARCHAR(50),
	@UpdatedReleases XML OUTPUT
AS
BEGIN
	
	DECLARE @IsDeleted BIT = NULL
	SELECT @IsDeleted = [Deleted]
	  FROM [Snippets]
	 WHERE [SnippetID] = @SnippetID

	IF (@IsDeleted IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SNIPPET|Snippet does not exist.', 16, 1);
		RETURN;
	END

	IF (@IsDeleted = 1)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_DELETED_SNIPPET|Cannot edit a deleted Snippet.', 16, 1);
		RETURN;
	END

	IF EXISTS (SELECT TOP 1 1 FROM [Snippets] WHERE [SnippetName] = @SnippetName AND [SnippetID] != @SnippetID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_SNIPPET_ALREADY_EXISTS|Snippet already exists for the same name.', 16, 1);
		RETURN;
	END
	

	BEGIN TRANSACTION

	BEGIN TRY

		UPDATE [Snippets]
		   SET [SnippetName] = @SnippetName
			  ,[Description] = @Description
			  ,[Snippet] = @Snippet
			  ,[Parameters] = @Parameters
			  ,[Deleted] = 0
			  ,[Note] = @Note
			  ,[ModifiedOnUtc] = GETUTCDATE()
			  ,[ModifiedBy] = @UserName
		 WHERE [SnippetID] = @SnippetID


		/* Update Active Releases to Developing Status */
		SELECT @UpdatedReleases = [dbo].[FN_Notifications_GetSnippetActiveReleasesXML](@SnippetName);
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
