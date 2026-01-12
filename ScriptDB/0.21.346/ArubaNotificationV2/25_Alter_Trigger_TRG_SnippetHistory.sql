SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF OBJECT_ID ('[dbo].[TRG_SnippetHistory]', 'TR') IS NOT NULL
    DROP TRIGGER [dbo].[TRG_SnippetHistory];
GO

CREATE TRIGGER [dbo].[TRG_SnippetHistory] 
	ON [dbo].[Snippets]
AFTER INSERT, UPDATE
AS
	SET NOCOUNT ON
	INSERT INTO [dbo].[SnippetHistory]
		([SnippetID]
		,[SnippetName]
		,[Description]
		,[Snippet]
		,[Parameters]
		,[Deleted]
		,[Note]
		,[CreatedOnUtc]
		,[CreatedBy]
		,[ModifiedOnUtc]
		,[ModifiedBy])
	SELECT
		 [SnippetID]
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
	FROM inserted
GO

COMMIT
GO
