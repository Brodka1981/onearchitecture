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
						,'VDS-OPENSTACK'
						,'MCISERVER')
					) SC on 1=1
	WHERE P.ProductCode in (
		'OS25_22D'
	)
) XYZ
WHERE NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = XYZ.ProductID and ProductCategoryBID = XYZ.ProductCategoryID and CatalogRuleTypeID = 3)

--Compatibilità Sistemi operativi OS-Liqo con i server AI-BUNDLE

Select @CategoryA = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'OS-Liqo'
Select @CategoryB = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'AI-BUNDLE'

INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT NULL, NULL, 2, @BrandId, @CategoryA, @CategoryB, null, null, null, 0
WHERE NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductCategoryAID = @CategoryA and ProductCategoryBID = @CategoryB and CatalogRuleTypeID = 2)

--Compatibilità Sistema operativo Liqo con i server AI-BUNDLE
Select @ProductA = ProductId from COMM_Products where ProductCode = 'OS25_22D'
Select @CategoryB = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'AI-BUNDLE'

INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT @ProductA, NULL, 2, @BrandId, NULL, @CategoryB, null, null, null, 0
WHERE NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ProductA and ProductCategoryBID = @CategoryB and CatalogRuleTypeID = 2)

--Incompatibilità Sistema operativo Liqo con i server AI-A108 ed AI-A110
INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT @ProductA, P.ProductID, 3, @BrandId, NULL, null, null, null, null, 0
FROM COMM_Products P WHERE ProductCode in ('AIA108_22D', 'AIA110_22D')
AND NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ProductA and ProductBID = P.ProductID and CatalogRuleTypeID = 3)

GO
