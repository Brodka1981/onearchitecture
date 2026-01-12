SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotification]

GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

/*
************* Create Notification *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Notification]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[Notification](
	[NotificationID] [int] IDENTITY(1,1) NOT NULL,
	[Description] [nvarchar](max) NOT NULL,
	[CompanyID] [int] NULL,
	[BrandID] [int] NOT NULL,
	[NotificationTypeID] [int] NOT NULL,
	[ProductFamilyID] [int] NULL,
	[ProductID] [int] NULL,
	[CreatedOnUtc] [datetime] NULL,
	[CreatedBy] [varchar](64) NULL,
	[ModifiedOnUtc] [datetime] NULL,
	[ModifiedBy] [varchar](64) NULL,
	[ServiceTypeID] [int] NULL,
 CONSTRAINT [PK_Notification] PRIMARY KEY CLUSTERED 
(
	[NotificationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

END
GO

/*
************* Create NotificationEvent *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NotificationEvent]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[NotificationEvent](
	[NotificationEventID] [int] IDENTITY(1,1) NOT NULL,
	[NotificationID] [int] NOT NULL,
	[CompanyID] [int] NULL,
	[CustomerID] [int] NOT NULL,
	[NotifiedOnUtc] [datetime] NOT NULL,
	[IsRead] [bit] NOT NULL,
	[IsExpired] [bit] NOT NULL,
	[OrderID] [int] NULL,
	[ServiceID] [int] NULL,
	[ReadOnUtc] [datetime] NULL,
	[CreatedOnUtc] [datetime] NULL,
	[CreatedBy] [varchar](64) NULL,
	[ModifiedOnUtc] [datetime] NULL,
	[ModifiedBy] [varchar](64) NULL,
 CONSTRAINT [PK_NotificationEvent] PRIMARY KEY CLUSTERED 
(
	[NotificationEventID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO

/*
************* Create NotificationEventParameters *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NotificationEventParameters]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[NotificationEventParameters](
	[NotificationEventID] [int] NOT NULL,
	[NotificationID] [int] NOT NULL,
	[ParameterName] [nvarchar](50) NOT NULL,
	[ParameterValue] [nvarchar](50) NOT NULL,
	[CreatedOnUtc] [datetime] NULL,
	[CreatedBy] [varchar](64) NULL,
	[ModifiedOnUtc] [datetime] NULL,
	[ModifiedBy] [varchar](64) NULL,
 CONSTRAINT [PK_NotificationEventParameters] PRIMARY KEY CLUSTERED 
(
	[NotificationEventID] ASC,
	[NotificationID] ASC,
	[ParameterName] ASC,
	[ParameterValue] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO

/*
************* Create NotificationTypes *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NotificationTypes]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[NotificationTypes](
	[NotificationTypeID] [int] NOT NULL,
	[NotificationTypeDescription] [nvarchar](max) NOT NULL,
 CONSTRAINT [PK_NotificationTypes] PRIMARY KEY CLUSTERED 
(
	[NotificationTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

END
GO

/*
************* Create Parameters *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Parameters]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[Parameters](
	[NotificationID] [int] NOT NULL,
	[ParameterName] [nvarchar](50) NOT NULL,
	[ParameterTypeID] [int] NOT NULL,
	[IsMandatory] [bit] NOT NULL,
	[CreatedOnUtc] [datetime] NULL,
	[CreatedBy] [varchar](64) NULL,
	[ModifiedOnUtc] [datetime] NULL,
	[ModifiedBy] [varchar](64) NULL,
 CONSTRAINT [PK_Parameters] PRIMARY KEY CLUSTERED 
(
	[NotificationID] ASC,
	[ParameterName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO

/*
************* Create ParameterTypes *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ParameterTypes]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[ParameterTypes](
	[ParameterTypeID] [int] NOT NULL,
	[Description] [nvarchar](max) NOT NULL,
	[CreatedOnUtc] [datetime] NULL,
	[CreatedBy] [varchar](64) NULL,
	[ModifiedOnUtc] [datetime] NULL,
	[ModifiedBy] [varchar](64) NULL,
 CONSTRAINT [PK_ParameterTypes] PRIMARY KEY CLUSTERED 
(
	[ParameterTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

END
GO

/*
************* Create ServiceTypes *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ServiceTypes]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[ServiceTypes](
	[ServiceTypeID] [int] NOT NULL,
	[ServiceTypeName] [nvarchar](50) NOT NULL,
	[CreatedOnUtc] [datetime] NULL,
	[CreatedBy] [varchar](64) NULL,
	[ModifiedOnUtc] [datetime] NULL,
	[ModifiedBy] [varchar](64) NULL,
 CONSTRAINT [PK_SERV_ServiceTypes] PRIMARY KEY CLUSTERED 
(
	[ServiceTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO

COMMIT
GO

BEGIN TRANSACTION

USE [ArubaNotification]

/*
************* FK Notification *************
*/
IF NOT EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_Notification_NotificationTypes')
BEGIN
	ALTER TABLE [dbo].[Notification]  WITH CHECK ADD  CONSTRAINT [FK_Notification_NotificationTypes] FOREIGN KEY([NotificationTypeID])
	REFERENCES [dbo].[NotificationTypes] ([NotificationTypeID])


	ALTER TABLE [dbo].[Notification] CHECK CONSTRAINT [FK_Notification_NotificationTypes]
END 
GO


