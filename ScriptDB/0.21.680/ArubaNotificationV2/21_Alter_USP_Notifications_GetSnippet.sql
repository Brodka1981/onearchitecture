SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetSnippet')
	DROP PROCEDURE [dbo].[USP_Notifications_GetSnippet]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetSnippet]
	@SnippetID INT
AS
BEGIN
	
	IF NOT EXISTS(SELECT TOP 1 1 FROM [Snippets] WHERE [SnippetID] = @SnippetID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SNIPPET|Snippet does not exist.', 16, 1);
		RETURN;
	END


	SELECT [SnippetID]
		  ,[SnippetName]
		  ,[Description]
		  ,[Snippet]
		  ,[Parameters]
		  ,[Deleted]
		  ,[Note]
		  ,[CreatedOnUtc]
		  ,[CreatedBy]
		  ,[ModifiedOnUtc]
		  ,[ModifiedBy]
		  ,[dbo].[FN_Notifications_GetSnippetActiveReleasesXML]([SnippetName]) As [ActiveReleases]
	  FROM [Snippets]
	 WHERE [SnippetID] = @SnippetID

END
GO

COMMIT TRAN
GO
