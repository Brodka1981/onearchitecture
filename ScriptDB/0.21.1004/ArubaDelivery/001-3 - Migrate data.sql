USE [ArubaDelivery]
GO

UPDATE FiberServices
SET PriceListCode = 'CONNECTIVITY_21B'
WHERE PriceListCode IS NULL
