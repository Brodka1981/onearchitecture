USE [ArubaDelivery]
GO

-- FiberServiceWorkOrders

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceWorkOrders') AND [name] = 'OFServiceId')
BEGIN
	ALTER TABLE FiberServiceWorkOrders ADD OFServiceId VARCHAR(50) NULL
END