SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaCommSysImport]

GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

/*
************* Create ImportLog *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ImportLog]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[ImportLog](
	[LogId] [int] IDENTITY(1,1) NOT NULL,
	[LogDate] [datetime] NOT NULL,
	[ActionCode] [varchar](64) NOT NULL,
	[CompanyId] [int] NOT NULL,
	[BrandId] [int] NOT NULL,
	[Username] [varchar](64) NULL,
	[ExcelRow] [int] NULL,
	[IsImported] bit NOT NULL,
	[Message] [varchar](max) NULL,	
 CONSTRAINT [PK_ImportLog] PRIMARY KEY CLUSTERED 
(
	[LogID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO


COMMIT
GO

