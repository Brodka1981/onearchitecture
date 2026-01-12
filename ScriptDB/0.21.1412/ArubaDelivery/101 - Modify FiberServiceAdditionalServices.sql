USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAdditionalServices') AND [name] = 'PriceListCode')
BEGIN
    ALTER TABLE FiberServiceAdditionalServices ADD PriceListCode VARCHAR(50) NULL
END