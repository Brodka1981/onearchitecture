USE [ArubaNotification]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DeliverData]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[DeliverData](
	[ID] [uniqueidentifier] NOT NULL,
	[NotificationEventID] [int] NOT NULL,
	[StatusID] [int] NOT NULL,
	[ChannelID] [int] NOT NULL,
	[Recipient] [varchar](254) NOT NULL,
 CONSTRAINT [PK_DeliverData] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

ALTER TABLE [dbo].[DeliverData]  WITH CHECK ADD  CONSTRAINT [FK_DeliverData_DeliveryChannels] FOREIGN KEY([ChannelID])
REFERENCES [dbo].[DeliveryChannels] ([ID])

ALTER TABLE [dbo].[DeliverData] CHECK CONSTRAINT [FK_DeliverData_DeliveryChannels]

ALTER TABLE [dbo].[DeliverData]  WITH CHECK ADD  CONSTRAINT [FK_DeliverData_DeliveryStatus] FOREIGN KEY([StatusID])
REFERENCES [dbo].[DeliveryStatus] ([ID])

ALTER TABLE [dbo].[DeliverData] CHECK CONSTRAINT [FK_DeliverData_DeliveryStatus]

ALTER TABLE [dbo].[DeliverData]  WITH CHECK ADD  CONSTRAINT [FK_DeliverData_NotificationEvent] FOREIGN KEY([NotificationEventID])
REFERENCES [dbo].[NotificationEvent] ([NotificationEventID])

ALTER TABLE [dbo].[DeliverData] CHECK CONSTRAINT [FK_DeliverData_NotificationEvent]

END
GO
