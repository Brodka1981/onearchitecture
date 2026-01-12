SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Languages]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[Languages](
		[LanguageID] [INT] NOT NULL, 
		[IsoCode] [VARCHAR] (8) NOT NULL, 
		[Name] [VARCHAR] (64) NOT NULL,
		CONSTRAINT [PK_Languages] PRIMARY KEY CLUSTERED ([LanguageID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]


	INSERT INTO [dbo].[Languages] ([LanguageID], [IsoCode], [Name])
	VALUES
	(1, 'default', 'Default'),
	(2, 'it', 'Italian'),
	(3, 'en', 'English'),
	(4, 'es', 'Spanish'),
	(5, 'de', 'German'),
	(6, 'fr', 'French'),
	(7, 'cs', 'Czech'),
	(8, 'pl', 'Polish'),
	(9, 'hu', 'Hungarian'),
	(10, 'sk', 'Slovak')

END
GO

COMMIT
GO