/*
************* FK NotificationEvent *************
*/
IF NOT EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_NotificationEvent_Notification')
BEGIN
	ALTER TABLE [dbo].[NotificationEvent]  WITH CHECK ADD  CONSTRAINT [FK_NotificationEvent_Notification] FOREIGN KEY([NotificationID])
	REFERENCES [dbo].[Notification] ([NotificationID])


	ALTER TABLE [dbo].[NotificationEvent] CHECK CONSTRAINT [FK_NotificationEvent_Notification]
END 
GO


/*
************* FK NotificationEventParameters *************
*/
IF NOT EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_NotificationEventParameters_NotificationEvent')
BEGIN
	ALTER TABLE [dbo].[NotificationEventParameters]  WITH CHECK ADD  CONSTRAINT [FK_NotificationEventParameters_NotificationEvent] FOREIGN KEY([NotificationEventID])
	REFERENCES [dbo].[NotificationEvent] ([NotificationEventID])


	ALTER TABLE [dbo].[NotificationEventParameters] CHECK CONSTRAINT [FK_NotificationEventParameters_NotificationEvent]
END 
GO

IF NOT EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_NotificationEventParameters_Parameters')
BEGIN
	ALTER TABLE [dbo].[NotificationEventParameters]  WITH CHECK ADD  CONSTRAINT [FK_NotificationEventParameters_Parameters] FOREIGN KEY([NotificationID], [ParameterName])
	REFERENCES [dbo].[Parameters] ([NotificationID], [ParameterName])


	ALTER TABLE [dbo].[NotificationEventParameters] CHECK CONSTRAINT [FK_NotificationEventParameters_Parameters]
END 
GO


/*
************* FK Parameters *************
*/
IF NOT EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_Parameters_Notification')
BEGIN
	ALTER TABLE [dbo].[Parameters]  WITH CHECK ADD  CONSTRAINT [FK_Parameters_Notification] FOREIGN KEY([NotificationID])
	REFERENCES [dbo].[Notification] ([NotificationID])


	ALTER TABLE [dbo].[Parameters] CHECK CONSTRAINT [FK_Parameters_Notification]
END 
GO

IF NOT EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_Parameters_ParameterTypes')
BEGIN
	ALTER TABLE [dbo].[Parameters]  WITH CHECK ADD  CONSTRAINT [FK_Parameters_ParameterTypes] FOREIGN KEY([ParameterTypeID])
	REFERENCES [dbo].[ParameterTypes] ([ParameterTypeID])


	ALTER TABLE [dbo].[Parameters] CHECK CONSTRAINT [FK_Parameters_ParameterTypes]
END
GO


COMMIT

GO

USE [ArubaNotification]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Languages]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[Languages](
	[LanguageID] [int] NOT NULL,
	[IsoCode] [varchar](8) NOT NULL,
	[Name] [varchar](64) NOT NULL,
 CONSTRAINT [PK_SYST_Languages] PRIMARY KEY CLUSTERED 
(
	[LanguageID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_SYST_Languages] UNIQUE NONCLUSTERED 
(
	[IsoCode] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO


USE [ArubaNotification]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DeliveryStatus]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[DeliveryStatus](
	[ID] [int] NOT NULL,
	[Name] [varchar](100) NOT NULL,
 CONSTRAINT [PK_DeliveryStatus] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]


END
GO


USE [ArubaNotification]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DeliveryChannels]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[DeliveryChannels](
	[ID] [int] NOT NULL,
	[Name] [varchar](100) NOT NULL,
 CONSTRAINT [PK_NotificationChannels] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]


END
GO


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


USE [ArubaNotification]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NotificationTemplate]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[NotificationTemplate](
	[NotificationID] [int] NOT NULL,
	[LanguageID] [int] NOT NULL,
	[ChannelID] [int] NOT NULL,
	[TemplateContent] [varchar](4000) NOT NULL,
	[TemplateTitle] [varchar](1000) NOT NULL,
	[MailFormat] [varchar](16) NOT NULL,
 CONSTRAINT [PK_NotificationTemplate] PRIMARY KEY CLUSTERED 
(
	[NotificationID] ASC,
	[LanguageID] ASC,
	[ChannelID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

ALTER TABLE [dbo].[NotificationTemplate]  WITH CHECK ADD  CONSTRAINT [FK_NotificationTemplate_Notification] FOREIGN KEY([NotificationID])
REFERENCES [dbo].[Notification] ([NotificationID])

ALTER TABLE [dbo].[NotificationTemplate] CHECK CONSTRAINT [FK_NotificationTemplate_Notification]

END
GO



IF NOT EXISTS (SELECT * FROM [dbo].[ServiceTypes] WHERE ServiceTypeID = 1)
BEGIN
	INSERT [dbo].[ServiceTypes] ([ServiceTypeID], [ServiceTypeName], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy]) 
	VALUES (1, N'Dedicated Servers', CAST(0x0000A35500B55D6B AS DateTime), N'system', NULL, NULL)
END

IF NOT EXISTS (SELECT * FROM [dbo].[ServiceTypes] WHERE ServiceTypeID = 2)
BEGIN
	INSERT [dbo].[ServiceTypes] ([ServiceTypeID], [ServiceTypeName], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy]) 
	VALUES (2, N'VPS Servers', CAST(0x0000A35500B55D6B AS DateTime), N'system', NULL, NULL)
END

IF NOT EXISTS (SELECT * FROM [dbo].[ServiceTypes] WHERE ServiceTypeID = 3)
BEGIN
	INSERT [dbo].[ServiceTypes] ([ServiceTypeID], [ServiceTypeName], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy]) 
	VALUES (3, N'Housing', CAST(0x0000A35500B55D6B AS DateTime), N'system', NULL, NULL)
END

