SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetSnippetVersion')
	DROP PROCEDURE [dbo].[USP_Notifications_GetSnippetVersion]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetSnippetVersion]
	@SnippetHistoryID INT
AS
BEGIN

	  SELECT [SnippetHistoryID]
			,[SnippetID]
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
		FROM [SnippetHistory]
	   WHERE [SnippetHistoryID] = @SnippetHistoryID

END
GO

COMMIT TRAN
GO
