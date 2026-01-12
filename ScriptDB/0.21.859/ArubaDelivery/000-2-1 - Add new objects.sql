USE [ArubaDelivery]
GO

-- FiberServices

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ActivationRequestedOnUtc')
BEGIN
	ALTER TABLE FiberServices ADD ActivationRequestedOnUtc DATETIME NULL
END