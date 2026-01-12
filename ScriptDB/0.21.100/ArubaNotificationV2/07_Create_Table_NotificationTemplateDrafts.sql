SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NotificationTemplateDrafts]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[NotificationTemplateDrafts](
		[NotificationTemplateDraftID] [int] IDENTITY(1,1) NOT NULL,
		[NotificationID] [int] NOT NULL,
		[LanguageID] [int] NOT NULL,
		[ChannelID] [int] NOT NULL,
		[FormatID] [int] NOT NULL,
		[TemplateTitle] [nvarchar](1000) NULL,
		[TemplateContent] [nvarchar](max) NOT NULL,
		[CreatedOnUtc] [datetime] NOT NULL,
		[CreatedBy] [nvarchar](50) NOT NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [nvarchar](50) NULL,
		[StatusID] [int] NOT NULL,
		[Note] [nvarchar](250) NULL,
		[UsedParameters] [varchar](max) NULL,
		[UsedResources] [varchar](max) NULL,
		[Attachments] [nvarchar](max) NULL,
		[PostponedToUtc] [datetime] NULL,
	 CONSTRAINT [PK_NotificationTemplateDrafts] PRIMARY KEY CLUSTERED ([NotificationTemplateDraftID] ASC)
	 	  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY]
	) ON [PRIMARY]


	ALTER TABLE [dbo].[NotificationTemplateDrafts]  WITH CHECK ADD  CONSTRAINT [FK_NotificationTemplateDrafts_Notifications] FOREIGN KEY([NotificationID])
	REFERENCES [dbo].[Notifications] ([NotificationID])
	ALTER TABLE [dbo].[NotificationTemplateDrafts] CHECK CONSTRAINT [FK_NotificationTemplateDrafts_Notifications]


	ALTER TABLE [dbo].[NotificationTemplateDrafts]  WITH CHECK ADD  CONSTRAINT [FK_NotificationTemplateDrafts_Languages] FOREIGN KEY([LanguageID])
	REFERENCES [dbo].[Languages] ([LanguageID])
	ALTER TABLE [dbo].[NotificationTemplateDrafts] CHECK CONSTRAINT [FK_NotificationTemplateDrafts_Languages]


	ALTER TABLE [dbo].[NotificationTemplateDrafts]  WITH CHECK ADD  CONSTRAINT [FK_NotificationTemplateDrafts_DeliveryChannels] FOREIGN KEY([ChannelID])
	REFERENCES [dbo].[DeliveryChannels] ([ChannelID])
	ALTER TABLE [dbo].[NotificationTemplateDrafts] CHECK CONSTRAINT [FK_NotificationTemplateDrafts_DeliveryChannels]
	

	ALTER TABLE [dbo].[NotificationTemplateDrafts]  WITH CHECK ADD  CONSTRAINT [FK_NotificationTemplateDrafts_TemplateFormats] FOREIGN KEY([FormatID])
	REFERENCES [dbo].[TemplateFormats] ([FormatID])
	ALTER TABLE [dbo].[NotificationTemplateDrafts] CHECK CONSTRAINT [FK_NotificationTemplateDrafts_TemplateFormats]
	

	ALTER TABLE [dbo].[NotificationTemplateDrafts]  WITH CHECK ADD  CONSTRAINT [FK_NotificationTemplateDrafts_DraftStatuses] FOREIGN KEY([StatusID])
	REFERENCES [dbo].[DraftStatuses] ([StatusID])
	ALTER TABLE [dbo].[NotificationTemplateDrafts] CHECK CONSTRAINT [FK_NotificationTemplateDrafts_DraftStatuses]

END
GO

COMMIT
GO
