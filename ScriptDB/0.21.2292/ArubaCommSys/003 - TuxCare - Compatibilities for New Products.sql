Use ArubaCommSys
GO

DECLARE @BrandId int
DECLARE @CategoryA int
DECLARE @CategoryB int

SELECT @BrandId = BrandId FROM COMM_Brands WHERE BrandCode = 'Aruba'

--Compatibilità Licenze PLESK con Licenze ELS TuxCare

Select @CategoryA = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'PSKELS'
Select @CategoryB = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'SERVER'

INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT NULL, NULL, 2, @BrandId, @CategoryA, @CategoryB, null, null, null, 0
WHERE NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductCategoryAID = @CategoryA and ProductCategoryBID = @CategoryB and CatalogRuleTypeID = 2)

GO