IF NOT EXISTS (SELECT * FROM [dbo].[ServiceTypes] WHERE ServiceTypeID = 12)
BEGIN
	INSERT [dbo].[ServiceTypes] ([ServiceTypeID], [ServiceTypeName], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy]) 
	VALUES (12, N'First ServiceTypeName', CAST(0x0000A35500B55D6B AS DateTime), N'system', NULL, NULL)
END

IF NOT EXISTS (SELECT * FROM [dbo].[ServiceTypes] WHERE ServiceTypeID = 22)
BEGIN
	INSERT [dbo].[ServiceTypes] ([ServiceTypeID], [ServiceTypeName], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy]) 
	VALUES (22, N'Second ServiceTypeName', CAST(0x0000A35500B55D6B AS DateTime), N'system', NULL, NULL)
END




USE [ArubaNotification]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 1, 'it', 'Italian'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 1)
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 2, 'en'	, 'English'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 2)
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 3, 'es'	, 'Spanish'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 3)
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 4, 'de'	, 'German'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 4)
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 5, 'fr'	, 'French'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 5)
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 6, 'cs'	, 'Czech'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 6)
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 7, 'pl'	, 'Polish'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 7)
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 8, 'hu'	, 'Hungarian'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 8)
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 9, 'sk'	, 'Slovak'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 9)
GO

SET ANSI_PADDING OFF
GO




USE [ArubaNotification]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

INSERT INTO [ArubaNotification].[dbo].[DeliveryStatus] ([ID],[Name])
select 1, 'Queued' 
where not exists 
(select 1 from [ArubaNotification].[dbo].[DeliveryStatus] where [ArubaNotification].[dbo].[DeliveryStatus].[ID] = 1)
GO

INSERT INTO [ArubaNotification].[dbo].[DeliveryStatus] ([ID],[Name])
select 2, 'Delivering' 
where not exists 
(select 1 from [ArubaNotification].[dbo].[DeliveryStatus] where [ArubaNotification].[dbo].[DeliveryStatus].[ID] = 2)
GO

INSERT INTO [ArubaNotification].[dbo].[DeliveryStatus] ([ID],[Name])
select 3, 'Delivered' 
where not exists 
(select 1 from [ArubaNotification].[dbo].[DeliveryStatus] where [ArubaNotification].[dbo].[DeliveryStatus].[ID] = 3)
GO

INSERT INTO [ArubaNotification].[dbo].[DeliveryStatus] ([ID],[Name])
select 4, 'Failed' 
where not exists 
(select 1 from [ArubaNotification].[dbo].[DeliveryStatus] where [ArubaNotification].[dbo].[DeliveryStatus].[ID] = 4)
GO

SET ANSI_PADDING OFF
GO




USE [ArubaNotification]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

INSERT INTO [ArubaNotification].[dbo].[DeliveryChannels] ([ID],[Name])
select 1, 'Mail' 
where not exists 
(select 1 from [ArubaNotification].[dbo].[DeliveryChannels] where [ArubaNotification].[dbo].[DeliveryChannels].[ID] = 1)
GO

INSERT INTO [ArubaNotification].[dbo].[DeliveryChannels] ([ID],[Name])
select 2, 'Sms' 
where not exists 
(select 1 from [ArubaNotification].[dbo].[DeliveryChannels] where [ArubaNotification].[dbo].[DeliveryChannels].[ID] = 2)
GO
SET ANSI_PADDING OFF
GO




SET XACT_ABORT ON
BEGIN TRANSACTION

	USE [ArubaNotification]

	GO

	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_string int
	DECLARE @insertedParameterTypeID_int int
	DECLARE @insertedParameterTypeID_datetime int
	DECLARE @svcTypeID int
	DECLARE @serviceTypeID int
	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
	
-- insert into [ParameterTypes]
	IF NOT EXISTS (SELECT * FROM [dbo].[ParameterTypes] WHERE Description = N'string')
	BEGIN
		INSERT INTO [dbo].[ParameterTypes] VALUES (1, N'string', GETDATE(), @modifiedBy, null, null)
	END
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')
	
	IF NOT EXISTS (SELECT * FROM [dbo].[ParameterTypes] WHERE Description = N'int')
	BEGIN
		INSERT INTO [dbo].[ParameterTypes] VALUES (2, N'int', GETDATE(), @modifiedBy, null, null)
	END
	SET @insertedParameterTypeID_int = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'int')
	
	IF NOT EXISTS (SELECT * FROM [dbo].[ParameterTypes] WHERE Description = N'datetime')
	BEGIN
		INSERT INTO [dbo].[ParameterTypes] VALUES (3, N'datetime', GETDATE(), @modifiedBy, null, null)
	END
	SET @insertedParameterTypeID_datetime = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'datetime')
	
-- insert into [NotificationTypes]	- Customer Registration	
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Customer Registration')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (10, N'Customer Registration')
	END	
		
-- insert into [Notification] - Customer Registration
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 10 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Customer Registration', 4, 1, 10, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 10 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
-- insert into [Parameters] for Customer Registration
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CUSTOMERNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CUSTOMERNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'USERNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'USERNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PASSWORDRESETTOKEN')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'PASSWORDRESETTOKEN', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

-- insert into [NotificationTemplate] for Customer Registration
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle],[TemplateContent])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID, 'PlainText','Dati di registrazione a Websolutions.it', 'Gentile @CUSTOMERNAME@,
Grazie per esserti registrato a Websolutions.it.
 
Di seguito i tuoi dati di accesso.
 
