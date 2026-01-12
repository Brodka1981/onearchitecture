USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[FiberServiceVoucherTypes]') AND type in (N'U'))
 BEGIN 

SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

	CREATE TABLE [dbo].[FiberServiceVoucherTypes](
		[FiberServiceVoucherTypeId] [int] NOT NULL,
		[Code] [nvarchar](250) NULL,
	 CONSTRAINT [PK_FiberServiceVoucherTypes] PRIMARY KEY CLUSTERED 
	(
		[FiberServiceVoucherTypeId] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
  ) ON [PRIMARY]
 
 END

