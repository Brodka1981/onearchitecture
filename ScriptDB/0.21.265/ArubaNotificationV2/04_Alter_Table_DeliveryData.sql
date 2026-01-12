SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'DeliveryData'
	AND COLUMN_NAME = 'CertificationTypeID')
BEGIN

	ALTER TABLE [dbo].[DeliveryData] ADD 
		[CertificationTypeID] [INT] NOT NULL CONSTRAINT [DF_DeliveryData_CertificationTypeID] DEFAULT 0 -- 0 = None

	ALTER TABLE [dbo].[DeliveryData] DROP CONSTRAINT [DF_DeliveryData_CertificationTypeID]

	ALTER TABLE [dbo].[DeliveryData] WITH CHECK ADD CONSTRAINT [FK_DeliveryData_CertificationTypes]
	FOREIGN KEY ([CertificationTypeID]) REFERENCES [dbo].[CertificationTypes] ([CertificationTypeID])
	ALTER TABLE [dbo].[DeliveryData] CHECK CONSTRAINT [FK_DeliveryData_CertificationTypes]

END
GO


COMMIT
GO
