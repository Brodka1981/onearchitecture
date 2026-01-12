USE [ArubaCommSys]
GO


SET XACT_ABORT ON
GO

BEGIN TRANSACTION


DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24D')

UPDATE COMM_PriceListElements
SET ValidityEndUtc = CAST(GETDATE() AS DATE)
WHERE PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND PricingTypeID = 2

UPDATE COMM_PriceListElements
SET ValidityEndUtc = CAST(GETDATE() AS DATE)
WHERE PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO') AND PricingTypeID = 2

COMMIT