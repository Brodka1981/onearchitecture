Use ArubaCommSys
GO

DECLARE @BrandId int
Declare @ProductA int
Declare @ProductB int
DECLARE @CategoryA int
DECLARE @CategoryB int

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
						,'VDS-OPENSTACK')
					) SC on 1=1
	WHERE P.ProductCode in (
		'OS23_22D'
	)
) XYZ
WHERE NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = XYZ.ProductID and ProductCategoryBID = XYZ.ProductCategoryID and CatalogRuleTypeID = 3)

--Compatibilità Sistema operativo AI Framework con i server AI-BUNDLE
Select @ProductA = ProductId from COMM_Products where ProductCode = 'OS23_22D'
Select @CategoryB = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'AI-BUNDLE'

INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT @ProductA, NULL, 2, @BrandId, NULL, @CategoryB, null, null, null, 0
WHERE NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ProductA and ProductCategoryBID = @CategoryB and CatalogRuleTypeID = 2)

GO
