USE ArubaCommSys
GO

UPDATE COMM_PriceListElements
SET ValidityEndUtc = '2020-01-01'
WHERE PriceListElementID IN (SELECT PLE.PriceListElementID
							FROM COMM_PriceListElements PLE
							JOIN COMM_PriceLists PL ON PL.PriceListID = PLE.PriceListID
							JOIN COMM_Products P ON P.ProductID = PLE.ProductID
							WHERE PL.PriceListCode='CONNECTIVITY_19A' AND PLE.PricingTypeID IN (4, 7) AND P.ProductCode IN ('FIBER_BASE', 'FIBER_SUPER'))
