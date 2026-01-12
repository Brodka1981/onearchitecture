SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DeliveryProviderTypes]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[DeliveryProviderTypes](
		[ProviderTypeID] [INT] NOT NULL,
		[ChannelID] [INT] NOT NULL,
		[ProviderName] [VARCHAR] (50) NOT NULL, 
		[CreatedOnUtc] [DATETIME] NOT NULL, 
		[CreatedBy] [NVARCHAR] (50) NOT NULL,
		CONSTRAINT [PK_DeliveryProviderTypes] PRIMARY KEY CLUSTERED ([ProviderTypeID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]


	ALTER TABLE [dbo].[DeliveryProviderTypes] WITH CHECK  ADD CONSTRAINT [FK_DeliveryProviderTypes_DeliveryChannels] FOREIGN KEY ([ChannelID])
	REFERENCES [dbo].[DeliveryChannels] ([ChannelID])
	ALTER TABLE [dbo].[DeliveryProviderTypes]  CHECK CONSTRAINT [FK_DeliveryProviderTypes_DeliveryChannels]


	INSERT INTO [dbo].[DeliveryProviderTypes]([ProviderTypeID], [ChannelID], [ProviderName], [CreatedOnUtc], [CreatedBy])
	VALUES
	(1, 1, 'SMTP', GETUTCDATE(), 'system')

END
GO

COMMIT
GO
