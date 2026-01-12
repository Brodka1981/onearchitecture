USE [ArubaDelivery]
GO

/****** Object:  Table [dbo].[LogSslRenew]    Script Date: 23/11/2017 17:54:35 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SslCertificateRenewLog]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[SslCertificateRenewLog](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProcessId] [varchar](36) NULL,
	[StartTime] [datetime] NULL,
	[EndTime] [datetime] NULL,
	[ServiceId] [int] NULL,
	[DomainName] [varchar](255) NOT NULL,
	[OrderId] [int] NULL,
	[ExpiryDate] [datetime] NULL,
	[HasInstallation] [bit] NULL,
	[DomainExpiredOrNotValidOrder] [bit] NULL,
	[ObjectSerialized] xml NULL,
 CONSTRAINT [PK_SslCertificateRenewLog] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
END
GO

SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[SslCertificateRenewLog]') AND name = N'IX_SslCertificateRenewLog')
CREATE NONCLUSTERED INDEX [IX_SslCertificateRenewLog] ON [dbo].[SslCertificateRenewLog]
(
	[DomainName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO


