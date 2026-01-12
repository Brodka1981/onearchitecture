USE ArubaCommSys
GO

SET XACT_ABORT ON
GO

BEGIN TRANSACTION


DECLARE @CompanyId INT = (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA')
DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @VatRateId INT = 1
DECLARE @PeriodTypeID INT = (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i')
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_23A')



IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500')
BEGIN
      INSERT INTO COMM_Products (
            ProductCode,
            [Name],
            VatRateID,
            SellerSubjectID,
            ProductCategoryID,
            DisplayName
      )
      VALUES (
           'FIBER_ADDON_DOWNLOAD10G_UP2500',
            'Opzione 10/2.5 Gbps',
            @VatRateId,
            @CompanyId,
            (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH'),
            'Opzione 10/2.5 Gbps'
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600')
BEGIN
	INSERT INTO COMM_Products
           (ProductCode,
            [Name],
            VatRateID,
            SellerSubjectID,
            ProductCategoryID,
            DisplayName)
     VALUES
           ('FIBER_ROUTER_ADB_AX3600',
            'Router ADB Thunder AX3600',
            @VatRateId,
            @CompanyId,
            (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_ROUTER'),
            'Router ADB Thunder AX3600')
END



IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500') AND MappingTypeID = 1)
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'), 6393, NULL)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND MappingTypeID = 1)
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), 6395, NULL)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND MappingTypeID = 6)
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (6, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), 6394, NULL)
END



IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500') AND ProductFeatureCode = 'AVAILABILITY_AREA')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'), 'AVAILABILITY_AREA', 'Area where service is available', 'AB', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500') AND ProductFeatureCode = 'FIBER_TECHNOLOGY_VARIANT')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'), 'FIBER_TECHNOLOGY_VARIANT', 'Technology variant for which product is available', 'OF_FTTH_XGSPON', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500') AND ProductFeatureCode = 'CART_DISPLAY_ORDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'), 'CART_DISPLAY_ORDER', 'Order in which product is displayed in cart (relative to related products)', '1', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500') AND ProductFeatureCode = 'FIBER_CHARACTERISTICS')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'), 'FIBER_CHARACTERISTICS', 'Flags representing custom characteristicts of product', 'EXTRA_DOWNLOAD;EXTRA_UPLOAD;XGSPON', 10)
END


IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ProductFeatureCode = 'AVAILABILITY_AREA')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), 'AVAILABILITY_AREA', 'Area where service is available', 'AB', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ProductFeatureCode = 'FIBER_CHARACTERISTICS')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), 'FIBER_CHARACTERISTICS', 'Flags representing custom characteristicts of product', 'BASE_BANDWIDTH_INCOMPATIBLE;XGSPON', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ProductFeatureCode = 'FIBER_TECHNOLOGY_VARIANT')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), 'FIBER_TECHNOLOGY_VARIANT', 'Technology variant for which product is available', 'OF_FTTH_XGSPON', 10)
END


-- enable net products if previously were disabled using rollback script
UPDATE COMM_ProductFeatures 
SET [Value] = 'AB'
WHERE ProductFeatureCode = 'AVAILABILITY_AREA' AND ProductID IN (SELECT ProductID FROM COMM_Products WHERE ProductCode IN ('FIBER_ADDON_DOWNLOAD10G_UP2500', 'FIBER_ROUTER_ADB_AX3600'))



IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500') AND PricingTypeID = 2)
BEGIN	
	INSERT INTO COMM_PriceListElements
           (Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID,
           CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy, ModifierCallback, ValidityBeginUtc, ValidityEndUtc)
      VALUES
           (19.67, 12, 1, @PeriodTypeID, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'), 1, @PriceListId,
            GETUTCDATE(), 'system', NULL, NULL, NULL, NULL, NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500') AND PricingTypeID = 3)
BEGIN	
	INSERT INTO COMM_PriceListElements
           (Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID,
           CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy, ModifierCallback, ValidityBeginUtc, ValidityEndUtc)
      VALUES
           (19.67, 12, 1, @PeriodTypeID, 3, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'), 1, @PriceListId,
            GETUTCDATE(), 'system', NULL, NULL, NULL, NULL, NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND PricingTypeID = 2)
BEGIN	
	INSERT INTO COMM_PriceListElements
           (Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID,
           CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy, ModifierCallback, ValidityBeginUtc, ValidityEndUtc)
      VALUES
           (1.80, 12, 1, @PeriodTypeID, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), 1, @PriceListId,
            GETUTCDATE(), 'system', NULL, NULL, NULL, NULL, NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND PricingTypeID = 3)
