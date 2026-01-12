SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS(SELECT TOP 1 1 FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'NotificationTemplateDrafts'
	AND COLUMN_NAME = 'MasterTemplateID')
BEGIN
	
	ALTER TABLE [dbo].[NotificationTemplateDrafts] ADD 
		[MasterTemplateID] [INT] NULL,
		[UsedSnippets] [VARCHAR](MAX) NULL

	ALTER TABLE [dbo].[NotificationTemplateDrafts] WITH CHECK ADD CONSTRAINT [FK_NotificationTemplateDrafts_MasterTemplates] FOREIGN KEY ([MasterTemplateID])
	REFERENCES [dbo].[MasterTemplates] ([MasterTemplateID])
	ALTER TABLE [dbo].[NotificationTemplateDrafts] CHECK CONSTRAINT [FK_NotificationTemplateDrafts_MasterTemplates]

END
GO


COMMIT
GO
