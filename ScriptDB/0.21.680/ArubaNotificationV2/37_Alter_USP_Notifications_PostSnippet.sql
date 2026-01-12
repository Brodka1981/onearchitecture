SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PostSnippet')
	DROP PROCEDURE [dbo].[USP_Notifications_PostSnippet]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PostSnippet]
	@SnippetName VARCHAR(50),
	@Description NVARCHAR(255),
	@Snippet NVARCHAR(MAX),
	@Parameters INT,
	@Note NVARCHAR(250),
	@UserName NVARCHAR(50),
	@UpdatedReleases XML OUTPUT
AS
BEGIN
	
	DECLARE @IsDeleted BIT = NULL,
			@SnippetID INT = NULL


	SELECT @SnippetID = [SnippetID],
		   @IsDeleted = [Deleted]
	  FROM [Snippets]
	 WHERE [SnippetName] = @SnippetName

	IF (@SnippetID IS NOT NULL AND @IsDeleted != 1)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_SNIPPET_ALREADY_EXISTS|Snippet already exists for the same name.', 16, 1);
		RETURN;
	END


	BEGIN TRANSACTION

	BEGIN TRY
		
		IF(@SnippetID IS NOT NULL)
		BEGIN
		
			UPDATE [Snippets]
			   SET [SnippetName] = @SnippetName
				  ,[Description] = @Description
				  ,[Snippet] = @Snippet
				  ,[Parameters] = @Parameters
				  ,[Deleted] = 0
				  ,[Note] = @Note
				  ,[CreatedOnUtc] = GETUTCDATE()
				  ,[CreatedBy] = @UserName
				  ,[ModifiedOnUtc] = NULL
				  ,[ModifiedBy] = NULL
			 WHERE [SnippetID] = @SnippetID
		END
		ELSE
		BEGIN
			
			 INSERT INTO [Snippets]
						([SnippetName]
						,[Description]
						,[Snippet]
						,[Parameters]
						,[Deleted]
						,[Note]
						,[CreatedOnUtc]
						,[CreatedBy]
						,[ModifiedOnUtc]
						,[ModifiedBy])
					VALUES
						(@SnippetName
						,@Description
						,@Snippet
						,@Parameters
						,0
						,@Note
						,GETUTCDATE()
						,@UserName
						,NULL
						,NULL)

			SELECT @SnippetID = SCOPE_IDENTITY()
		END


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
