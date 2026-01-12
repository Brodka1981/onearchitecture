USE ArubaCommSys

SET XACT_ABORT ON
GO

BEGIN TRANSACTION



DECLARE @CompanyId INT = (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA')
DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @VatRateId INT = 1
DECLARE @PeriodTypeID INT = (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i')
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22A')



IF NOT EXISTS (SELECT 1 FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH')
BEGIN
	
	INSERT INTO [dbo].[COMM_ProductCategories]
           ([ProductCategoryCode]
           ,[Name]
           ,[ParentCategoryID]
           ,[SellerSubjectID])
     VALUES
           ('FIBER_BANDWIDTH',
            'Extra bandwidth Fibra',
            (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'),
            @CompanyId)

END



IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500')
BEGIN
	INSERT INTO COMM_Products
           (ProductCode,
            [Name],
            VatRateID,
            SellerSubjectID,
            ProductCategoryID,
            DisplayName)
     VALUES
           ('FIBER_ADDON_DOWNLOAD2500',
            'Opzione 2500/500 Mbps',
            @VatRateId,
            @CompanyId,
            (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH'),
            'Opzione 2500/500 Mbps')
END

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA')
BEGIN
	INSERT INTO COMM_Products
           (ProductCode,
            [Name],
            VatRateID,
            SellerSubjectID,
            ProductCategoryID,
            DisplayName)
     VALUES
           ('FIBER_ADDON_DOWNLOAD2500_WHITEAREA',
            'Opzione 2500/500 Mbps aree bianche',
            @VatRateId,
            @CompanyId,
            (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH'),
            'Opzione 2500/500 Mbps aree bianche')
END

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530')
BEGIN
	INSERT INTO COMM_Products
           (ProductCode,
            [Name],
            VatRateID,
            SellerSubjectID,
            ProductCategoryID,
            DisplayName)
     VALUES
           ('FIBER_ROUTER_FRITZ_5530',
            'Router FritzBox 5530 Fiber',
            @VatRateId,
            @CompanyId,
            (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_ROUTER'),
            'Router FritzBox 5530 Fiber')
END



IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'))
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'), 5906, NULL)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'))
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'), 5914, NULL)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'))
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), 5905, NULL)
END



IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500') AND ProductFeatureCode = 'AVAILABILITY_AREA')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'), 'AVAILABILITY_AREA', 'Area where service is available', 'AB', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500') AND ProductFeatureCode = 'FIBER_PROVIDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'), 'FIBER_PROVIDER', 'Provider for which product is available', 'OF', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500') AND ProductFeatureCode = 'INCLUDED_VIRTUAL_PRODUCTS')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'), 'INCLUDED_VIRTUAL_PRODUCTS', 'Product codes of included virtual products', 'FIBER_ADDON_UPLOAD500', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500') AND ProductFeatureCode = 'CART_DISPLAY_ORDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'), 'CART_DISPLAY_ORDER', 'Order in which product is displayed in cart (relative to related products)', '1', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500') AND ProductFeatureCode = 'FIBER_CHARACTERISTICS')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'), 'FIBER_CHARACTERISTICS', 'Flags representing custom characteristicts of product', 'EXTRA_DOWNLOAD;EXTRA_UPLOAD', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA') AND ProductFeatureCode = 'AVAILABILITY_AREA')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'), 'AVAILABILITY_AREA', 'Area where service is available', 'CD', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA') AND ProductFeatureCode = 'FIBER_PROVIDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'), 'FIBER_PROVIDER', 'Provider for which product is available', 'OF', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA') AND ProductFeatureCode = 'CART_DISPLAY_ORDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'), 'CART_DISPLAY_ORDER', 'Order in which product is displayed in cart (relative to related products)', '1', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA') AND ProductFeatureCode = 'FIBER_CHARACTERISTICS')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'), 'FIBER_CHARACTERISTICS', 'Flags representing custom characteristicts of product', 'EXTRA_DOWNLOAD', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ProductFeatureCode = 'FIBER_CHARACTERISTICS')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), 'FIBER_CHARACTERISTICS', 'Flags representing custom characteristicts of product', 'BASE_BANDWIDTH_INCOMPATIBLE', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ProductFeatureCode = 'FIBER_PROVIDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), 'FIBER_PROVIDER', 'Provider for which product is available', 'OF', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500') AND ProductFeatureCode = 'FIBER_CHARACTERISTICS')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'), 'FIBER_CHARACTERISTICS', 'Flags representing custom characteristicts of product', 'EXTRA_UPLOAD', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500') AND ProductFeatureCode = 'CART_DISPLAY_ORDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'), 'CART_DISPLAY_ORDER', 'Order in which product is displayed in cart (relative to related products)', '2', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ProductFeatureCode = 'CART_DISPLAY_ORDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), 'CART_DISPLAY_ORDER', 'Order in which product is displayed in cart (relative to related products)', '1', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4') AND ProductFeatureCode = 'CART_DISPLAY_ORDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'), 'CART_DISPLAY_ORDER', 'Order in which product is displayed in cart (relative to related products)', '2', 10)
END



IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500') AND PricingTypeID = 2)
BEGIN	
	INSERT INTO COMM_PriceListElements
           (Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID,
           CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy, ModifierCallback, ValidityBeginUtc, ValidityEndUtc)
      VALUES
           (4.92, 12, 1, @PeriodTypeID, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'), 1, @PriceListId,
            GETUTCDATE(), 'system', NULL, NULL, NULL, NULL, NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500') AND PricingTypeID = 3)
BEGIN	
	INSERT INTO COMM_PriceListElements
           (Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID,
           CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy, ModifierCallback, ValidityBeginUtc, ValidityEndUtc)
      VALUES
           (4.92, 12, 1, @PeriodTypeID, 3, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'), 1, @PriceListId,
            GETUTCDATE(), 'system', NULL, NULL, NULL, NULL, NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA') AND PricingTypeID = 2)
BEGIN	
	INSERT INTO COMM_PriceListElements
           (Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID,
           CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy, ModifierCallback, ValidityBeginUtc, ValidityEndUtc)
      VALUES
           (2.46, 12, 1, @PeriodTypeID, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'), 1, @PriceListId,
            GETUTCDATE(), 'system', NULL, NULL, NULL, NULL, NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA') AND PricingTypeID = 3)
BEGIN	
	INSERT INTO COMM_PriceListElements
           (Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID,
           CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy, ModifierCallback, ValidityBeginUtc, ValidityEndUtc)
      VALUES
           (2.46, 12, 1, @PeriodTypeID, 3, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'), 1, @PriceListId,
            GETUTCDATE(), 'system', NULL, NULL, NULL, NULL, NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND PricingTypeID = 2)
BEGIN	
	INSERT INTO COMM_PriceListElements
           (Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID,
           CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy, ModifierCallback, ValidityBeginUtc, ValidityEndUtc)
      VALUES
           (1.80, 12, 1, @PeriodTypeID, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), 1, @PriceListId,
            GETUTCDATE(), 'system', NULL, NULL, NULL, NULL, NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND PricingTypeID = 3)
BEGIN	
	INSERT INTO COMM_PriceListElements
           (Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID,
           CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy, ModifierCallback, ValidityBeginUtc, ValidityEndUtc)
      VALUES
           (1.80, 12, 1, @PeriodTypeID, 3, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), 1, @PriceListId,
            GETUTCDATE(), 'system', NULL, NULL, NULL, NULL, NULL)	
END



-- cleanup

DELETE FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DISCOUNTVOUCHERS') AND ProductFeatureCode = 'FIBER_ADDON_TYPE'
DELETE FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500') AND ProductFeatureCode = 'FIBER_PRODUCT_TYPE'

UPDATE COMM_Products SET ProductCategoryID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH') WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'

DELETE FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2
	AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500') 
	AND ProductCategoryBID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER')

UPDATE COMM_CatalogRules
SET ProductCategoryAID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_ROUTER'),
	ProductAID = NULL
WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 
	AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') 
	AND ProductBID IN (SELECT ProductID FROM COMM_Products WHERE ProductCode IN ('FIBER_2022_ALL','FIBER_2022_ALL_WHITEAREA','FIBER_MISE_ALL','FIBER_PRO'))
	AND MinQuantity = 1 AND MaxQuantity = 1



IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductCategoryAID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH') AND ProductCategoryBID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductCategoryAID, ProductCategoryBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH'), (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'), 0, 1)
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID)
	VALUES(@BrandId, 3, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'))
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID)
	VALUES(@BrandId, 3, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'))
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID)
	VALUES(@BrandId, 3, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'))
END



IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 3, 1)
END


IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'), 3, 1)
END


IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 3, 1)
END


IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 3, 1)
END



IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_2022_ALL') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'))
BEGIN
     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES ((SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_2022_ALL'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), 0)
END

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_2022_ALL_WHITEAREA') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'))
BEGIN
     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES ((SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_2022_ALL_WHITEAREA'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), 0)
END

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_MISE_ALL') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'))
BEGIN
     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES ((SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_MISE_ALL'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), 0)
END

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_PRO') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'))
BEGIN
     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES ((SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_PRO'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'), 0)
END



COMMIT
