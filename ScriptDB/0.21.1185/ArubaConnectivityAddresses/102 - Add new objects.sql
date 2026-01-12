USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ConnectionTypesPriority

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ConnectionTypesPriority') AND [name] = 'CoverageNotificationEnabled')
BEGIN
	ALTER TABLE ConnectionTypesPriority ADD CoverageNotificationEnabled BIT NULL
END


-- ImportLogs

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ImportLogs') AND [name] = 'Remarks')
BEGIN
	ALTER TABLE ImportLogs ADD Remarks NVARCHAR(MAX) NULL
END
