USE [ArubaDelivery]
GO

-- FiberServices

IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'IX_FiberServices_OFResourceId')
BEGIN
	DROP INDEX IX_FiberServices_OFResourceId ON FiberServices
END