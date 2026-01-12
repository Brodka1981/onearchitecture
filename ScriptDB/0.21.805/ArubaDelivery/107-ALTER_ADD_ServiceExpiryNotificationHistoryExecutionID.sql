USE [ArubaDelivery]

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ServiceExpiryNotificationHistoryDetail' AND COLUMN_NAME = 'ServiceExpiryNotificationHistoryExecutionID')
BEGIN

	ALTER TABLE [ArubaDelivery].[dbo].[ServiceExpiryNotificationHistoryDetail] ADD ServiceExpiryNotificationHistoryExecutionID INT;
END