Use ArubaCommSys
GO

DECLARE @Brand int
DECLARE @PriceList int

SELECT @Brand = BrandID FROM COMM_Brands WHERE BrandCode = 'Aruba'
SELECT @PriceList = PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'DCSERVICE_22D'

INSERT INTO COMM_PriceModifierRules(BrandId, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
SELECT @Brand, @PriceList, P.ProductID, 2, 0.0, 'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.MinCoreWinServerLicenseModifier'
FROM COMM_Products P
WHERE P.ProductCode in ('OSW10_22D', 'OSW11_22D')
AND NOT EXISTS (Select 1 FROM COMM_PriceModifierRules WHERE ProductID = P.ProductID AND PricingTypeID = 2 AND PriceListID = @PriceList)

GO
