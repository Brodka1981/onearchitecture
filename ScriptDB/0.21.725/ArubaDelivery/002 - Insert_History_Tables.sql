USE [ArubaDelivery]
GO
/****** Script Date: 15/09/2020 16:46:20 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

begin tran


IF NOT EXISTS(SELECT 1 FROM sys.Objects WHERE  Object_id = OBJECT_ID(N'dbo.ServiceExpiryNotificationHistory') AND Type = N'U')
BEGIN
	
	CREATE TABLE [dbo].[ServiceExpiryNotificationHistory] (
		[ServiceExpiryNotificationHistoryID] [int] IDENTITY(1,1) NOT NULL,
		[ProductCode] [nvarchar](50) NOT NULL,
		[ChannelType] [nvarchar](50) NOT NULL,
		[WindowID] [UNIQUEIDENTIFIER] NOT NULL,
		[ExecutionDate] [datetime],
	CONSTRAINT [PK_ServiceExpiryNotificationHistory] PRIMARY KEY CLUSTERED ( [ServiceExpiryNotificationHistoryID] ASC)
	 WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

END 
GO

IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_ServiceExpiryNotificationHistory' AND object_id = OBJECT_ID('dbo.ServiceExpiryNotificationHistory'))
    BEGIN
      CREATE INDEX IX_ServiceExpiryNotificationHistory ON [dbo].[ServiceExpiryNotificationHistory] (ProductCode, ChannelType, WindowID)
    END
GO

IF NOT EXISTS(SELECT 1 FROM sys.Objects WHERE  Object_id = OBJECT_ID(N'dbo.ServiceExpiryNotificationHistoryDetail') AND Type = N'U')
BEGIN

	CREATE TABLE [dbo].[ServiceExpiryNotificationHistoryDetail](
		[ServiceExpiryNotificationHistoryDetailID] [int] IDENTITY(1,1) NOT NULL,
		[ServiceExpiryNotificationHistoryID] [int] NOT NULL,
		[ServiceId] int NOT NULL,
		[ServiceType] int NOT NULL,
		[ExpireDate] [datetime] NOT NULL,
		[SentToNotification] bit NOT NULL default 0,
		[Address] [nvarchar](150) NOT NULL,
	 CONSTRAINT [PK_ServiceExpiryNotificationHistoryDetail] PRIMARY KEY CLUSTERED ( [ServiceExpiryNotificationHistoryDetailID] ASC)
	 WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]
	
	
	ALTER TABLE [dbo].[ServiceExpiryNotificationHistoryDetail] WITH CHECK ADD CONSTRAINT [FK_ServiceExpiryNotificationHistoryDetail_ServiceExpiryNotificationHistoryID] FOREIGN KEY ([ServiceExpiryNotificationHistoryID])
	REFERENCES [dbo].[ServiceExpiryNotificationHistory] ([ServiceExpiryNotificationHistoryID])
	ALTER TABLE [dbo].[ServiceExpiryNotificationHistoryDetail] CHECK CONSTRAINT [FK_ServiceExpiryNotificationHistoryDetail_ServiceExpiryNotificationHistoryID]

END
GO

COMMIT
GO