Username: @USERNAME@
Password: segui questo link per impostarla -http://onecart.websolutions.it/StartArea/websolutions/Change-Password/it?token=@PASSWORDRESETTOKEN@&username=@USERNAME@
 
Grazie e cordiali saluti.
- Il team Websolutions.it
')
	END	
	

-- insert into [NotificationTypes] - Password Reset	
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Password Reset')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (11, N'Password Reset')
	END	
	
-- insert into [Notification] - Password Reset
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 11 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Password Reset', 4, 1, 11, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 11 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
-- insert into [Parameters] for Password Reset
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CUSTOMERNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CUSTOMERNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'USERNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'USERNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PASSWORDRESETTOKEN')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'PASSWORDRESETTOKEN', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
-- insert into [NotificationTemplate] for Password Reset
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle],[TemplateContent])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,'PlainText', 'Reimpostazione password Websolutions.it', 'Gentile @CUSTOMERNAME@,
   
Username: @USERNAME@
Password: segui questo link per impostarla -http://onecart.websolutions.it/StartArea/websolutions/Change-Password/it?token=@PASSWORDRESETTOKEN@&username=@USERNAME@
 
Grazie e cordiali saluti.
- Il team Websolutions.it
')
	END	
	
-- insert into [NotificationTypes] - Username Remind
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Username Remind')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (12, N'Username Remind')
	END
	
-- insert into [Notification] - Username Remind
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 12 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Username Remind', 4, 1, 12, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 12 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
-- insert into [Parameters] for Username Remind
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CUSTOMERNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CUSTOMERNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'USERNAMELIST')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'USERNAMELIST', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
-- insert into [NotificationTemplate] for Username Remind
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle],[TemplateContent])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID, 'PlainText','Username di accesso a Websolutions.it', 'Gentile @CUSTOMERNAME@,
 
Di seguito la lista degli username associati ai tuoi dati anagrafici.
 
@USERNAMELIST@
 
Grazie e cordiali saluti.
- Il team Websolutions.it
')
	END	
	
-- insert into [NotificationTypes]	- Order Registration	
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Order Registration')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (13, N'Order Registration')
	END	
		
-- insert into [Notification] - Order Registration
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 13 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Order Registration', 4, 1, 13, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 13 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
-- insert into [Parameters] for Order Registration
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CUSTOMERNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CUSTOMERNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERID', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERDATE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERDATE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
		IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERAMOUNT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERAMOUNT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

-- insert into [NotificationTemplate] for Order Registration
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle],[TemplateContent])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,'PlainText','Dati ordine Websolutions.it', 'Gentile @CUSTOMERNAME@,
Grazie per avere effettuato un ordine a Websolutions.it.
 
Di seguito i tuoi dati dell'' ordine.
 
ORDER ID: @ORDERID@
ORDER DATE: @ORDERDATE@
ORDER AMOUNT: @ORDERAMOUNT@
 
Grazie e cordiali saluti.
- Il team Websolutions.it
')
	END	
	

-- insert into [NotificationTypes] - Dedicated Servers
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Service Expiration')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (1, N'Service Expiration')
	END	
	
-- insert into [Notification] - Dedicated Servers
	SET @svcTypeID = (SELECT ServiceTypeID FROM [dbo].[ServiceTypes] WHERE ServiceTypeName = N'Dedicated Servers')
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID],[NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[ServiceTypeID])
		VALUES (N'Dedicated Server Expiration', 1,2, 1, 4, null, GETDATE(), @modifiedBy, @svcTypeID)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	END

-- insert into [Parameters] for Dedicated Servers
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ServerName')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ServerName', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'OrderID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'OrderID', @insertedParameterTypeID_int, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ExpirationDate')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ExpirationDate', @insertedParameterTypeID_datetime, 1, GETDATE(), @modifiedBy, null, null)
	END

-- insert into [Notification] - VPS
	SET @svcTypeID = (SELECT ServiceTypeID FROM [dbo].[ServiceTypes] WHERE ServiceTypeName = N'VPS Servers')
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID],[NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[ServiceTypeID])
		VALUES (N'VPS Expiration', 1,2, 1, 4, null, GETDATE(), @modifiedBy, @svcTypeID)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	END

-- insert into [Parameters] for VPS
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ServerName')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ServerName', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'OrderID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'OrderID', @insertedParameterTypeID_int, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ExpirationDate')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ExpirationDate', @insertedParameterTypeID_datetime, 1, GETDATE(), @modifiedBy, null, null)
	END
	
-- insert into [Notification] - Housing
	SET @svcTypeID = (SELECT ServiceTypeID FROM [dbo].[ServiceTypes] WHERE ServiceTypeName = N'Housing')
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID],[NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[ServiceTypeID])
		VALUES (N'Housing Expiration', 1,2, 1, 4, null, GETDATE(), @modifiedBy, @svcTypeID)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	END
	
-- insert into [Parameters] for Housing
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ServerName')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ServerName', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'OrderID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'OrderID', @insertedParameterTypeID_int, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ExpirationDate')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ExpirationDate', @insertedParameterTypeID_datetime, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND Description = 'Dedicated Server Expiration')
		BEGIN
			SET @serviceTypeID  = (SELECT ServiceTypeID FROM ServiceTypes WHERE ServiceTypeName = 'Dedicated Servers')
		
			UPDATE [dbo].[Notification]
			SET ProductFamilyID = 4, ServiceTypeID = @serviceTypeID 
			WHERE NotificationTypeID = 1 AND Description = 'Dedicated Server Expiration'
		END
	
	IF EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND Description = 'Housing Expiration')
		BEGIN
			SET @serviceTypeID  = (SELECT ServiceTypeID FROM ServiceTypes WHERE ServiceTypeName = 'Housing')
			
			UPDATE [dbo].[Notification]
			SET ProductFamilyID = 4, ServiceTypeID = @serviceTypeID 
			WHERE NotificationTypeID = 1 AND Description = 'Housing Expiration'
		END

	IF EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND Description = 'VPS Expiration')
		BEGIN
			SET @serviceTypeID  = (SELECT ServiceTypeID FROM ServiceTypes WHERE ServiceTypeName = 'VPS Servers')
			
			UPDATE [dbo].[Notification]
			SET ProductFamilyID = 4, ServiceTypeID = @serviceTypeID 
			WHERE NotificationTypeID = 1 AND Description = 'VPS Expiration'
		END

