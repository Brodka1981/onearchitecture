SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NotificationSenders]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[NotificationSenders] (
		[NotificationSenderID] [INT] IDENTITY(1,1) NOT NULL,
		[NotificationID] [INT] NOT NULL,
		[ProviderTypeID] [INT] NOT NULL,
		[Sender] [VARCHAR] (255) NOT NULL,
        [CreatedOnUtc] [DATETIME] NOT NULL,
        [CreatedBy] [NVARCHAR] (50) NOT NULL,
		[ModifiedOnUtc] [DATETIME] NULL,
		[ModifiedBy] [NVARCHAR] (50) NULL,
		CONSTRAINT [PK_NotificationSenders] PRIMARY KEY CLUSTERED ([NotificationSenderID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY],
		CONSTRAINT [UK_NotificationSenders] UNIQUE NONCLUSTERED ([NotificationID] ASC, [ProviderTypeID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]


	ALTER TABLE [dbo].[NotificationSenders] WITH CHECK ADD CONSTRAINT [FK_NotificationSenders_Notifications] FOREIGN KEY ([NotificationID])
	REFERENCES [dbo].[Notifications] ([NotificationID])
	ALTER TABLE [dbo].[NotificationSenders] CHECK CONSTRAINT [FK_NotificationSenders_Notifications]


	ALTER TABLE [dbo].[NotificationSenders] WITH CHECK ADD CONSTRAINT [FK_NotificationSenders_DeliveryProviderTypes] FOREIGN KEY ([ProviderTypeID])
	REFERENCES [dbo].[DeliveryProviderTypes] ([ProviderTypeID])
	ALTER TABLE [dbo].[NotificationSenders] CHECK CONSTRAINT [FK_NotificationSenders_DeliveryProviderTypes]
END
GO

COMMIT
GO