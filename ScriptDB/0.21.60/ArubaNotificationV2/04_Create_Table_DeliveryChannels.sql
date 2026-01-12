SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DeliveryChannels]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[DeliveryChannels] (
		[ChannelID] [INT] NOT NULL,
		[Name] [VARCHAR](100) NOT NULL,
		CONSTRAINT [PK_DeliveryChannels] PRIMARY KEY CLUSTERED ([ChannelID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY]
	) ON [PRIMARY]


	INSERT INTO [dbo].[DeliveryChannels]([ChannelID], [Name])
	VALUES
	(1, 'Mail'),
	(2, 'Sms')

END
GO

COMMIT
GO