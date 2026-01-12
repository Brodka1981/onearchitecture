SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS(SELECT TOP 1 1 FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'MasterTemplateUsedSnippets'
	AND COLUMN_NAME = 'Parameters')
BEGIN
	
	ALTER TABLE [dbo].[MasterTemplateUsedSnippets] ADD 
		[Parameters] [int] NOT NULL CONSTRAINT [DF_MasterTemplateUsedSnippets_Parameters] DEFAULT 0

	ALTER TABLE [dbo].[MasterTemplateUsedSnippets] DROP CONSTRAINT [DF_MasterTemplateUsedSnippets_Parameters]

END
GO


COMMIT
GO
