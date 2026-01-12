SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS(SELECT TOP 1 1 FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'SnippetHistory'
	AND COLUMN_NAME = 'Parameters')
BEGIN
	
	ALTER TABLE [dbo].[SnippetHistory] ADD 
		[Parameters] [int] NOT NULL CONSTRAINT [DF_SnippetHistory_Parameters] DEFAULT 0

	ALTER TABLE [dbo].[SnippetHistory] DROP CONSTRAINT [DF_SnippetHistory_Parameters]

END
GO


COMMIT
GO
