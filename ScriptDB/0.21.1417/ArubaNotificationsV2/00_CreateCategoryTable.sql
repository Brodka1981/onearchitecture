USE [ArubaNotificationV2]

IF (NOT EXISTS (SELECT * 
                 FROM INFORMATION_SCHEMA.TABLES 
                 WHERE TABLE_NAME = 'Categories'))
BEGIN
	PRINT 'Create table: [Categories]'
	CREATE TABLE [dbo].[Categories](
		[CategoryID] [int] IDENTITY UNIQUE NOT NULL,
		[CategoryCode] [varchar](64) NOT NULL,
		[Description]  [nvarchar](255) NOT NULL,
		[CreatedOnUtc] [datetime] NOT NULL,
		[CreatedBy]  [nvarchar](50) NOT NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [nvarchar](50) NULL
		)
END
GO
