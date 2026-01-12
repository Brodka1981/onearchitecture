USE [ArubaConnectivityAddresses]
GO

-- ConnectionTypesPriority

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ConnectionTypesPriority') AND [name] = 'CoverageNotificationEnabled')
BEGIN
	ALTER TABLE ConnectionTypesPriority ALTER COLUMN CoverageNotificationEnabled BIT NOT NULL
END