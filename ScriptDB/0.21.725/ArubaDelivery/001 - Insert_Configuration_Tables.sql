USE [ArubaDelivery]
GO
/****** Script Date: 15/09/2020 11:46:20 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

begin tran


IF NOT EXISTS(SELECT 1 FROM sys.Objects WHERE  Object_id = OBJECT_ID(N'dbo.AvailableLanguage') AND Type = N'U')
BEGIN
	
	CREATE TABLE [dbo].[AvailableLanguage] (
		[LanguageCode] [nvarchar](10) NOT NULL,
		[LanguageName] [nvarchar](100) NOT NULL,
	CONSTRAINT [PK_AvailableLanguage] PRIMARY KEY CLUSTERED ( [LanguageCode] ASC)
	 WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

END 
GO

IF NOT EXISTS(SELECT 1 FROM sys.Objects WHERE  Object_id = OBJECT_ID(N'dbo.ServiceExpiryNotificationConfiguration') AND Type = N'U')
BEGIN

	CREATE TABLE [dbo].[ServiceExpiryNotificationConfiguration](
		[ProductCode] [nvarchar](50) NOT NULL,
		[ProductName] [nvarchar](50) NOT NULL,
		[ProductType] [nvarchar](150) NOT NULL,
		[UserDataSourceType] [nvarchar](150) NOT NULL,
		[UserDataSourceIdentifier] [nvarchar](150) NOT NULL,
		[ServiceDataSourceType] [nvarchar](150) NOT NULL,
		[ServiceDataSourceIdentifier] [nvarchar](150) NOT NULL,
		[DefaultLanguageCode] [nvarchar](10) NOT NULL,
	 CONSTRAINT [PK_ServiceExpiryNotificationConfiguration] PRIMARY KEY CLUSTERED ( [ProductCode] ASC)
	 WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]
	
	
	ALTER TABLE [dbo].[ServiceExpiryNotificationConfiguration] WITH CHECK ADD CONSTRAINT [FK_ServiceExpiryNotificationConfiguration_DefaultLanguageCode] FOREIGN KEY ([DefaultLanguageCode])
	REFERENCES [dbo].[AvailableLanguage] ([LanguageCode])
	ALTER TABLE [dbo].[ServiceExpiryNotificationConfiguration] CHECK CONSTRAINT [FK_ServiceExpiryNotificationConfiguration_DefaultLanguageCode]

END
GO


IF NOT EXISTS(SELECT 1 FROM sys.Objects WHERE  Object_id = OBJECT_ID(N'dbo.ServiceExpiryNotificationChannel') AND Type = N'U')
BEGIN

	CREATE TABLE [dbo].[ServiceExpiryNotificationChannel](
		[ChannelType] [nvarchar](50) NOT NULL,
		[ProductCode] [nvarchar](50) NOT NULL,
		[AN2CompanyId] [nvarchar](150) NOT NULL,
		[AN2ServiceType] [nvarchar](150) NOT NULL,
		[AN2NotificationTypeSingle] [nvarchar](150) NOT NULL,
		[AN2NotificationTypeMultiple] [nvarchar](150),
		[SendOnWeekDays] [nvarchar](150) NOT NULL,
		[SendBetweenHours] [nvarchar](50) NOT NULL,
		[IsEnabled] [bit] NOT NULL,
	 CONSTRAINT [PK_ServiceExpiryNotificationChannel] PRIMARY KEY CLUSTERED 
	 ( 
		[ChannelType] ASC,
		[ProductCode] ASC
	 )
	 WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]
	
	
	ALTER TABLE [dbo].[ServiceExpiryNotificationChannel] WITH CHECK ADD CONSTRAINT [FK_ServiceExpiryNotificationChannel_ProductCode] FOREIGN KEY ([ProductCode])
	REFERENCES [dbo].[ServiceExpiryNotificationConfiguration] ([ProductCode])
	ALTER TABLE [dbo].[ServiceExpiryNotificationChannel] CHECK CONSTRAINT [FK_ServiceExpiryNotificationChannel_ProductCode]

END
GO

IF NOT EXISTS(SELECT 1 FROM sys.Objects WHERE  Object_id = OBJECT_ID(N'dbo.ServiceExpiryNotificationWindow') AND Type = N'U')
BEGIN

	CREATE TABLE [dbo].[ServiceExpiryNotificationWindow](
		[ChannelType] [nvarchar](50) NOT NULL,
		[ProductCode] [nvarchar](50) NOT NULL,
		[WindowID] [UNIQUEIDENTIFIER] NOT NULL,
		[Threshold] [int] NOT NULL,
		[Duration] [int],
	 CONSTRAINT [PK_ServiceExpiryNotificationWindow] PRIMARY KEY CLUSTERED 
	 ( 
		[ChannelType] ASC,
		[ProductCode] ASC,
		[WindowID] ASC
	 )
	 WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]
	
	
	ALTER TABLE [dbo].[ServiceExpiryNotificationWindow] WITH CHECK ADD CONSTRAINT [FK_ServiceExpiryNotificationWindow_ChannelType_ProductCode] FOREIGN KEY ([ChannelType], [ProductCode])
	REFERENCES [dbo].[ServiceExpiryNotificationChannel] ([ChannelType], [ProductCode])
	ALTER TABLE [dbo].[ServiceExpiryNotificationWindow] CHECK CONSTRAINT [FK_ServiceExpiryNotificationWindow_ChannelType_ProductCode]
END
GO


IF NOT EXISTS(SELECT 1 FROM sys.Objects WHERE  Object_id = OBJECT_ID(N'dbo.ServiceExpiryNotificationChannelRecipient') AND Type = N'U')
BEGIN

	CREATE TABLE [dbo].[ServiceExpiryNotificationChannelRecipient](
		[ChannelType] [nvarchar](50) NOT NULL,
		[ProductCode] [nvarchar](50) NOT NULL,
		[RecipientCode] [nvarchar](150) NOT NULL,
		[Index] [int] NOT NULL,
	 CONSTRAINT [PK_ServiceExpiryNotificationChannelRecipient] PRIMARY KEY CLUSTERED 
	 ( 
		[ChannelType] ASC,
		[ProductCode] ASC,
		[RecipientCode] ASC
	 )
	 WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]
	
	
	ALTER TABLE [dbo].[ServiceExpiryNotificationChannelRecipient] WITH CHECK ADD CONSTRAINT [FK_ServiceExpiryNotificationChannelRecipient_ChannelType_ProductCode] FOREIGN KEY ([ChannelType], [ProductCode])
	REFERENCES [dbo].[ServiceExpiryNotificationChannel] ([ChannelType], [ProductCode])
	ALTER TABLE [dbo].[ServiceExpiryNotificationChannelRecipient] CHECK CONSTRAINT [FK_ServiceExpiryNotificationChannelRecipient_ChannelType_ProductCode]
END
GO

COMMIT
GO