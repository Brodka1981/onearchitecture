USE [ArubaNotification]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NotificationTemplate]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[NotificationTemplate](
	[NotificationID] [int] NOT NULL,
	[LanguageID] [int] NOT NULL,
	[ChannelID] [int] NOT NULL,
	[TemplateContent] [varchar](4000) NOT NULL,
	[TemplateTitle] [varchar](1000) NOT NULL,
	[MailFormat] [varchar](16) NOT NULL,
 CONSTRAINT [PK_NotificationTemplate] PRIMARY KEY CLUSTERED 
(
	[NotificationID] ASC,
	[LanguageID] ASC,
	[ChannelID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

ALTER TABLE [dbo].[NotificationTemplate]  WITH CHECK ADD  CONSTRAINT [FK_NotificationTemplate_Notification] FOREIGN KEY([NotificationID])
REFERENCES [dbo].[Notification] ([NotificationID])

ALTER TABLE [dbo].[NotificationTemplate] CHECK CONSTRAINT [FK_NotificationTemplate_Notification]

END
GO
