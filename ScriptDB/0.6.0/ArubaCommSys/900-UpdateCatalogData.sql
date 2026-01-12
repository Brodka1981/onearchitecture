USE ArubaCommSys

SET XACT_ABORT ON
BEGIN TRANSACTION

UPDATE dbo.COMM_CatalogRules
SET Locked = 1
WHERE CatalogRuleTypeID = 2 
	AND ProductBID = (SELECT ProductID FROM dbo.COMM_Products WHERE ProductCode = 'BASIC2_2') 
	AND ProductCategoryAID = (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'HDD-UPG')

UPDATE dbo.COMM_CatalogRules
SET Locked = 1
WHERE CatalogRuleTypeID = 2
	AND ProductCategoryAID = (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'FW')
	AND ProductCategoryBID = (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'STANDARD')

UPDATE dbo.COMM_CatalogRules
SET Locked = 1
WHERE CatalogRuleTypeID = 2
	AND ProductCategoryAID = (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'FW')
	AND ProductCategoryBID = (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'PROFESSIONAL')

UPDATE dbo.COMM_CatalogRules
SET Locked = 1
WHERE CatalogRuleTypeID = 2
	AND ProductCategoryAID = (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'SW')
	AND ProductCategoryBID = (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'PROFESSIONAL')

UPDATE dbo.COMM_CatalogRules
SET Locked = 1
WHERE CatalogRuleTypeID = 2
	AND ProductCategoryAID = (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'HDDACC')
	AND ProductCategoryBID = (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'SERVER')

UPDATE dbo.COMM_CatalogRules
SET Locked = 1
WHERE CatalogRuleTypeID = 2 
	AND ProductAID = (SELECT ProductID FROM dbo.COMM_Products WHERE ProductCode = 'DX1') 
	AND ProductCategoryBID = (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'SERVER')

UPDATE dbo.COMM_CatalogRules
SET Locked = 1
WHERE CatalogRuleTypeID = 2 
	AND ProductAID = (SELECT ProductID FROM dbo.COMM_Products WHERE ProductCode = 'DX2') 
	AND ProductCategoryBID = (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'SERVER')

UPDATE dbo.COMM_CatalogRules
SET Locked = 1
WHERE CatalogRuleTypeID = 2 
	AND ProductAID = (SELECT ProductID FROM dbo.COMM_Products WHERE ProductCode = 'DX3') 
	AND ProductCategoryBID = (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'SERVER')

COMMIT