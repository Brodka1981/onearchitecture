SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS(SELECT TOP 1 1 FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'DeliveryData'
	AND COLUMN_NAME = 'NotRenderedTemplatedContent')
BEGIN
	
	ALTER TABLE [dbo].[DeliveryData] ADD
		[NotRenderedTemplatedTitle] NVARCHAR(1000) NULL,
		[NotRenderedTemplatedContent] NVARCHAR(MAX) NULL;

	ALTER TABLE [dbo].[DeliveryData]
		ALTER COLUMN [TemplatedContent] NVARCHAR(MAX) NULL;

END
GO

COMMIT
GO
