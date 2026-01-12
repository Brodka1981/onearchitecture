USE [ArubaConnectivityAddresses]
GO

-- ConnectionTypesPriority

UPDATE ConnectionTypesPriority
SET [Enabled] = 1
WHERE [Code] = 'FW_FTTH_VULA_TI'