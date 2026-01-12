SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ServiceStatuses]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[ServiceStatuses](
        [ServiceStatusID] [int] NOT NULL,
        [Name] [nvarchar](50) NOT NULL,       
     CONSTRAINT [PK_ServiceStatuses] PRIMARY KEY CLUSTERED 
    (
        [ServiceStatusID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ClassesOfService]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[ClassesOfService](
        [ClassOfServiceID] [int] NOT NULL,
        [ProvisioningTypeID] [int] NOT NULL,
        [Description] [varchar](512) NOT NULL,
     CONSTRAINT [PK_ClassOfService] PRIMARY KEY CLUSTERED 
    (
        [ClassOfServiceID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SslCertificateServices]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SslCertificateServices](
    [ServiceID] [int] NOT NULL,
	[DomainName] [varchar](512) NOT NULL,
	[SslCertificateServiceStatusID] [int] NOT NULL,
	[GeneratingOnUtc] [datetime] NOT NULL,
	[GeneratingBy] [varchar](128) NOT NULL,
	[GeneratedOnUtc] [datetime] NULL,
	[CSR_ID] [int] NULL,
	[CA_Certificate_ID] [varchar](128) NULL,
	[RevokingOnUtc] [datetime]  NULL,
	[RevokingBy] [varchar](128)  NULL,
	[RevokedOnUtc] [datetime] NULL,
	[SuspendingOnUtc] [datetime]  NULL,
	[SuspendingBy] [varchar](128)  NULL,
	[SuspendedOnUtc] [datetime] NULL,
	[ReactivatingOnUtc] [datetime]  NULL,
	[ReactivatingBy] [varchar](128)  NULL,
	[ReactivatedOnUtc] [datetime] NULL,
     CONSTRAINT [PK_SslCertificateServices] PRIMARY KEY CLUSTERED 
    (
        [ServiceID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
    CONSTRAINT [UK_SslCertificateServices_DomainName] UNIQUE NONCLUSTERED 
	(
		[DomainName] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SslCertificateInstallServices]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SslCertificateInstallServices](
	[ServiceID] [int] NOT NULL,
	[DomainName] varchar(512) NOT NULL,
	[SslCertificateInstallServiceHostingTypeID] [int] NOT NULL,
	[SslCertificateInstallServiceStatusID] [int] NOT NULL,
	[ProvisioningOnUtc] [datetime] NOT NULL,
	[ProvisioningBy] [varchar](128) NOT NULL,
	[ProvisionedOnUtc] [datetime] NULL,
	[UnprovisioningOnUtc] [datetime]  NULL,
	[UnprovisioningBy] [varchar](128)  NULL,
	[UnprovisionedOnUtc] [datetime] NULL,
     CONSTRAINT [PK_SslCertificateInstallServices] PRIMARY KEY CLUSTERED 
    (
        [ServiceID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],  CONSTRAINT [UK_SslCertificateInstallServices_DomainName_HostingType] UNIQUE NONCLUSTERED 
	(
		[DomainName] ASC,
		[SslCertificateInstallServiceHostingTypeID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Services]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Services](
        [ServiceID] [int] IDENTITY(1,1) NOT NULL,
        [ParentServiceID] [int]  NULL,
        [CompanyID] [int] NOT NULL,
        [CustomerID] [int] NOT NULL,
        [ProvisioningTypeID] [int] NOT NULL,
        [ActivatedOnUtc] [datetime] NULL,
        [ExpiresOnUtc] [datetime] NULL,
        [DeactivatedOnUtc] [datetime] NULL,
        [ClassOfServiceID] [int] NOT NULL,
        [Quantity] [int] NOT NULL,
		[ServiceStatusID] [int] NOT NULL,
		[OrderID] [int]  NULL,
     CONSTRAINT [PK_Services] PRIMARY KEY CLUSTERED 
    (
        [ServiceID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
END
else IF NOT EXISTS (select * from sys.columns where  Name = N'OrderID' and Object_ID = Object_ID(N'Services'))
BEGIN
 	ALTER TABLE Services
	ADD [OrderID] [int]  NULL
END
GO 

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SslCertificateServicesHistory]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SslCertificateServicesHistory](
    [ServiceID] [int] NOT NULL,
	[DomainName] [varchar](512) NOT NULL,
	[SslCertificateServiceStatusID] [int] NOT NULL,
	[GeneratingOnUtc] [datetime] NOT NULL,
	[GeneratingBy] [varchar](128) NOT NULL,
	[GeneratedOnUtc] [datetime] NULL,
	[CSR_ID] [int] NULL,
	[CA_Certificate_ID] [varchar](128) NULL,	
	[RevokingOnUtc] [datetime]  NULL,
	[RevokingBy] [varchar](128)  NULL,
	[RevokedOnUtc] [datetime] NULL,
	[SuspendingOnUtc] [datetime]  NULL,
	[SuspendingBy] [varchar](128)  NULL,
	[SuspendedOnUtc] [datetime] NULL,
	[ReactivatingOnUtc] [datetime]  NULL,
	[ReactivatingBy] [varchar](128)  NULL,
	[ReactivatedOnUtc] [datetime] NULL,
	[HistoryOnUtc] [datetime] NOT NULL,
	[HistoryBy] [varchar](128) NOT NULL) 
END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SslCertificateInstallServicesHistory]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SslCertificateInstallServicesHistory](
	[ServiceID] [int] NOT NULL,
	[DomainName] varchar(512) NOT NULL,
	[SslCertificateInstallServiceHostingTypeID] [int] NOT NULL,
	[SslCertificateInstallServiceStatusID] [int] NOT NULL,
	[ProvisioningOnUtc] [datetime] NOT NULL,
	[ProvisioningBy] [varchar](128) NOT NULL,
	[ProvisionedOnUtc] [datetime] NULL,
	[UnprovisioningOnUtc] [datetime]  NULL,
	[UnprovisioningBy] [varchar](128)  NULL,
	[UnprovisionedOnUtc] [datetime] NULL,
	[HistoryOnUtc] [datetime] NOT NULL,
	[HistoryBy] [varchar](128) NOT NULL) 
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ServicesHistory]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[ServicesHistory](
        [ServiceID] [int] NOT NULL,
        [ParentServiceID] [int]  NULL,
        [CompanyID] [int] NOT NULL,
        [CustomerID] [int] NOT NULL,
        [ProvisioningTypeID] [int] NOT NULL,
        [ActivatedOnUtc] [datetime] NULL,
        [ExpiresOnUtc] [datetime] NULL,
        [DeactivatedOnUtc] [datetime] NULL,
        [ClassOfServiceID] [int] NOT NULL,
        [Quantity] [int] NOT NULL,
		[ServiceStatusID] [int] NOT NULL,
		[OrderID] [int] NULL,
		[HistoryOnUtc] [datetime] NOT NULL,
		[HistoryBy] [varchar](128) NOT NULL) 
END
else IF NOT EXISTS (select * from sys.columns where Name = N'OrderID' and Object_ID = Object_ID(N'[dbo].[ServicesHistory]'))
BEGIN
 	ALTER TABLE ServicesHistory
	ADD  [OrderID] [int]  NULL
END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SslCertificateServiceStatuses]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SslCertificateServiceStatuses](
	[SslCertificateServiceStatusID] [int] NOT NULL,
	[Name] [nvarchar](50) NOT NULL,
	 CONSTRAINT [PK_SslCertificateServiceStatuses] PRIMARY KEY CLUSTERED 
	(
		[SslCertificateServiceStatusID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SslCertificateInstallServiceStatuses]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SslCertificateInstallServiceStatuses](
	[SslCertificateInstallServiceStatusID] [int] NOT NULL,
	[Name] [nvarchar](50) NOT NULL,
	 CONSTRAINT [PK_SslCertificateInstallServiceStatuses] PRIMARY KEY CLUSTERED 
	(
		[SslCertificateInstallServiceStatusID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]
END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SslCertificateInstallServicesHostingType]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SslCertificateInstallServicesHostingType](
	[SslCertificateInstallServicesHostingTypeID] [int] NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
     CONSTRAINT [PK_SslCertificateInstallServicesHostingTypeID] PRIMARY KEY CLUSTERED 
    (
        [SslCertificateInstallServicesHostingTypeID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
    CONSTRAINT [UK_SslCertificateInstallServicesHostingType] UNIQUE NONCLUSTERED 
	(
		[Name] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]
END
GO

/*IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SslStoreCredentials]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SslStoreCredentials](
	[Username] [nvarchar](100) NOT NULL,
	[Password] [nvarchar](100) NULL,
	 CONSTRAINT [PK_SslStoreCredentials] PRIMARY KEY CLUSTERED 
	(
		[Username] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]
END
GO*/

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ServiceStatuses]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[ServiceStatuses](
        [ServiceStatusID] [int] NOT NULL,
        [Name] [nvarchar](50) NOT NULL,
     CONSTRAINT [PK_ServiceStatuses] PRIMARY KEY CLUSTERED 
    (
        [ServiceStatusID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
END
GO

COMMIT
GO