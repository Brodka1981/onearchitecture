Use ArubaCommSys
GO

DECLARE @BrandId int
DECLARE @ProductA int
DECLARE @ProductB int
DECLARE @CategoryB int

SELECT @BrandId = BrandId FROM COMM_Brands WHERE BrandCode = 'Aruba'

--Incompatibilità dei nuovi tagli di Indirizzi IP addizionali con i server VDS

Select @ProductA = ProductID from COMM_Products where ProductCode = 'IP_22D_6'
Select @ProductB = ProductID from COMM_Products where ProductCode = 'VDS1_22D'

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ProductA and ProductBID = @ProductB and CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	VALUES (@ProductA, @ProductB, 3, @BrandId, null, null, null, null, null, 0)
END

Select @ProductA = ProductID from COMM_Products where ProductCode = 'IP_22D_8'

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ProductA and ProductBID = @ProductB and CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	VALUES (@ProductA, @ProductB, 3, @BrandId, null, null, null, null, null, 0)
END


--Compatibilità con i nuovi tagli di Indirizzi IP addizionali per i server AI-Bundle

Select @ProductA = ProductID from COMM_Products where ProductCode = 'IP_22D_6'
Select @CategoryB = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'AI-BUNDLE'

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ProductA and ProductCategoryBID = @CategoryB and CatalogRuleTypeID = 2)
BEGIN
	INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	VALUES (@ProductA, null, 2, @BrandId, null, @CategoryB, null, null, null, 0)
END

Select @ProductA = ProductID from COMM_Products where ProductCode = 'IP_22D_8'

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ProductA and ProductCategoryBID = @CategoryB and CatalogRuleTypeID = 2)
BEGIN
	INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	VALUES (@ProductA, null, 2, @BrandId, null, @CategoryB, null, null, null, 0)
END

--Rimozione incompatibilità con i nuovi tagli di Indirizzi IP addizionali ed il server housing

Select @ProductA = ProductID from COMM_Products where ProductCode = 'IP_22D_6'
Select @ProductB = ProductID from COMM_Products where ProductCode = 'HOUSING22C'

IF EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ProductA and ProductBID = @ProductB and CatalogRuleTypeID = 3)
BEGIN
	DELETE FROM COMM_CatalogRules WHERE ProductAID = @ProductA and ProductBID = @ProductB and CatalogRuleTypeID = 3
END

Select @ProductA = ProductID from COMM_Products where ProductCode = 'IP_22D_8'

IF EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ProductA and ProductBID = @ProductB and CatalogRuleTypeID = 3)
BEGIN
	DELETE FROM COMM_CatalogRules WHERE ProductAID = @ProductA and ProductBID = @ProductB and CatalogRuleTypeID = 3
END
GO
