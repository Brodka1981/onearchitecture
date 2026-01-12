SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS(SELECT TOP 1 1 FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'NotificationTemplates'
	AND COLUMN_NAME = 'MasterTemplateID')
BEGIN
	
	ALTER TABLE [dbo].[NotificationTemplates] ADD 
		[MasterTemplateID] [INT] NULL

	ALTER TABLE [dbo].[NotificationTemplates] WITH CHECK ADD CONSTRAINT [FK_NotificationTemplates_MasterTemplates] FOREIGN KEY ([MasterTemplateID])
	REFERENCES [dbo].[MasterTemplates] ([MasterTemplateID])
	ALTER TABLE [dbo].[NotificationTemplates] CHECK CONSTRAINT [FK_NotificationTemplates_MasterTemplates]

END
GO


COMMIT
GO
