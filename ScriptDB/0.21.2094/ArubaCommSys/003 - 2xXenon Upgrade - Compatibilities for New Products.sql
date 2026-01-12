Use ArubaCommSys
GO

DECLARE @BrandId int
DECLARE @OldCPU int
Declare @NewCPU int
Declare @Server int

SELECT @BrandId = BrandId FROM COMM_Brands WHERE BrandCode = 'Aruba'
Select @OldCPU = ProductID FROM COMM_Products where ProductCode = 'CP62_22D'
Select @NewCPU = ProductID FROM COMM_Products where ProductCode = 'CP68_22D'
Select @Server = ProductId FROM COMM_Products where ProductCode = 'AVI103_22D'

--Incompatibilità con i prodotti nuovi 

INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT @NewCPU, XYZ.ProductBID, XYZ.CatalogRuleTypeID, @BrandId, XYZ.ProductCategoryAID, XYZ.ProductCategoryBID, null, null, null, 0
FROM (
	SELECT CR.ProductBID, CR.CatalogRuleTypeID, CR.ProductCategoryAID, CR.ProductCategoryBID
	FROM COMM_CatalogRules CR
	WHERE CR.ProductAID = @OldCPU
) XYZ
WHERE NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @NewCPU and ProductBID = XYZ.ProductBID and CatalogRuleTypeID = XYZ.CatalogRuleTypeID)

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @NewCPU and ProductBID = @Server and CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO COMM_CatalogRules ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	Values(@NewCPU, @Server, 3, @BrandId, null, null, null, null, null, 0)
END

GO