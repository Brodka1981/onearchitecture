USE [ArubaDelivery]
GO

/****** Object:  Table [dbo].[SwiteUnprovisionQueue]    Script Date: 29/06/2017 11:04:17 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SwiteUnprovisionQueue]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[SwiteUnprovisionQueue](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[GUID] [varchar](36) NULL,
	[DomainName] [varchar](512) NULL,
	[DomainNameSwite] [varchar](512) NULL,
	[Login] [varchar](100) NULL,
	[ExpireDate] [datetime] NULL,
	[RequestInsertOnUtc] [datetime] NULL,
	[UnprovisionStartOnUtc] [datetime] NULL,
	[UnprovisionEndOnUtc] [datetime] NULL,
	[Status] [smallint] NULL,
	[ErrorMessage] [varchar](max) NULL,
 CONSTRAINT [PK_SwiteUnprovisionQueue] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
END
GO

SET ANSI_PADDING OFF
GO