--



-- insert into [NotificationTypes]	- Contracts Expiration Month Subtemplate	
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Contracts Expiration Month Subtemplate')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (14, N'Contracts Expiration Month Subtemplate')
	END	
		
-- insert into [Notification] - Contracts Expiration Month Subtemplate
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 14 AND CompanyID = 4 AND BrandID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Contracts Expiration Month Subtemplate', 4, 1, 14, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 14 AND CompanyID = 4 AND BrandID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END

-- insert into [NotificationTemplate] for Contracts Expiration Month Subtemplate
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle],[TemplateContent])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,'PlainText', 'Contract mese', 'Mese di @MONTH@')
	END	
    
    
-- insert into [NotificationTypes]	- Contracts Expiration Contract Subtemplate
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Contracts Expiration Contract Subtemplate')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (15, N'Contracts Expiration Contract Subtemplate')
	END	
		
-- insert into [Notification] - Contracts Expiration Contract Subtemplate
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 15 AND CompanyID = 4 AND BrandID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Contracts Expiration Contract Subtemplate', 4, 1, 15, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 15 AND CompanyID = 4 AND BrandID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END

-- insert into [NotificationTemplate] for Contracts Expiration Contract Subtemplate
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle],[TemplateContent])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,'PlainText', 'Contract scadenza', '@DESCRIPTION@ scadenza @EXPIRYDATE@')
	END	


-- insert into [NotificationTypes]	- Contracts Expiration
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Contracts Expiration')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (16, N'Contracts Expiration')
	END	
		
-- insert into [Notification] - Contracts Expiration
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 16 AND CompanyID = 4 AND BrandID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Contracts Expiration', 4, 1, 16, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 16 AND CompanyID = 4 AND BrandID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
    
-- insert into [Parameters] for Contracts Expiration
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CUSTOMERCODE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CUSTOMERCODE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'MINMONTH')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'MINMONTH', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'MAXMONTH')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'MAXMONTH', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
    
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'EXPIRATIONDETAILS')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'EXPIRATIONDETAILS', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

-- insert into [NotificationTemplate] for Contracts Expiration
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle],[TemplateContent])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,'PlainText', 'Avviso di scadenza domini/servizi @CUSTOMERCODE@ nei mesi di @MINMONTH@ - @MAXMONTH@', 'Gentile Cliente,

troverai di seguito il consueto elenco dei servizi in scadenza nei mesi di @MINMONTH@ - @MAXMONTH@.

Ti preghiamo di verificare la situazione e comunicarci tempestivamente eventuali
errori o incongruenze al fine di aggiornare i nostri database.

Eventuali contestazioni successive all''emissione della fattura saranno accolte
previo addebito delle spese da noi sostenute per il rinnovo dei servizi.

@EXPIRATIONDETAILS@


Ti ringraziamo per l''attenzione e rimaniamo a disposizione per qualsiasi chiarimento
al numero: +39 02.39.19.091 in orario 9:00-12:30 / 14:00-18:00 Lun/Ven.

Cordiali Saluti
-------------------------------------------
9Net S.r.l.
Via Caldera, 21
20153 Milano (MI)
TEL. +39 02.39.19.091
Orari: 9:00-12:30 e 14:00-18:00 Lun/Ven
Ticket di Assistenza: http://assistenza.9net.it
FAX +39 02.39.19.09.29  (risposta automatica)
-------------------------------------------')
	END	


-- insert into [NotificationTypes] - Order Payment Reminder
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Order Payment Reminder')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (17, N'Order Payment Reminder')
	END	
	
-- insert into [Notification] - Order Payment Reminder
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 17 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Order Payment Reminder', 4, 1, 17, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 17 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
-- insert into [Parameters] for Order Payment Reminder
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'OrderSummary')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'OrderSummary', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'OrderDate')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'OrderDate', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TotalPriceWithVAT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TotalPriceWithVAT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
-- insert into [NotificationTemplate] for Order Payment Reminder
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle],[TemplateContent])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,'PlainText', 'Websolutions - Ordini in attesa pagamento', 'Gentile Cliente

ti ringraziamo per aver scelto i servizi offerti da Websolutions.it.

Ti ricordiamo che in data [$OrderDate] sono stati effettuati ordini di servizi di cui non risulta ancora essere  stato effettuato il pagamento.

DETTAGLIO ORDINE:

For each order selected (change placeholder format to comply with Notification subsystem):
[$OrderSummary]
-----------------------------------------------

Costo totale IVA inclusa : [$TotalPriceWithVAT] euro


Ti ricordiamo che tramite accesso autenticato alla tua area riservata https://customerarea.websolutions.it potrai verificare lo stato dei tuoi ordini, effettuare nuovi acquisti, consultare l''elenco dei servizi attivi, scaricare in formato .pdf i documenti contabili e inserire richieste di assistenza.


IMPORTANTE:

