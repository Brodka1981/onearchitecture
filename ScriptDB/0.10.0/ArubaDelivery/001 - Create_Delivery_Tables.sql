SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]

GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Office365Services]') AND type in (N'U'))
BEGIN
	CREATE TABLE [dbo].[Office365Services](
		[ServiceID] [int] NOT NULL,
		[CompanyName] [varchar](100) NOT NULL,
		[FirstName] [varchar](50) NOT NULL,
		[LastName] [varchar](50) NOT NULL,
		[Address1] [varchar](100) NOT NULL,
		[Address2] [varchar](100) NULL,
		[Country] [varchar](100) NOT NULL,
		[City] [varchar](50) NOT NULL,
		[Province] [varchar](10) NOT NULL,
		[ZipCode] [varchar](20) NOT NULL,
		[Phone] [varchar](20) NOT NULL,
		[PrimaryDomainName] [varchar](100) NOT NULL,
		[EmailAddress] [varchar](255) NOT NULL,		
		[CreatedOnUtc] [datetime] NOT NULL,
		[CreatedBy] [varchar](64) NOT NULL,
		[ProvisionedOnUtc] [datetime] NULL,
		[ProvisionedBy] [varchar](64) NULL,
		[UserID] [int] NOT NULL,
		[UserNameMicrosoft] [varchar](150) NULL,
	 CONSTRAINT [PK_Office365Services] PRIMARY KEY CLUSTERED 
	(
		[ServiceID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ClassOfServiceMappings]') AND type in (N'U'))
BEGIN
	CREATE TABLE [dbo].[ClassOfServiceMappings](
		[CompanyId] [int] NOT NULL,
		[ClassOfServiceId] [int] NOT NULL,
		[TechnorailArticleId] [int] NOT NULL,
		[ProductCode] [varchar](64) NOT NULL,
	 CONSTRAINT [PK_ClassOfServiceMappings] PRIMARY KEY CLUSTERED 
	(
		[CompanyId] ASC,
		[ClassOfServiceId] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ServiceItem]') AND type in (N'U'))
BEGIN
	CREATE TABLE [dbo].[ServiceItem](
	[ServiceID] [int] NOT NULL,
	[ItemID] [int] NOT NULL,
	[Processed] [bit] NOT NULL,
	 CONSTRAINT [PK__ServiceI__623C58D41C72F8AA] PRIMARY KEY CLUSTERED 
	(
		[ServiceID] ASC,
		[ItemID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Office365AvailableDomains]') AND type in (N'U'))
BEGIN
	CREATE TABLE [dbo].[Office365AvailableDomains](
	[Office365AvailableDomainsID] [int] NOT NULL,
	[CompanyID] [int] NOT NULL,
	[DomainName] [varchar](100) NOT NULL,
	 CONSTRAINT [PK_Office365AvailableDomains] PRIMARY KEY CLUSTERED 
	(
		[Office365AvailableDomainsID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]
END
GO

IF NOT EXISTS (select * from sys.columns where  Name = N'SuspendedOnUtc' and Object_ID = Object_ID(N'Services'))
BEGIN
 	ALTER TABLE Services
	ADD SuspendedOnUtc datetime  NULL	
END
GO 

COMMIT
GO