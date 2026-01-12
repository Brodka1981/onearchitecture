SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'Notifications'
	AND COLUMN_NAME = 'CertificationTypeID')
BEGIN

	ALTER TABLE [dbo].[Notifications] ADD 
		[CertificationTypeID] [INT] NOT NULL CONSTRAINT [DF_Notifications_CertificationTypeID] DEFAULT 0 -- 0 = None

	ALTER TABLE [dbo].[Notifications] DROP CONSTRAINT [DF_Notifications_CertificationTypeID]

	ALTER TABLE [dbo].[Notifications] WITH CHECK ADD CONSTRAINT [FK_Notifications_CertificationTypes]
	FOREIGN KEY ([CertificationTypeID]) REFERENCES [dbo].[CertificationTypes] ([CertificationTypeID])
	ALTER TABLE [dbo].[Notifications] CHECK CONSTRAINT [FK_Notifications_CertificationTypes]

END
GO


COMMIT
GO
