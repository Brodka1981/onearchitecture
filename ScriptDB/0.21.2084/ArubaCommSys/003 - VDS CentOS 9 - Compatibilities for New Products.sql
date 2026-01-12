Use ArubaCommSys
GO

DECLARE @BrandId int

SELECT @BrandId = BrandId FROM COMM_Brands WHERE BrandCode = 'Aruba'


--Incompatibilità con i prodotti nuovi per i server non AI-Bundle

INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT XYZ.ProductID, NULL,3,@BrandId,null, XYZ.ProductCategoryID,null,null,null,0
FROM (
	SELECT P.ProductID, SC.ProductCategoryID 
	FROM COMM_Products P  
	inner join (select ProductCategoryID 
				from COMM_ProductCategories 
				where ParentCategoryID = (select ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'SERVER') 
					and ProductCategoryCode in (
						'BASIC'
						,'STANDARD'
						,'PROFESSIONAL'
						,'STORAGE'
						,'ADVANCED'
						,'AI-BUNDLE')
					) SC on 1=1
	WHERE P.ProductCode in (
		'VDSOS9_22D'
	)
) XYZ
WHERE NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = XYZ.ProductID and ProductCategoryBID = XYZ.ProductCategoryID and CatalogRuleTypeID = 3)
GO