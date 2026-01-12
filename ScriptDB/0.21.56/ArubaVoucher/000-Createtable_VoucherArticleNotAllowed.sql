USE [ArubaVoucher]
GO

/****** Object:  Table [dbo].[VoucherArticleNotAllowed]    Script Date: 16/06/2016 10:10:02 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VoucherArticleNotAllowed]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[VoucherArticleNotAllowed](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[VoucherID] [int] NOT NULL,
	[CompanyCode] [varchar](100) NOT NULL,
	[ArticleCode] [varchar](100) NOT NULL,
	[Allow] [bit] NOT NULL CONSTRAINT [DF_VoucherArticleNotAllowed_Allow]  DEFAULT ((1)),
 CONSTRAINT [PK_VoucherArticleNotAllowed] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END
GO

SET ANSI_PADDING OFF
GO


