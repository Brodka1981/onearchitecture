USE [ArubaConnectivityAddresses]
GO

-- ConnectionTypesPriority

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ConnectionTypesPriority')
BEGIN

	DROP TABLE ConnectionTypesPriority

END