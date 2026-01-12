USE [ArubaDelivery]

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ServiceExpiryNotificationHistoryDetail' AND COLUMN_NAME = 'SentDate')
BEGIN
	ALTER TABLE [ArubaDelivery].[dbo].[ServiceExpiryNotificationHistoryDetail] ADD SentDate DATETIME;
END

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ServiceExpiryNotificationHistory' AND COLUMN_NAME = 'ExecutionDate')
BEGIN
	EXEC SP_RENAME '[ArubaDelivery].[dbo].[ServiceExpiryNotificationHistory].ExecutionDate', 'LastExecutionDate', 'COLUMN'
END
