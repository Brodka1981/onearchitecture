USE [ArubaConnectivityAddresses]
GO

-- ConnectionTypesPriority

UPDATE ConnectionTypesPriority
SET CoverageNotificationEnabled = 1
WHERE CoverageNotificationEnabled IS NULL

UPDATE ConnectionTypesPriority
SET CoverageNotificationEnabled = 0
WHERE [Code] = 'FW_FTTH_VULA_TI'