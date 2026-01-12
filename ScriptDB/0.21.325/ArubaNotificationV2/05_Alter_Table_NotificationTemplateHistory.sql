SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS(SELECT TOP 1 1 FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'NotificationTemplateHistory'
	AND COLUMN_NAME = 'MasterTemplateID')
BEGIN
	
	ALTER TABLE [dbo].[NotificationTemplateHistory] ADD 
		[MasterTemplateID] [INT] NULL

	ALTER TABLE [dbo].[NotificationTemplateHistory] WITH CHECK ADD CONSTRAINT [FK_NotificationTemplateHistory_MasterTemplates] FOREIGN KEY ([MasterTemplateID])
	REFERENCES [dbo].[MasterTemplates] ([MasterTemplateID])
	ALTER TABLE [dbo].[NotificationTemplateHistory] CHECK CONSTRAINT [FK_NotificationTemplateHistory_MasterTemplates]

END
GO


COMMIT
GO
