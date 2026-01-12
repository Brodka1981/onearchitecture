SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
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

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DnsServices]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DnsServices](
        [ServiceID] [int] NOT NULL,
        [ZoneName] [varchar](512) NOT NULL,
        [AliasHost] [varchar](512) NULL,
     CONSTRAINT [PK_DnsServices] PRIMARY KEY CLUSTERED 
    (
        [ServiceID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DomainCertificationServices]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DomainCertificationServices](
        [ServiceID] [int] NOT NULL,
        [DomainName] [nvarchar](512) NOT NULL,
        [DomainTld] [varchar](512) NOT NULL,
        [DomainCertificationTypeID] [int] NOT NULL,
     CONSTRAINT [PK_DomainCertificationServices] PRIMARY KEY CLUSTERED 
    (
        [ServiceID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DomainCertificationTypes]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DomainCertificationTypes](
        [DomainCertificationTypeID] [int] NOT NULL,
        [Description] [varchar](512) NOT NULL,
     CONSTRAINT [PK_DomainCertificationTypes] PRIMARY KEY CLUSTERED 
    (
        [DomainCertificationTypeID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DomainServices]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DomainServices](
        [ServiceID] [int] NOT NULL,
        [DomainName] [nvarchar](512) NOT NULL,
        [DomainTld] [varchar](512) NOT NULL,
        [AuthoritativeDNS1] [varchar](512) NOT NULL,
        [AuthoritativeDNS2] [varchar](512) NOT NULL,
        [AuthoritativeDNS3] [varchar](512) NOT NULL,
        [AuthoritativeDNS4] [varchar](512) NOT NULL,
        [IsParked] [bit] NOT NULL,
     CONSTRAINT [PK_DomainServices] PRIMARY KEY CLUSTERED 
    (
        [ServiceID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[HostingServices]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[HostingServices](
        [ServiceID] [int] NOT NULL,
        [HasPlesk] [bit] NOT NULL,
        [HasFtp] [bit] NOT NULL,
     CONSTRAINT [PK_HostingServices] PRIMARY KEY CLUSTERED 
    (
        [ServiceID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MailboxServices]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[MailboxServices](
        [ServiceID] [int] NOT NULL,
        [MailboxName] [nvarchar](512) NOT NULL,
     CONSTRAINT [PK_MailboxServices] PRIMARY KEY CLUSTERED 
    (
        [ServiceID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MySqlDBServices]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[MySqlDBServices](
        [ServiceID] [int] NOT NULL,
        [Hostname] [varchar](512) NOT NULL,
        [Username] [varchar](512) NOT NULL,
     CONSTRAINT [PK_MySqlDBServices] PRIMARY KEY CLUSTERED 
    (
        [ServiceID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[PECMailboxServices]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[PECMailboxServices](
        [ServiceID] [int] NOT NULL,
        [PECMailboxName] [nvarchar](512) NOT NULL,
     CONSTRAINT [PK_PECMailboxServices] PRIMARY KEY CLUSTERED 
    (
        [ServiceID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[RedirectServices]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[RedirectServices](
        [ServiceID] [int] NOT NULL,
        [RedirectUrl] [nvarchar](512) NOT NULL,
     CONSTRAINT [PK_RedirectServices] PRIMARY KEY CLUSTERED 
    (
        [ServiceID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SqlServerDBServices]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SqlServerDBServices](
        [ServiceID] [int] NOT NULL,
        [Hostname] [varchar](512) NOT NULL,
        [Username] [varchar](512) NOT NULL,
     CONSTRAINT [PK_SqlServerDBServices] PRIMARY KEY CLUSTERED 
    (
        [ServiceID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Services]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Services](
        [ServiceID] [int] IDENTITY(1,1) NOT NULL,
        [CompanyID] [int] NOT NULL,
        [CustomerID] [int] NOT NULL,
        [ProvisioningTypeID] [int] NOT NULL,
        [ActivatedOnUtc] [datetime] NULL,
        [ExpiresOnUtc] [datetime] NULL,
        [DeactivatedOnUtc] [datetime] NULL,
        [ClassOfServiceID] [int] NOT NULL,
        [Quantity] [int] NOT NULL,
		[ServiceStatusID] [int] NOT NULL,
     CONSTRAINT [PK_Services] PRIMARY KEY CLUSTERED 
    (
        [ServiceID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
END
GO

COMMIT
GO