SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[SslCertificateServices]') AND name = N'UK_SslCertificateServices_DomainName')
	ALTER TABLE [dbo].[SslCertificateServices] DROP CONSTRAINT [UK_SslCertificateServices_DomainName]
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[SslCertificateServices]') AND name = N'IDX_SslCertificateServices_DomainName')
CREATE NONCLUSTERED INDEX [IDX_SslCertificateServices_DomainName] ON [dbo].[SslCertificateServices]
(
	[DomainName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO


IF EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[SslCertificateInstallServices]') AND name = N'UK_SslCertificateInstallServices_DomainName_HostingType')
	ALTER TABLE [dbo].[SslCertificateInstallServices] DROP CONSTRAINT [UK_SslCertificateInstallServices_DomainName_HostingType]
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[SslCertificateInstallServices]') AND name = N'IDX_SslCertificateInstallServices_DomainName_HostingType')
CREATE NONCLUSTERED INDEX [IDX_SslCertificateInstallServices_DomainName_HostingType] ON [dbo].[SslCertificateInstallServices]
(
	[DomainName] ASC,
	[SslCertificateInstallServiceHostingTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO

COMMIT
GO