Al fine dell''attivazione e'' necessario effettuare il saldo dell''ordine secondo i dati riportati nella presente conferma e, in caso di pagamento a mezzo bonifico o bollettino postale, inviare copia della contabile/ricevuta al numero di fax 02/39190929 o all''indirizzo e-mail amministrazione@9net.it.



MODALITA'' DI PAGAMENTO

Il pagamento puo'' essere effettuato con le seguenti modalita'':

 - Carta di Credito on-line:
       https://customerarea.websolutions.it

 - Bonifico Bancario su C/C n. 615221316408 
	COD. IBAN IT10 A 03069 09586 615221316408 

 - Bonifico Bancario da ESTERO (international bank transfer)
	B.I.C. (SWIFT CODE): BCITIT33597 

 - Paypal
	paypal@9net.it

 - Conto Corrente Postale su C/C n. 615221316408 intestato a 9Net S.r.l.
     Via Caldera 21 - 20153 Milano
     ABI: 03069 CAB: 09586 CIN: A
     c/o BANCA INTESA AG. MILANO 65 


A ricevimento del pagamento verra'' emessa e spedita regolare fattura.


Riceverai  via  email la  conferma  dell''avvenuta  attivazione (24/48 ore circa)  con i relativi dati di accesso ai servizi.


ATTENZIONE
Segui attentamente le modalita'' indicate nella presente conferma per evitare che il servizio richiesto sia evaso in tempi piu'' lunghi del previsto.

Ricordiamo che domini liberi in fase di ordine potrebbero non esserlo al momento dell''effettiva registrazione presso la competente Authority.



Cordiali saluti

-------------------------------------------
9Net S.r.l.
Via Caldera, 21
20153 Milano (MI)
TEL. +39 02.39.19.091
Orari: 9:00-12:30 e 14:00-18:00 Lun/Ven
Ticket di Assistenza: http://assistenza.9net.it
FAX +39 02.39.19.09.29  (risposta automatica)
-------------------------------------------

')
	END	




COMMIT
GO

