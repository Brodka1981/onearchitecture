SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_DeleteSnippet')
	DROP PROCEDURE [dbo].[USP_Notifications_DeleteSnippet]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_DeleteSnippet]
	@SnippetID INT,
	@Note NVARCHAR(250),
	@UserName NVARCHAR(50),
	@UpdatedReleases XML OUTPUT
AS
BEGIN
	
	IF NOT EXISTS (SELECT TOP 1 1 FROM [Snippets] WHERE [SnippetID] = @SnippetID AND [Deleted] = 0)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SNIPPET|Snippet does not exist.', 16, 1);
		RETURN;
	END


	DECLARE @SnippetName VARCHAR(50)
	SELECT @SnippetName = [SnippetName] FROM [Snippets] WHERE [SnippetID] = @SnippetID
	

	BEGIN TRANSACTION

	BEGIN TRY

		UPDATE [Snippets]
		   SET [Deleted] = 1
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
