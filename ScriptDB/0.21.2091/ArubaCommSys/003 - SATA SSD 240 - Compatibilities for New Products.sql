Use ArubaCommSys
GO

DECLARE @BrandId int
DECLARE @OldDisk int
Declare @NewDisk int

SELECT @BrandId = BrandId FROM COMM_Brands WHERE BrandCode = 'Aruba'
Select @OldDisk = ProductID FROM COMM_Products where ProductCode = 'DI22_15A'
Select @NewDisk = ProductID FROM COMM_Products where ProductCode = 'DI57_22D'

--Incompatibilità con i prodotti nuovi 

INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT @NewDisk, XYZ.ProductBID, XYZ.CatalogRuleTypeID, @BrandId, XYZ.ProductCategoryAID, XYZ.ProductCategoryBID,null,null,null,0
FROM (
	SELECT CR.ProductBID, CR.CatalogRuleTypeID, CR.ProductCategoryAID, CR.ProductCategoryBID
	FROM COMM_CatalogRules CR
	WHERE CR.ProductAID = @OldDisk
) XYZ
WHERE NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @NewDisk and ProductBID = XYZ.ProductBID and CatalogRuleTypeID = XYZ.CatalogRuleTypeID)
GO