USE [ArubaVoucher]
GO

/****** Object:  Table [dbo].[VoucherMetadataRule]    Script Date: 16/03/2016 09:25:37 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VoucherMetadataRule]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[VoucherMetadataRule](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[VoucherID] [int] NOT NULL,
	[CompanyCode] [varchar](100) NOT NULL,
	[MetadataCode] [varchar](100) NOT NULL,
	[Allow] [bit] NOT NULL,
 CONSTRAINT [PK_VoucherMetadataRule] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END
GO

SET ANSI_PADDING OFF
GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[dbo].[DF_VoucherMetadataRule_Allow]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[VoucherMetadataRule] ADD  CONSTRAINT [DF_VoucherMetadataRule_Allow]  DEFAULT ((1)) FOR [Allow]
END

GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[VoucherMetadataRule$FK_VoucherMetadataRule_Voucher]') AND parent_object_id = OBJECT_ID(N'[dbo].[VoucherMetadataRule]'))
ALTER TABLE [dbo].[VoucherMetadataRule]  WITH CHECK ADD  CONSTRAINT [VoucherMetadataRule$FK_VoucherMetadataRule_Voucher] FOREIGN KEY([VoucherID])
REFERENCES [dbo].[Voucher] ([ID])
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[VoucherMetadataRule$FK_VoucherMetadataRule_Voucher]') AND parent_object_id = OBJECT_ID(N'[dbo].[VoucherMetadataRule]'))
ALTER TABLE [dbo].[VoucherMetadataRule] CHECK CONSTRAINT [VoucherMetadataRule$FK_VoucherMetadataRule_Voucher]
GO


