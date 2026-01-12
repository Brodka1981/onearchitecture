SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CertificationTypes]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[CertificationTypes] (
		[CertificationTypeID] [INT] NOT NULL,
		[Name] [VARCHAR](50) NOT NULL,
		CONSTRAINT [PK_CertificationTypes] PRIMARY KEY CLUSTERED ([CertificationTypeID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY]
	) ON [PRIMARY]

	INSERT INTO [CertificationTypes] VALUES 
		(0, 'None'),
		(1, 'Standard');

END
GO

COMMIT
GO