BEGIN	
	INSERT INTO COMM_PriceListElements
           (Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID,
           CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy, ModifierCallback, ValidityBeginUtc, ValidityEndUtc)
      VALUES
           (1.80, 12, 1, @PeriodTypeID, 3, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), 1, @PriceListId,
            GETUTCDATE(), 'system', NULL, NULL, NULL, NULL, NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND PricingTypeID = 1)
BEGIN	
	INSERT INTO COMM_PriceListElements
           (Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID,
           CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy, ModifierCallback, ValidityBeginUtc, ValidityEndUtc)
      VALUES
           (245.82, 12, 1, @PeriodTypeID, 1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), 1, @PriceListId,
            GETUTCDATE(), 'system', NULL, NULL, NULL, NULL, NULL)	
END



-- cleanup

UPDATE COMM_ProductFeatures
SET [Value] = '2'
WHERE ProductFeatureCode = 'CART_DISPLAY_ORDER' AND ProductID IN (SELECT ProductID FROM COMM_Products WHERE ProductCode IN ('FIBER_ADDON_DOWNLOAD2500', 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA', 'FIBER_ADDON_DOWNLOAD2500_UP1000'))

UPDATE COMM_ProductFeatures
SET [Value] = '3'
WHERE ProductFeatureCode = 'CART_DISPLAY_ORDER' AND ProductID IN (SELECT ProductID FROM COMM_Products WHERE ProductCode IN ('FIBER_ADDON_UPLOAD500', 'FIBER_ADDON_UPLOAD1000'))

-- DELETE FROM COMM_ProductFeatures WHERE ProductFeatureCode = 'INCLUDED_VIRTUAL_PRODUCTS'
-- DELETE FROM COMM_ProductFeatures WHERE ProductFeatureCode = 'FIBER_PRODUCT_TYPE' AND [Value] = 'FIBER_BANDWIDTH'

UPDATE COMM_Products SET ProductCategoryID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH') WHERE ProductCategoryID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH_DOWNLOAD2500')

UPDATE COMM_CatalogRules
SET ProductCategoryAID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH')
WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 
	AND ProductAID IS NULL 
	AND ProductCategoryAID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH_DOWNLOAD2500')
	AND ProductBID IN (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL')
	AND ProductCategoryBID IS NULL
	AND MinQuantity = 1 AND MaxQuantity = 1

UPDATE COMM_CatalogRules
SET ProductCategoryAID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_ROUTER'),
    ProductAID = NULL
WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 
	AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') 
	AND ProductCategoryAID IS NULL
	AND ProductBID IN (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL')
	AND ProductCategoryBID IS NULL
	AND MinQuantity = 1 AND MaxQuantity = 1

DELETE FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH_DOWNLOAD2500'

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID)
	VALUES(@BrandId, 3, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'))
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID)
	VALUES(@BrandId, 3, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'))
END



IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID)
	VALUES(@BrandId, 3, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'))
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID)
	VALUES(@BrandId, 3, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'))
END


IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID)
	VALUES(@BrandId, 3, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'))
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID)
	VALUES(@BrandId, 3, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'))
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID)
	VALUES(@BrandId, 3, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'))
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID)
	VALUES(@BrandId, 3, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'))
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID)
	VALUES(@BrandId, 3, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'))
END



IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 3, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND PricingTypeID = 1)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 1, 163.85)
END


IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 3, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND PricingTypeID = 1)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 1, 163.85)
END


IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'), 3, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 1)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'), 1, 81.88)
END


IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 3, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND PricingTypeID = 1)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 1, 163.85)
END



IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_2022_ALL') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'))
BEGIN
     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES ((SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_2022_ALL'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), 0)
END

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_MISE_ALL') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'))
BEGIN
     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES ((SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_MISE_ALL'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), 0)
END

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_MISE_XL') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'))
BEGIN
     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES ((SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_MISE_XL'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), 0)
END

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_PRO') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'))
BEGIN
     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES ((SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_PRO'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'), 0)
END



-- speed description cleanup + xgspon speeds

UPDATE COMM_ProductFeatures SET ProductFeatureCode = 'FIBER_SPEED_UP_OPT_OF_FTTH_AB' WHERE ProductFeatureCode = 'FIBER_SPEED_UP_OPT_OF'
UPDATE COMM_ProductFeatures SET ProductFeatureCode = 'FIBER_SPEED_UP_OPT_FW_FTTH' WHERE ProductFeatureCode = 'FIBER_SPEED_UP_OPT_FW'
UPDATE COMM_ProductFeatures SET ProductFeatureCode = 'FIBER_SPEED_UP_STD_OF_FTTH_AB' WHERE ProductFeatureCode = 'FIBER_SPEED_UP_STD_OF_AB'
UPDATE COMM_ProductFeatures SET ProductFeatureCode = 'FIBER_SPEED_UP_STD_OF_FTTH_CD' WHERE ProductFeatureCode = 'FIBER_SPEED_UP_STD_OF_CD'
UPDATE COMM_ProductFeatures SET ProductFeatureCode = 'FIBER_SPEED_UP_STD_OF_FTTH' WHERE ProductFeatureCode = 'FIBER_SPEED_UP_STD_OF'
UPDATE COMM_ProductFeatures SET ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW_FTTH' WHERE ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW'
UPDATE COMM_ProductFeatures SET ProductFeatureCode = 'FIBER_SPEED_UP_OPT_OF_FTTH_AB' WHERE ProductFeatureCode = 'FIBER_SPEED_UP_OPT_OF_AB'

