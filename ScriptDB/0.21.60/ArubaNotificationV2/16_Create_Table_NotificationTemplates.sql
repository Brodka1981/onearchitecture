SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NotificationTemplates]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[NotificationTemplates] (
		[NotificationID] [INT] NOT NULL,
		[LanguageID] [INT] NOT NULL,
		[ChannelID] [INT] NOT NULL,
		[FormatID] [INT] NOT NULL,
		[TemplateTitle] [NVARCHAR](1000) NULL,
		[TemplateContent] [NVARCHAR](max) NOT NULL,
		[CreatedOnUtc] [DATETIME] NOT NULL,
		[CreatedBy] [NVARCHAR](50) NOT NULL,
		[ModifiedOnUtc] [DATETIME] NULL,
		[ModifiedBy] [NVARCHAR](50) NULL,
		CONSTRAINT [PK_NotificationTemplates] PRIMARY KEY CLUSTERED ([NotificationID] ASC, [LanguageID] ASC, [ChannelID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]


		ALTER TABLE [dbo].[NotificationTemplates] WITH CHECK ADD CONSTRAINT [FK_NotificationTemplates_Notifications] FOREIGN KEY ([NotificationID])
		REFERENCES [dbo].[Notifications] ([NotificationID])
		ALTER TABLE [dbo].[NotificationTemplates] CHECK CONSTRAINT [FK_NotificationTemplates_Notifications] 


		ALTER TABLE [dbo].[NotificationTemplates] WITH CHECK ADD CONSTRAINT [FK_NotificationTemplates_Languages] FOREIGN KEY ([LanguageID])
		REFERENCES [dbo].[Languages] ([LanguageID])
		ALTER TABLE [dbo].[NotificationTemplates] CHECK CONSTRAINT [FK_NotificationTemplates_Languages]


		ALTER TABLE [dbo].[NotificationTemplates] WITH CHECK ADD CONSTRAINT [FK_NotificationTemplates_DeliveryChannels] FOREIGN KEY ([ChannelID])
		REFERENCES [dbo].[DeliveryChannels] ([ChannelID])
		ALTER TABLE [dbo].[NotificationTemplates] CHECK CONSTRAINT [FK_NotificationTemplates_DeliveryChannels] 


		ALTER TABLE [dbo].[NotificationTemplates] WITH CHECK ADD CONSTRAINT [FK_NotificationTemplates_TemplateFormats] FOREIGN KEY ([FormatID])
		REFERENCES [dbo].[TemplateFormats] ([FormatID])
		ALTER TABLE [dbo].[NotificationTemplates] CHECK CONSTRAINT [FK_NotificationTemplates_TemplateFormats] 
END
GO

COMMIT
GO
