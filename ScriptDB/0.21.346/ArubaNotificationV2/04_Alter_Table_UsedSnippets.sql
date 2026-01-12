SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS(SELECT TOP 1 1 FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'UsedSnippets'
	AND COLUMN_NAME = 'Parameters')
BEGIN
	
	ALTER TABLE [dbo].[UsedSnippets] ADD 
		[Parameters] [int] NOT NULL CONSTRAINT [DF_UsedSnippets_Parameters] DEFAULT 0

	ALTER TABLE [dbo].[UsedSnippets] DROP CONSTRAINT [DF_UsedSnippets_Parameters]

END
GO


COMMIT
GO