---- GetNotificationParameters
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetNotificationParameters')
	EXEC('CREATE PROCEDURE dbo.GetNotificationParameters as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetNotificationParameters]
    @NotificationID int
AS
BEGIN
	SELECT Parameters.NotificationID,
	Parameters.ParameterName,
	Parameters.ParameterTypeID,
	Parameters.IsMandatory,
	Parameters.CreatedOnUtc,
	Parameters.CreatedBy,
	Parameters.ModifiedOnUtc,
	Parameters.ModifiedBy
	
    FROM [dbo].[Parameters] Parameters
    WHERE Parameters.NotificationID = @NotificationID
END
GO

-- GetNotificationID
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetNotificationID')
	EXEC('CREATE PROCEDURE dbo.GetNotificationID as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetNotificationID]
@CompanyID int,
@BrandID int,
@ProductID int,
@ProductFamilyID int,
@NotificationTypeID int
AS
BEGIN

SELECT Notification.NotificationID
  FROM [dbo].[Notification] 
 WHERE Notification.NotificationTypeID = @NotificationTypeID
  AND ((@CompanyID is not null and Notification.CompanyID = @CompanyID) 
	OR (@CompanyID is null and Notification.CompanyID is null)) 
 AND ((@BrandID is not null and Notification.BrandID = @BrandID) 
	OR (@BrandID is null and Notification.BrandID is null)) 
 AND ((ProductID is not null and Notification.ProductID = ProductID)
	OR (ProductID is null and Notification.ProductID is null)) 
 AND ((ProductFamilyID is not null and Notification.ProductFamilyID = ProductFamilyID) 
	OR (ProductFamilyID is null and Notification.ProductFamilyID is null)) 
    
END
GO

-- GetNotificationTemplate
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetNotificationTemplate')
	EXEC('CREATE PROCEDURE dbo.GetNotificationTemplate as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetNotificationTemplate]
    @NotificationID int, 
    @LanguageID int,
	@ChannelID int
AS 
BEGIN
	SET NOCOUNT ON;
    SELECT NotificationTemplate.NotificationID, NotificationTemplate.LanguageID, NotificationTemplate.ChannelID, NotificationTemplate.TemplateContent, NotificationTemplate.TemplateTitle, NotificationTemplate.MailFormat
	
    FROM [dbo].[NotificationTemplate] NotificationTemplate
    WHERE NotificationTemplate.NotificationID = @NotificationID
	AND NotificationTemplate.LanguageID = @LanguageID
	AND NotificationTemplate.ChannelID = @ChannelID
END
GO

-- InsertDeliverData
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertDeliverData')
	EXEC('CREATE PROCEDURE dbo.InsertDeliverData as set nocount on;')
GO

ALTER PROCEDURE [dbo].[InsertDeliverData]
	@ID uniqueidentifier,
	@NotificationEventID int, 
	@StatusID int = null, 
	@ChannelID int, 
	@Recipient varchar(254)	
AS
BEGIN

	INSERT INTO [dbo].[DeliverData]
		(ID, NotificationEventID, StatusID, ChannelID, Recipient)
	VALUES
		(@ID, @NotificationEventID, @StatusID, @ChannelID, @Recipient)
				
END
GO

-- UpdateDeliverDataStatus
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateDeliverDataStatus')
	EXEC('CREATE PROCEDURE dbo.UpdateDeliverDataStatus as set nocount on;')
GO

ALTER PROCEDURE [dbo].[UpdateDeliverDataStatus]
	@ID uniqueidentifier, 
	@StatusID int = null
AS
BEGIN

	UPDATE [dbo].[DeliverData]
	SET    [StatusID]=@StatusID
	WHERE [ID]=@ID
END 
GO
 
 -- InsertNotificationEventParameter
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertNotificationEventParameter')
	EXEC('CREATE PROCEDURE dbo.InsertNotificationEventParameter as set nocount on;')
GO

ALTER PROCEDURE [dbo].[InsertNotificationEventParameter]
	@NotificationEventID int,
	@NotificationID int, 
	@ParameterName nvarchar(50), 
	@ParameterValue nvarchar(50), 
	@CreatedOnUtc datetime,
	@CreatedBy varchar(64),
	@ModifiedOnUtc datetime,
	@ModifiedBy varchar(64)	
AS
BEGIN

	INSERT INTO [dbo].[NotificationEventParameters]
		(NotificationEventID, NotificationID, ParameterName, ParameterValue, CreatedOnUtc, CreatedBy, ModifiedOnUtc, ModifiedBy)
	VALUES
		(@NotificationEventID, @NotificationID, @ParameterName, @ParameterValue, @CreatedOnUtc, @CreatedBy, @ModifiedOnUtc, @ModifiedBy)

END
GO

 -- GetNotificationsEvent Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetNotificationsEvent')
	EXEC('CREATE PROCEDURE dbo.GetNotificationsEvent as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetNotificationsEvent]
		@CountOnly bit,
		@CustomerID int,
		@NotificationTypeID int,
		@ProductFamilyID int,
		@ProductID int,
		@ServiceTypeID int,
		@IsExpired bit,
		@IsRead bit,
		@SortBy varchar(50),
		@SortMode varchar(50),
		@CurrentPage int,
		@PageSize int,	
		@TotRec INT = NULL OUTPUT
		
	AS
	BEGIN

	SELECT @TotRec=COUNT(*)
			  FROM [dbo].[NotificationEvent] as NotificationEvent inner join 
				   [dbo].[Notification] Notification on NotificationEvent.NotificationID=Notification.NotificationID  
			 WHERE (@CustomerID is null or NotificationEvent.CustomerID=@CustomerID) 
			   AND (@NotificationTypeID is null or Notification.NotificationTypeID=@NotificationTypeID)
			   AND (@ProductFamilyID is null or Notification.ProductFamilyID=@ProductFamilyID)
			   AND (@ProductID is null or Notification.ProductID=@ProductID)
			   AND (@ServiceTypeID is null or Notification.ServiceTypeID=@ServiceTypeID)
			   AND (@IsExpired is null or NotificationEvent.IsExpired=@IsExpired)
			   AND (@IsRead is null or NotificationEvent.IsRead=@IsRead)	

		select A.*,EventParameters.NotificationEventID Par_NotificationEventID,
			   EventParameters.ParameterName Par_ParameterName,EventParameters.ParameterValue Par_ParameterValue,
			   Parameters.IsMandatory Par_IsMandatory,ParameterTypes.ParameterTypeID Par_ParameterTypeID,
			   ParameterTypes.Description Par_ParameterTypeDescription	  
		  from(
				 SELECT NotificationEventID,Notification.NotificationID,NotificationEvent.CompanyID,
					   NotificationEvent.CustomerID,NotificationEvent.NotifiedOnUtc,NotificationEvent.IsRead,
					   NotificationEvent.IsExpired,NotificationEvent.OrderID,Notification.ServiceTypeID,
					   NotificationEvent.ServiceID,Notification.Description,Notification.NotificationTypeID,
					   Notification.ProductFamilyID,Notification.ProductID,
					   ServiceTypes.ServiceTypeName,
					   ROW_NUMBER() OVER ( ORDER BY
											  CASE  WHEN @SortBy='NotifiedOnUtc' and @SortMode='asc' then NotificationEvent.NotifiedOnUtc END ASC,
											  CASE  WHEN @SortBy='NotifiedOnUtc' and @SortMode='desc' then NotificationEvent.NotifiedOnUtc END DESC																			  
											   ) AS RowNum
				  FROM [dbo].[NotificationEvent] as NotificationEvent inner join 
					   [dbo].[Notification] Notification on NotificationEvent.NotificationID=Notification.NotificationID left join				  
					   [dbo].[ServiceTypes] ServiceTypes on ServiceTypes.ServiceTypeID=Notification.ServiceTypeID 
				 WHERE (@CustomerID is null or NotificationEvent.CustomerID=@CustomerID) 
				   AND (@NotificationTypeID is null or Notification.NotificationTypeID=@NotificationTypeID)
				   AND (@ProductFamilyID is null or Notification.ProductFamilyID=@ProductFamilyID)
				   AND (@ProductID is null or Notification.ProductID=@ProductID)
				   AND (@ServiceTypeID is null or Notification.ServiceTypeID=@ServiceTypeID)
				   AND (@IsExpired is null or NotificationEvent.IsExpired=@IsExpired)
				   AND (@IsRead is null or NotificationEvent.IsRead=@IsRead)	  
		) as A left join
			[NotificationEventParameters] EventParameters 
				on EventParameters.NotificationEventID=A.NotificationEventID left join 
			   [dbo].[Parameters] Parameters on 
					EventParameters.NotificationID=Parameters.NotificationID and 
					EventParameters.ParameterName=Parameters.ParameterName left join
			   [dbo].[ParameterTypes] ParameterTypes on 
					ParameterTypes.ParameterTypeID=Parameters.ParameterTypeID
		where (@CurrentPage is null or (RowNum>=((@CurrentPage-1)*@PageSize)+1))
		  and (@CurrentPage is null or (RowNum<=((@CurrentPage)*@PageSize)))
		  and (@CountOnly is null or @CountOnly=0)		
		   	   
END
GO

--GetNotificationsEventParameters Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetNotificationsEventParameters')
	EXEC('CREATE PROCEDURE dbo.GetNotificationsEventParameters as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetNotificationsEventParameters]
@NotificationEventID int
AS
BEGIN
SELECT NotificationEventParameters.NotificationEventID,NotificationEventParameters.NotificationID, 
       NotificationEventParameters.ParameterName,NotificationEventParameters.ParameterValue,
       Parameters.ParameterTypeID,ParameterTypes.Description ParameterTypeDescription,Parameters.IsMandatory
  FROM ([dbo].[NotificationEventParameters] NotificationEventParameters inner join 
       [dbo].[Parameters] Parameters on 
			NotificationEventParameters.NotificationID=Parameters.NotificationID and 
			NotificationEventParameters.ParameterName=Parameters.ParameterName) inner join
	   [dbo].[ParameterTypes] ParameterTypes on 
	        ParameterTypes.ParameterTypeID=Parameters.ParameterTypeID
 WHERE NotificationEventParameters.NotificationEventID=@NotificationEventID   
   
END
GO

--InsertNotificationEvent Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertNotificationEvent')
	EXEC('CREATE PROCEDURE dbo.InsertNotificationEvent as set nocount on;')
GO

ALTER PROCEDURE [dbo].[InsertNotificationEvent]
	@NotificationID int, 
	@CompanyID int = null, 
	@CustomerID int, 
	@NotifiedOnUtc datetime, 
	@IsRead bit, 
	@IsExpired bit, 
	@OrderID int = null, 	
	@ServiceID int = null, 
	@CreatedOnUtc datetime = null, 
	@CreatedBy varchar(64) = null	
AS
BEGIN
	INSERT INTO [dbo].[NotificationEvent]
			(NotificationID, CompanyID, CustomerID, NotifiedOnUtc, IsRead, IsExpired, OrderID, ServiceID, CreatedOnUtc, CreatedBy)
	VALUES
		(@NotificationID, @CompanyID, @CustomerID, @NotifiedOnUtc, @IsRead, @IsExpired, @OrderID, @ServiceID, @CreatedOnUtc, @CreatedBy)
	
	select CAST(SCOPE_IDENTITY() AS INT) as 'NotificationEventID'
END
GO

--UpdateNotificationEvent Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateNotificationEvent')
	EXEC('CREATE PROCEDURE dbo.UpdateNotificationEvent as set nocount on;')
GO

ALTER PROCEDURE [dbo].[UpdateNotificationEvent]
	@NotificationEventID int,
	@NotificationID int,
	@CompanyID int,
	@CustomerID int,
	@NotifiedOnUtc datetime,
	@IsRead bit,
	@IsExpired bit,
	@OrderID int,
	@ServiceID int,
	@ModifiedBy varchar(64),
	@ModifiedOnUtc datetime
AS
BEGIN

	UPDATE [dbo].[NotificationEvent]
	SET    [NotificationID]=@NotificationID,
		   [CompanyID]=@CompanyID,
		   [CustomerID]=@CustomerID,
		   [NotifiedOnUtc]=@NotifiedOnUtc,
		   [IsRead]=@IsRead,
		   [IsExpired]=@IsExpired,
		   [OrderID]=@OrderID,	   
		   [ServiceID]=@ServiceID,
		   [ModifiedBy]=@ModifiedBy,
		   [ModifiedOnUtc]=@ModifiedOnUtc
	WHERE [NotificationEventID]=@NotificationEventID
END
GO

--UpdateNotificationEventAsExpired Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateNotificationEventAsExpired')
	EXEC('CREATE PROCEDURE dbo.UpdateNotificationEventAsExpired as set nocount on;')
GO

ALTER PROCEDURE [dbo].[UpdateNotificationEventAsExpired]
	@NotificationEventID int,
	@ModifiedBy varchar(64),
	@ModifiedOnUtc datetime

AS
BEGIN

	UPDATE [dbo].[NotificationEvent]
	   SET [IsExpired]=1,
	       [ReadOnUtc]=GETDATE(),
	       [ModifiedBy]=@ModifiedBy,
	       [ModifiedOnUtc]=@ModifiedOnUtc
	 WHERE [NotificationEventID]=@NotificationEventID
	 
END
GO

--UpdateNotificationEventAsRead Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateNotificationEventAsRead')
	EXEC('CREATE PROCEDURE dbo.UpdateNotificationEventAsRead as set nocount on;')
GO

ALTER PROCEDURE [dbo].[UpdateNotificationEventAsRead]
	@NotificationEventID int,
	@ModifiedBy varchar(64),
	@ModifiedOnUtc datetime

AS
BEGIN

	UPDATE [dbo].[NotificationEvent]
	   SET [IsRead]=1,
	       [ReadOnUtc]=GETDATE(),
	       [ModifiedBy]=@ModifiedBy,
	       [ModifiedOnUtc]=@ModifiedOnUtc
	 WHERE [NotificationEventID]=@NotificationEventID
	 
END
GO


--GetLanguageId Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetLanguageId]') AND type = N'P')
    EXEC('CREATE PROCEDURE dbo.[GetLanguageId] AS SET NOCOUNT ON;')
GO

ALTER PROCEDURE [dbo].[GetLanguageId]
	@IsoCode varchar(8)
AS
BEGIN

	SELECT	LanguageId
	FROM	Languages 
	WHERE	IsoCode = @IsoCode
	 
END
GO