UPDATE COMM_ProductFeatures SET ProductFeatureCode = 'FIBER_SPEED_UP_OPT' WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022') AND ProductFeatureCode = 'FIBER_SPEED_UP_OPT_OF_FTTH_AB'
UPDATE COMM_ProductFeatures SET ProductFeatureCode = 'FIBER_SPEED_UP_OPT' WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND ProductFeatureCode = 'FIBER_SPEED_UP_OPT_OF_FTTH_AB'
UPDATE COMM_ProductFeatures SET ProductFeatureCode = 'FIBER_SPEED_UP_STD' WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_OF_FTTH_AB'
UPDATE COMM_ProductFeatures SET ProductFeatureCode = 'FIBER_SPEED_UP_STD' WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_OF_FTTH_AB'
DELETE FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW_FTTH'
DELETE FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW_FTTH'
UPDATE COMM_ProductFeatures SET ProductFeatureCode = 'FIBER_SPEED_UP_STD' WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_OF_FTTH'


IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_OPT_OF_FTTH_XGSPON')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022'), 'FIBER_SPEED_DOWN_OPT_OF_FTTH_XGSPON', 'Maximum available download speed description', '10000', 30)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_OPT_OF_FTTH_XGSPON')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 'FIBER_SPEED_DOWN_OPT_OF_FTTH_XGSPON', 'Maximum available download speed description', '10000', 30)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_OPT_OF_FTTH_XGSPON')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 'FIBER_SPEED_DOWN_OPT_OF_FTTH_XGSPON', 'Maximum available download speed description', '10000', 30)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND ProductFeatureCode = 'FIBER_SPEED_UP_OPT_OF_FTTH_XGSPON')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 'FIBER_SPEED_UP_OPT_OF_FTTH_XGSPON', 'Maximum available upload speed description', '500', 30)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_OPT_OF_FTTH_XGSPON')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 'FIBER_SPEED_DOWN_OPT_OF_FTTH_XGSPON', 'Maximum available download speed description', '10000', 30)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND ProductFeatureCode = 'FIBER_SPEED_UP_OPT_OF_FTTH_XGSPON')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 'FIBER_SPEED_UP_OPT_OF_FTTH_XGSPON', 'Maximum available upload speed description', '500', 30)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_OPT_OF_FTTH_XGSPON')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'), 'FIBER_SPEED_DOWN_OPT_OF_FTTH_XGSPON', 'Maximum available download speed description', '10000', 30)
END



IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500_LAUNCH')
BEGIN
      INSERT INTO COMM_Discounts (
            DiscountCode,
            DiscountDescription,
            BrandID,
            PriceListID,
            ProductID,
            PricingTypeID,
            Context,
            Discount,
            BehaviourType,
            ProductIdDiscount,
            ApplyDuration,
            ValidityBeginUtc,
            ValidityEndUtc,
            RecurringApplicabilityDuration
      )
      VALUES (
            'FIBER_ADDON_DOWNLOAD10G_UP2500_LAUNCH',
            'Launch promo for Opzione 10/2.5 Gbps',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'),
            2,
            NULL,
            9.83,
            1,
            NULL,
            NULL,
            GETUTCDATE(),
            '2023-10-30 23:00',
            NULL
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500_LAUNCH_RENEW')
BEGIN
      INSERT INTO COMM_Discounts (
            DiscountCode,
            DiscountDescription,
            BrandID,
            PriceListID,
            ProductID,
            PricingTypeID,
            Context,
            Discount,
            BehaviourType,
            ProductIdDiscount,
            ApplyDuration,
            ValidityBeginUtc,
            ValidityEndUtc,
            RecurringApplicabilityDuration
      )
      VALUES (
            'FIBER_ADDON_DOWNLOAD10G_UP2500_LAUNCH_RENEW',
            'Launch promo for Opzione 10/2.5 Gbps',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'),
            3,
            'FIBER_ADDON_DOWNLOAD10G_UP2500_LAUNCH',
            9.83,
            1,
            NULL,
            NULL,
            GETUTCDATE(),
            NULL,
            NULL
      )
END



COMMIT
