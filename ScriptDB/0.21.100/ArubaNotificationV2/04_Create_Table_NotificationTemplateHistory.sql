SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NotificationTemplateHistory]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[NotificationTemplateHistory](
		[NotificationTemplateHistoryID] [INT] IDENTITY(1,1) NOT NULL,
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
		[Attachments] [nvarchar](max) NULL,
	 CONSTRAINT [PK_NotificationTemplateHistory] PRIMARY KEY CLUSTERED ([NotificationTemplateHistoryID] ASC)
	 	  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY]
	) ON [PRIMARY]


	ALTER TABLE [dbo].[NotificationTemplateHistory]  WITH CHECK ADD  CONSTRAINT [FK_NotificationTemplateHistory_Notifications] FOREIGN KEY([NotificationID])
	REFERENCES [dbo].[Notifications] ([NotificationID])
	ALTER TABLE [dbo].[NotificationTemplateHistory] CHECK CONSTRAINT [FK_NotificationTemplateHistory_Notifications]


	ALTER TABLE [dbo].[NotificationTemplateHistory]  WITH CHECK ADD  CONSTRAINT [FK_NotificationTemplateHistory_Languages] FOREIGN KEY([LanguageID])
	REFERENCES [dbo].[Languages] ([LanguageID])
	ALTER TABLE [dbo].[NotificationTemplateHistory] CHECK CONSTRAINT [FK_NotificationTemplateHistory_Languages]


	ALTER TABLE [dbo].[NotificationTemplateHistory]  WITH CHECK ADD  CONSTRAINT [FK_NotificationTemplateHistory_DeliveryChannels] FOREIGN KEY([ChannelID])
	REFERENCES [dbo].[DeliveryChannels] ([ChannelID])
	ALTER TABLE [dbo].[NotificationTemplateHistory] CHECK CONSTRAINT [FK_NotificationTemplateHistory_DeliveryChannels]
	

	ALTER TABLE [dbo].[NotificationTemplateHistory]  WITH CHECK ADD  CONSTRAINT [FK_NotificationTemplateHistory_TemplateFormats] FOREIGN KEY([FormatID])
	REFERENCES [dbo].[TemplateFormats] ([FormatID])
	ALTER TABLE [dbo].[NotificationTemplateHistory] CHECK CONSTRAINT [FK_NotificationTemplateHistory_TemplateFormats]
	

	ALTER TABLE [dbo].[NotificationTemplateHistory]  WITH CHECK ADD  CONSTRAINT [FK_NotificationTemplateHistory_TemplateStatuses] FOREIGN KEY([StatusID])
	REFERENCES [dbo].[TemplateStatuses] ([StatusID])
	ALTER TABLE [dbo].[NotificationTemplateHistory] CHECK CONSTRAINT [FK_NotificationTemplateHistory_TemplateStatuses]



	/* Pre Populate data Templates creation */
	INSERT INTO [NotificationTemplateHistory] (
		[NotificationID],
		[LanguageID],
		[ChannelID],
		[FormatID],
		[TemplateTitle],
		[TemplateContent],
		[CreatedOnUtc],
		[CreatedBy],
		[ModifiedOnUtc],
		[ModifiedBy],
		[StatusID],
		[Note],
		[Attachments])
	SELECT
		[NotificationID],
		[LanguageID],
		[ChannelID],
		[FormatID],
		[TemplateTitle],
		[TemplateContent],
		[CreatedOnUtc],
		[CreatedBy],
		NULL, --[ModifiedOnUtc],
		NULL, --[ModifiedBy],
		[StatusID],
		[Note],
		--NULL --[Attachments]
		/*
		Get Attachments XML for AttachmentsCollection object
		(See http://svn.ad.aruba.it/svn/aruba/branches/Notifications_Rev1/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/AttachmentsCollection.cs)
		*/
		(
			SELECT TOP 1 (
				SELECT [AttachmentPath] [Path]
				FROM [NotificationTemplateAttachments]
				WHERE [NotificationID] = t.[NotificationID] AND [LanguageID] = t.[LanguageID] AND [ChannelID] = t.[ChannelID]
				FOR XML PATH('Attachment'), TYPE
			) FOR XML PATH('Items'), ROOT('AttachmentsCollection')
		)
	FROM [NotificationTemplates] t

END
GO

COMMIT
GO
