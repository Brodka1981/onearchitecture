SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetSnippetsByName')
	DROP PROCEDURE [dbo].[USP_Notifications_GetSnippetsByName]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetSnippetsByName]
	@SnippetsNames NVARCHAR(MAX)
AS
BEGIN

	SELECT [SnippetID]
		  ,[SnippetName]
		  ,[Snippet]
		  ,[Parameters]
	  FROM [Snippets]
	 WHERE [SnippetName] IN (SELECT [ID] FROM fnSplitter(@SnippetsNames, '|'))
	   AND [Deleted] = 0

END
GO

COMMIT TRAN
GO
