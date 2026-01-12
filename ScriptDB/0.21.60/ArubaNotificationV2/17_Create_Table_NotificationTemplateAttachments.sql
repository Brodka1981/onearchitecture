SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NotificationTemplateAttachments]') AND type = N'U')
BEGIN

	CREATE TABLE [dbo].[NotificationTemplateAttachments](
		[AttachmentID] [INT] IDENTITY(1,1) NOT NULL,
		[NotificationID] [INT] NOT NULL,
		[LanguageID] [INT] NOT NULL,
		[ChannelID] [INT] NOT NULL,
		[AttachmentPath] [NVARCHAR](1000) NOT NULL,
		[CreatedOnUtc] [DATETIME] NOT NULL,
		[CreatedBy] [NVARCHAR](50) NOT NULL
		CONSTRAINT [PK_NotificationTemplateAttachments] PRIMARY KEY CLUSTERED ([AttachmentID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]


	ALTER TABLE [dbo].[NotificationTemplateAttachments] WITH CHECK ADD CONSTRAINT [FK_NotificationTemplateAttachments_NotificationTemplates] FOREIGN KEY ([NotificationID], [LanguageID], [ChannelID])
	REFERENCES [dbo].[NotificationTemplates] ([NotificationID], [LanguageID], [ChannelID])
	ALTER TABLE [dbo].[NotificationTemplateAttachments] CHECK CONSTRAINT [FK_NotificationTemplateAttachments_NotificationTemplates]
END
GO

COMMIT
GO
