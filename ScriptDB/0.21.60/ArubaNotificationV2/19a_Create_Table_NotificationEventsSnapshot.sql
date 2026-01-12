SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NotificationEventsSnapshot]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[NotificationEventsSnapshot] (
		[NotificationEventID] [INT] NOT NULL,
		[DeliveryDataCount] [INT] NOT NULL,
		[ToDelete] [BIT] NOT NULL,
		CONSTRAINT [PK_DeliveryDataSnapshot] PRIMARY KEY CLUSTERED ([NotificationEventID] ASC) 
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]
END
GO

COMMIT
GO
