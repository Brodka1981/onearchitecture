USE [ArubaNotification]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

	IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NotificationTemplateAttachments]') AND type = N'U')
	BEGIN

	CREATE TABLE [dbo].[NotificationTemplateAttachments](
		[NotificationTemplateAttachmentsID] [int] IDENTITY(1,1) NOT NULL,
		[NotificationID] [int] NOT NULL,
		[LanguageID] [int] NOT NULL,
		[ChannelID] [int] NOT NULL,
		[AttachmentFileName] [nvarchar](1000) NOT NULL,
	 CONSTRAINT [PK_NotificationTemplateAttachments] PRIMARY KEY CLUSTERED 
	(
		[NotificationTemplateAttachmentsID] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

	
	ALTER TABLE [dbo].[NotificationTemplateAttachments]  WITH CHECK ADD  CONSTRAINT [FK_NotificationTemplateAttachments_NotificationTemplate] FOREIGN KEY([NotificationID], [LanguageID], [ChannelID])
	REFERENCES [dbo].[NotificationTemplate] ([NotificationID], [LanguageID], [ChannelID])
	
	ALTER TABLE [dbo].[NotificationTemplateAttachments] CHECK CONSTRAINT [FK_NotificationTemplateAttachments_NotificationTemplate]
	

END
GO