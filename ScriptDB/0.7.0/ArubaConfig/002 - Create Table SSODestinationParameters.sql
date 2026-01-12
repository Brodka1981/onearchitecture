USE [ArubaConfig]
GO

set XACT_ABORT on
begin tran
GO

/****** Object:  Table [dbo].[SSODestinationParameters]    Script Date: 08/01/2015 09.49.14 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SSODestinationParameters]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[SSODestinationParameters](
	[ServiceName] [varchar](255) NOT NULL,
	[CompanyID] [int] NULL,
	[CompanyCode] [varchar](50) NULL,
	[BrandID] [int] NULL,
	[BrandCode] [varchar](50) NULL,
	[ParameterName] [varchar](255) NOT NULL,
	[ParameterValue] [varchar](255) NULL
) ON [PRIMARY]
END
GO

COMMIT
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SSODestinationParameters]') AND type in (N'U'))
RAISERROR (13000,-1,-1, 'Table [SSODestinationParameters] not created');
GO

SET ANSI_PADDING OFF
GO


