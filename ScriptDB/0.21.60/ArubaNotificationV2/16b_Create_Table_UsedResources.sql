SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UsedResources]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[UsedResources] (
		[NotificationID] [INT] NOT NULL,
		[LanguageID] [INT] NOT NULL,
		[ChannelID] [INT] NOT NULL,
		[ResourceName] [VARCHAR] (50) NOT NULL,
		CONSTRAINT [PK_UsedResources] PRIMARY KEY CLUSTERED ([NotificationID] ASC, [LanguageID] ASC, [ChannelID] ASC, [ResourceName] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]


	ALTER TABLE [dbo].[UsedResources] WITH CHECK ADD CONSTRAINT [FK_UsedResources_NotificationTemplates] FOREIGN KEY ([NotificationID], [LanguageID], [ChannelID])
	REFERENCES [dbo].[NotificationTemplates] ([NotificationID], [LanguageID], [ChannelID])
	ALTER TABLE [dbo].[UsedResources] CHECK CONSTRAINT [FK_UsedResources_NotificationTemplates]

END
GO

COMMIT
GO
