USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ImportLogs')
BEGIN

	CREATE TABLE [dbo].[ImportLogs](
		[ImportLogId] [int] IDENTITY(1,1) NOT NULL,
		[ActionType] [varchar](50) NOT NULL,
		[Error] [nvarchar](max) NULL,
		[LogText] [nvarchar](max) NULL,
		[IsSuccess] [bit] NULL,
		[InsertDate] [datetime] NOT NULL,
	 CONSTRAINT [PK_ImportLogs] PRIMARY KEY CLUSTERED 
	(
		[ImportLogId] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

END
GO


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ImportLogFileDetails')
BEGIN

	CREATE TABLE [dbo].[ImportLogFileDetails](
		[ImportLogFileDetailId] [int] IDENTITY(1,1) NOT NULL,
		[ImportLogId] [int] NOT NULL,
		[FileName] [nvarchar](255) NOT NULL,
		[FileLastWriteDate] [datetime] NOT NULL,
	 CONSTRAINT [PK_ImportLogFileDetails] PRIMARY KEY CLUSTERED 
	(
		[ImportLogFileDetailId] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[ImportLogFileDetails]  WITH CHECK ADD  CONSTRAINT [FK_ImportLogFileDetails_ImportLogs] FOREIGN KEY([ImportLogId])
	REFERENCES [dbo].[ImportLogs] ([ImportLogId])

	ALTER TABLE [dbo].[ImportLogFileDetails] CHECK CONSTRAINT [FK_ImportLogFileDetails_ImportLogs]

END 
GO