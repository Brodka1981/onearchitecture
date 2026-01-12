USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'PriceListCode')
BEGIN
	ALTER TABLE FiberServices ADD PriceListCode VARCHAR(50) NULL
END
