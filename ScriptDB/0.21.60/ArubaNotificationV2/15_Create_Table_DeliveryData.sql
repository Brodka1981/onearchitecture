SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DeliveryData]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[DeliveryData] (
        [DeliveryDataID] [INT] IDENTITY(1,1) NOT NULL, 
        [NotificationEventID] [INT] NOT NULL, 
        [StatusID] [INT] NOT NULL, 
        [ChannelID] [INT] NOT NULL,
		[FormatID] [INT] NOT NULL,
        [LanguageID] [INT] NOT NULL, 
        [Sender] [VARCHAR] (255) NULL, 
        [Recipient] [VARCHAR] (255) NOT NULL, 
        [TemplatedTitle] [NVARCHAR] (1000) NULL, 
        [TemplatedContent] [NVARCHAR] (MAX) NOT NULL,
		[Attachments] [NVARCHAR] (MAX) NULL,
        [Retries] [INT] NOT NULL,
		[ParentMessageID] [INT] NOT NULL,
        [CreatedOnUtc] [DATETIME] NOT NULL, 
        [CreatedBy] [NVARCHAR] (50) NOT NULL, 
        [ModifiedOnUtc] [DATETIME] NULL, 
        [ModifiedBy] [NVARCHAR] (50) NULL,
		CONSTRAINT [PK_DeliveryData] PRIMARY KEY CLUSTERED ([DeliveryDataID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]


	ALTER TABLE [dbo].[DeliveryData] WITH CHECK ADD CONSTRAINT [FK_DeliveryData_NotificationEvents] FOREIGN KEY ([NotificationEventID])
	REFERENCES [dbo].[NotificationEvents] ([NotificationEventID])
	ALTER TABLE [dbo].[DeliveryData] CHECK CONSTRAINT [FK_DeliveryData_NotificationEvents]


	ALTER TABLE [dbo].[DeliveryData] WITH CHECK ADD CONSTRAINT [FK_DeliveryData_DeliveryStatuses] FOREIGN KEY ([StatusID])
	REFERENCES [dbo].[DeliveryStatuses] ([StatusID])
	ALTER TABLE [dbo].[DeliveryData] CHECK CONSTRAINT [FK_DeliveryData_DeliveryStatuses]


	ALTER TABLE [dbo].[DeliveryData] WITH CHECK ADD CONSTRAINT [FK_DeliveryData_DeliveryChannels] FOREIGN KEY ([ChannelID])
	REFERENCES [dbo].[DeliveryChannels] ([ChannelID])
	ALTER TABLE [dbo].[DeliveryData] CHECK CONSTRAINT [FK_DeliveryData_DeliveryChannels]


	ALTER TABLE [dbo].[DeliveryData] WITH CHECK ADD CONSTRAINT [FK_DeliveryData_TemplateFormats] FOREIGN KEY ([FormatID])
	REFERENCES [dbo].[TemplateFormats] ([FormatID])
	ALTER TABLE [dbo].[DeliveryData] CHECK CONSTRAINT [FK_DeliveryData_TemplateFormats]


	ALTER TABLE [dbo].[DeliveryData] WITH CHECK ADD CONSTRAINT [FK_DeliveryData_Languages] FOREIGN KEY ([LanguageID])
	REFERENCES [dbo].[Languages] ([LanguageID])
	ALTER TABLE [dbo].[DeliveryData] CHECK CONSTRAINT [FK_DeliveryData_Languages]

END
GO

COMMIT
GO
