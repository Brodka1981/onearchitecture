Use ArubaCommSys
GO

DECLARE @BrandId int

SELECT @BrandId = BrandId FROM COMM_Brands WHERE BrandCode = 'Aruba'

INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT XYZ.ProductID, XYZ.ServerID, 3, @BrandId, null, null, null, null, null, 0
FROM (
	SELECT P.ProductID, SP.ServerID
	FROM COMM_Products P  
	inner join (select ProductID ServerID 
				from COMM_Products 
				where ProductCode in (
						'AVA1061_22D'
						, 'AVA1071_22D')
					) SP on 1=1
	WHERE P.ProductCode in (
		'LOC1'	
		, 'LOC2'
	)
) XYZ
WHERE NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = XYZ.ProductID and ProductBID = XYZ.ServerID and CatalogRuleTypeID = 3)

GO