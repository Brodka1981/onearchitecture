SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS(SELECT TOP 1 1 FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'DeliveryData'
	AND COLUMN_NAME = 'BaseTemplatedContent')
BEGIN
	
	ALTER TABLE [dbo].[DeliveryData] ADD
		[BaseTemplatedContent] [nvarchar](max) NULL,
		[Error] [nvarchar](max) NULL

END
GO


COMMIT
GO
