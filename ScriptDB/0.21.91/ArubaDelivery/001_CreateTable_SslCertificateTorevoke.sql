USE [ArubaDelivery]
GO

/****** Object:  Table [dbo].[SslCertificateToRevoke]    Script Date: 18/11/2016 14:09:36 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SslCertificateToRevoke]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[SslCertificateToRevoke](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[ServiceId] [int] NULL,
	[ServiceId_Uninstalling] [int] NULL,
	[DomainName] [varchar](512) NULL,
	[DomainToUninstall] [varchar](512) NULL,
	[RequestInsertOnUtc] [datetime] NULL,
	[SslCertificateServiceStatusID] [int] NULL,
	[SchedulerEnqueueTime] [datetime] NULL,
	[ExpiredService] [smallint] NULL CONSTRAINT [DF_SslCertificateToRevoke_ExpiredService]  DEFAULT ((0)),
 CONSTRAINT [PK_SslCertificateToRevoke] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END
GO

SET ANSI_PADDING OFF
GO


