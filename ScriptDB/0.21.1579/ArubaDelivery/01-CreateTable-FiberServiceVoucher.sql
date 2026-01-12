USE [ArubaDelivery]
GO

/****** Object:  Table [dbo].[FiberServiceVoucher]    Script Date: 26/07/2023 12:03:10 ******/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[FiberServiceVoucher]') AND type in (N'U'))
BEGIN

SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

	CREATE TABLE [dbo].[FiberServiceVoucher](
		[FiberServiceVoucherId] [int] IDENTITY(1,1) NOT NULL,
		[ServiceId] [int] NOT NULL,
		[Code] [nvarchar](250) NULL,
		[CreatedOnUtc] [datetime] NOT NULL,
		[UpdatedOnUtc] [datetime] NOT NULL,
		[Processed] [bit] NOT NULL,
		[NumberOfAttempts] [int] NOT NULL,
	 CONSTRAINT [PK_FiberServiceVoucher] PRIMARY KEY CLUSTERED 
	(
		[FiberServiceVoucherId] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
 ) ON [PRIMARY]

END