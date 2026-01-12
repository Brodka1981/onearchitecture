SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TemplateFormats]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[TemplateFormats] (
		[FormatID] [INT] NOT NULL,
		[Name] [VARCHAR](100) NOT NULL,
		CONSTRAINT [PK_TemplateFormats] PRIMARY KEY CLUSTERED ([FormatID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY]
	) ON [PRIMARY]


	INSERT INTO [dbo].[TemplateFormats]([FormatID], [Name])
	VALUES
	(1, 'PlainText'),
	(2, 'Html')

END
GO

COMMIT
GO
