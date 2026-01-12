SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'NotificationTemplates'
	AND COLUMN_NAME = 'StatusID')
BEGIN

	ALTER TABLE [dbo].[NotificationTemplates] ADD 
		[StatusID] [INT] NOT NULL DEFAULT 1, -- 1 = Active
		[Note] NVARCHAR(250) NULL


	ALTER TABLE [dbo].[NotificationTemplates] WITH CHECK ADD CONSTRAINT [FK_NotificationTemplates_TemplateStatuses]
	FOREIGN KEY ([StatusID]) REFERENCES [dbo].[TemplateStatuses] ([StatusID])
	ALTER TABLE [dbo].[NotificationTemplates] CHECK CONSTRAINT [FK_NotificationTemplates_TemplateStatuses]

END
GO


COMMIT
GO
