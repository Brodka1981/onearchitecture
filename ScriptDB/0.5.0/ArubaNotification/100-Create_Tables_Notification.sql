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