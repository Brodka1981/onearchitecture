SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UsedParameters]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[UsedParameters] (
		[NotificationID] [INT] NOT NULL,
		[LanguageID] [INT] NOT NULL,
		[ChannelID] [INT] NOT NULL,
		[ParameterName] [VARCHAR](50) NOT NULL,
		CONSTRAINT [PK_UsedParameters] PRIMARY KEY CLUSTERED ([NotificationID] ASC, [LanguageID] ASC, [ChannelID] ASC, [ParameterName] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]


	ALTER TABLE [dbo].[UsedParameters] WITH CHECK ADD CONSTRAINT [FK_UsedParameters_NotificationTemplates] FOREIGN KEY ([NotificationID], [LanguageID], [ChannelID])
	REFERENCES [dbo].[NotificationTemplates] ([NotificationID], [LanguageID], [ChannelID])
	ALTER TABLE [dbo].[UsedParameters] CHECK CONSTRAINT [FK_UsedParameters_NotificationTemplates]

END
GO

COMMIT
GO
