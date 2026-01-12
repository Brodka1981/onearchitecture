SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'DeliveryProviders'
	AND COLUMN_NAME = 'CertificationTypeID')
BEGIN

	ALTER TABLE [dbo].[DeliveryProviders] ADD 
		[CertificationTypeID] [INT] NOT NULL CONSTRAINT [DF_DeliveryProviders_CertificationTypeID] DEFAULT 0 -- 0 = None

	ALTER TABLE [dbo].[DeliveryProviders] DROP CONSTRAINT [DF_DeliveryProviders_CertificationTypeID]

	ALTER TABLE [dbo].[DeliveryProviders] WITH CHECK ADD CONSTRAINT [FK_DeliveryProviders_CertificationTypes]
	FOREIGN KEY ([CertificationTypeID]) REFERENCES [dbo].[CertificationTypes] ([CertificationTypeID])
	ALTER TABLE [dbo].[DeliveryProviders] CHECK CONSTRAINT [FK_DeliveryProviders_CertificationTypes]

END
GO


COMMIT
GO
