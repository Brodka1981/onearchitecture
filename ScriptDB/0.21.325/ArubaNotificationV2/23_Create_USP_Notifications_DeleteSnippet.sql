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
	@UserName NVARCHAR(50)
AS
BEGIN
	
	IF NOT EXISTS (SELECT TOP 1 1 FROM [Snippets] WHERE [SnippetID] = @SnippetID AND [Deleted] = 0)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SNIPPET|Snippet does not exist.', 16, 1);
		RETURN;
	END
	

	UPDATE [Snippets]
	   SET [Deleted] = 1
		  ,[Note] = @Note
		  ,[ModifiedOnUtc] = GETUTCDATE()
		  ,[ModifiedBy] = @UserName
	 WHERE [SnippetID] = @SnippetID

END
GO

COMMIT TRAN
GO
