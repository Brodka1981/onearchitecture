SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Settings]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[Settings](
		[Key] [varchar](50),
		[Value] [nvarchar](max),
	 CONSTRAINT [PK_Settings] PRIMARY KEY CLUSTERED ([Key] ASC)
	 	  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY]
	) ON [PRIMARY]


	INSERT INTO [Settings] ([Key], [Value]) VALUES ('Environment', 'DEV');

END
GO

COMMIT
GO
