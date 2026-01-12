USE [ArubaCommSys]
GO


-- COMM_ProductFeatures

DELETE
FROM COMM_ProductFeatures 
WHERE ProductFeatureCode = 'INCLUDED_VIRTUAL_PRODUCTS'


DELETE PF
FROM COMM_ProductFeatures PF
JOIN COMM_Products P ON P.ProductID = PF.ProductID
WHERE PF.ProductFeatureCode = 'AVAILABILITY_AREA' AND P.ProductCode IN ('FIBER_MISE_ALL', 'FIBER_MISE_XL')


UPDATE PF
SET PF.[Value] = (CASE WHEN LEN(PF.[Value]) > 0 THEN PF.[Value] + ';' ELSE '' END) + 'INTERNAL_PRODUCT'
FROM COMM_ProductFeatures PF
JOIN COMM_Products P ON P.ProductID = PF.ProductID
WHERE PF.ProductFeatureCode = 'FIBER_CHARACTERISTICS' AND P.ProductCode IN ('FIBER_MISE_ALL', 'FIBER_MISE_XL')
    AND CHARINDEX('INTERNAL_PRODUCT', PF.[Value]) = 0