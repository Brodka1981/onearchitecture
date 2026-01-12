use ArubaCommSys
go

SET XACT_ABORT ON
BEGIN TRAN

DECLARE @BrandID INT;
SELECT @BrandID = BrandId FROM [dbo].[COMM_Brands] WHERE Name = 'Aruba' AND OwnerSubjectID = 1

IF NOT EXISTS (SELECT TOP 1 1 AS 'X' 
		FROM [dbo].[COMM_CatalogRules] 
		WHERE [CatalogRuleTypeID] = (3) 
		AND [ProductAID] = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'SW5_15A' AND SellerSubjectID = 1) 
		AND [ProductBID] is NULL
		AND [ProductCategoryAID] is NULL
		AND [ProductCategoryBID] = (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'STANDARD' AND SellerSubjectID = 1) AND [MinQuantity] is NULL AND [MaxQuantity] is NULL AND [BrandID] = @BrandID) 
	
	INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier], [Locked]) 
	VALUES((SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'SW5_15A' AND SellerSubjectID = 1), (NULL), 3, @BrandID, (NULL), (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'STANDARD' AND SellerSubjectID = 1), NULL, NULL, NULL, 0)

IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE [CatalogRuleTypeID] = (3) AND [ProductAID] = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'SW6_15A' AND SellerSubjectID = 1) AND [ProductBID] is NULL AND [ProductCategoryAID] is NULL AND [ProductCategoryBID] = (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'STANDARD' AND SellerSubjectID = 1) AND [MinQuantity] is NULL AND [MaxQuantity] is NULL AND [BrandID] = @BrandID) INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier], [Locked]) VALUES((SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'SW6_15A' AND SellerSubjectID = 1), (NULL), 3, @BrandID, (NULL), (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'STANDARD' AND SellerSubjectID = 1), NULL, NULL, NULL, 0)

go
--rollback
COMMIT

go