Use ArubaCommSys
GO

DECLARE @BrandId int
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
		'OS10_22D'	
		, 'OS11_22D'	
		, 'OS12_22D'	
		, 'OSW10_22D'
		, 'OSW11_22D'
		, 'OS13_22D'	
		, 'DI56_22D'
	)
) XYZ
WHERE NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = XYZ.ProductID and ProductCategoryBID = XYZ.ProductCategoryID and CatalogRuleTypeID = 3)


--Incompatibilità licenze desktop remoto con i server AI-BUNDLE

Select @CategoryA = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'OSL'
Select @CategoryB = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'AI-BUNDLE'

INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT NULL, NULL, 3, @BrandId, @CategoryA, @CategoryB, null, null, null, 0
WHERE NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductCategoryAID = @CategoryA and ProductCategoryBID = @CategoryB and CatalogRuleTypeID = 3)


--Incompatibilità PLESK con i server AI-BUNDLE

Select @CategoryB = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'AI-BUNDLE'

INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT NULL, NULL, 3, @BrandId, PC.ProductCategoryID, @CategoryB, null, null, null, 0
FROM COMM_ProductCategories PC WHERE PC.ProductCategoryCode in ('PSK', 'PSKM', 'PSKLP_15A')
AND NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductCategoryAID = PC.ProductCategoryID and ProductCategoryBID = @CategoryB and CatalogRuleTypeID = 3)

--Compatibilità Memorie Flash con i server AI-BUNDLE

Select @CategoryA = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'FLASH'
Select @CategoryB = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'AI-BUNDLE'

INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT NULL, NULL, 2, @BrandId, @CategoryA, @CategoryB, null, null, null, 0
WHERE NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductCategoryAID = @CategoryA and ProductCategoryBID = @CategoryB and CatalogRuleTypeID = 2)


--Compatibilità Connettività server AI-Bundle

Select @CategoryA = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'BANDE'
Select @CategoryB = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'AI-BUNDLE'

INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT NULL, NULL, 2, @BrandId, @CategoryA, @CategoryB, null, null, null, 0
WHERE NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductCategoryAID = @CategoryA and ProductCategoryBID = @CategoryB and CatalogRuleTypeID = 2)

/*
--Compatibilità location server AI-Bundle

Select @CategoryA = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'LOCATION'
Select @CategoryB = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'AI-BUNDLE'

INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT NULL, NULL, 2, @BrandId, @CategoryA, @CategoryB, null, null, null, 0
WHERE NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductCategoryAID = @CategoryA and ProductCategoryBID = @CategoryB and CatalogRuleTypeID = 2)
*/

--Compatibilità Sistemi Operativi ed indirizzi IP con server AI-Bundle

Select @CategoryB = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'AI-BUNDLE'

INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT P.ProductID, NULL, 2, @BrandId, null, @CategoryB, null, null, null, 0
FROM COMM_Products P
WHERE P.ProductCode in (
		'OS10_22D'	
		, 'OS11_22D'	
		, 'OS12_22D'	
		, 'OSW10_22D'
		, 'OSW11_22D'
		, 'OS13_22D'
		, 'IP2_22D'
		, 'IP_22D_1'
		, 'IP_22D_2'
		, 'IP_22D_3'
		, 'IP_22D_4')	
AND NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = P.ProductID and ProductCategoryBID = @CategoryB and CatalogRuleTypeID = 2)

GO
