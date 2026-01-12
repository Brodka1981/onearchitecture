USE ArubaCommSys

SET XACT_ABORT ON
GO

BEGIN TRANSACTION

DECLARE @CompanyId INT = (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA')
DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @PeriodTypeId INT = (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i')
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22A')
DECLARE @FiberCategoryId INT = (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER')



IF NOT EXISTS (SELECT 1 FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH_DOWNLOAD2500')
BEGIN
	
	INSERT INTO [dbo].[COMM_ProductCategories]
           ([ProductCategoryCode]
           ,[Name]
           ,[ParentCategoryID]
           ,[SellerSubjectID])
     VALUES
           ('FIBER_BANDWIDTH_DOWNLOAD2500',
            'Extra bandwidth 2500/500 Mbps Fibra',
            (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH'),
            @CompanyId)

END


UPDATE COMM_Products
SET ProductCategoryID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH_DOWNLOAD2500')
WHERE ProductCode IN ('FIBER_ADDON_DOWNLOAD2500', 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA')


IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500') AND ProductFeatureCode = 'FIBER_PRODUCT_TYPE')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'),
            'FIBER_PRODUCT_TYPE',
            'Type of fiber product',
            'FIBER_BANDWIDTH',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA') AND ProductFeatureCode = 'FIBER_PRODUCT_TYPE')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'),
            'FIBER_PRODUCT_TYPE',
            'Type of fiber product',
            'FIBER_BANDWIDTH',
            10
      )
END

---------------------------------------------------------------------------------------------------
-- COMM_Products
---------------------------------------------------------------------------------------------------

-- IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL')
-- BEGIN

--       INSERT INTO COMM_Products (
--             ProductCode,
--             [Name],
--             VatRateID,
--             SellerSubjectID,
--             ProductCategoryID,
--             DisplayName
--       )
--       SELECT
--             'FIBER_PRO_XL',
--             'Fibra Aruba PRO XL',
--             VatRateID,
--             SellerSubjectID,
--             ProductCategoryID,
--             'Fibra Aruba PRO XL'
--       FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'

-- END

--

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL')
BEGIN

      INSERT INTO COMM_Products (
            ProductCode,
            [Name],
            VatRateID,
            SellerSubjectID,
            ProductCategoryID,
            DisplayName
      )
      SELECT
            'FIBER_MISE_XL',
            'Fibra Aruba PRO XL MISE',
            VatRateID,
            SellerSubjectID,
            ProductCategoryID,
            'Fibra Aruba PRO XL'
      FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'

END


---------------------------------------------------------------------------------------------------
-- COMM_ProductTechnorailSingleMappings
---------------------------------------------------------------------------------------------------

-- IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'))
-- BEGIN

--       INSERT INTO COMM_ProductTechnorailSingleMappings (
--             MappingTypeID,
--             ProductID,
--             TechnorailID
--       )
--       VALUES (
--             1,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             6103
--       )

-- END

--

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'))
BEGIN

      INSERT INTO COMM_ProductTechnorailSingleMappings (
            MappingTypeID,
            ProductID,
            TechnorailID
      )
      VALUES (
            1,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            6104
      )

END


---------------------------------------------------------------------------------------------------
-- COMM_PriceListElements
---------------------------------------------------------------------------------------------------

-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL') AND PricingTypeID = 2)
-- BEGIN

--       INSERT INTO COMM_PriceListElements (
--             Price,
--             MaxDurationPeriods,
--             DurationPeriods,
--             PeriodTypeID,
--             PricingTypeID,
--             ProductID,
--             StatusID,
--             PriceListID,
--             CreatedOnUtc,
--             CreatedBy
--       )
--       VALUES (
--             55.50,
--             12,
--             1,
--             @PeriodTypeId,
--             2,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             1,
--             @PriceListId,
--             GETUTCDATE(),
--             'system'
--       )

-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL') AND PricingTypeID = 3)
-- BEGIN

--       INSERT INTO COMM_PriceListElements (
--             Price,
--             MaxDurationPeriods,
--             DurationPeriods,
--             PeriodTypeID,
--             PricingTypeID,
--             ProductID,
--             StatusID,
--             PriceListID,
--             CreatedOnUtc,
--             CreatedBy
--       )
--       VALUES (
--             55.50,
--             12,
--             1,
--             @PeriodTypeId,
--             3,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             1,
--             @PriceListId,
--             GETUTCDATE(),
--             'system'
--       )

-- END

--

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 2)
BEGIN

      INSERT INTO COMM_PriceListElements (
            Price,
            MaxDurationPeriods,
            DurationPeriods,
            PeriodTypeID,
            PricingTypeID,
            ProductID,
            StatusID,
            PriceListID,
            CreatedOnUtc,
            CreatedBy
      )
      VALUES (
            55.50,
            12,
            1,
            @PeriodTypeId,
            2,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            1,
            @PriceListId,
            GETUTCDATE(),
            'system'
      )

END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 3)
BEGIN

      INSERT INTO COMM_PriceListElements (
            Price,
            MaxDurationPeriods,
            DurationPeriods,
            PeriodTypeID,
            PricingTypeID,
            ProductID,
            StatusID,
            PriceListID,
            CreatedOnUtc,
            CreatedBy
      )
      VALUES (
            55.50,
            12,
            1,
            @PeriodTypeId,
            3,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            1,
            @PriceListId,
            GETUTCDATE(),
            'system'
      )

END


---------------------------------------------------------------------------------------------------
-- COMM_BaseConfigurations and COMM_BaseConfigurationsProducts
---------------------------------------------------------------------------------------------------

DECLARE @NewBaseConfigId INT

-- IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_PRO_XL')
-- BEGIN

--       INSERT INTO COMM_BaseConfigurations (
--             BrandID,
--             CategoryID,
--             [Name],
--             DisplayName,
--             MainProductCode
--       )
--       VALUES (
--             @BrandId,
--             @FiberCategoryId,
--             'Fibra Aruba PRO XL',
--             'Fibra Aruba PRO XL',
--             'FIBER_PRO_XL'
--       )

--       SET @NewBaseConfigId = SCOPE_IDENTITY()

--       INSERT INTO COMM_BaseConfigurationsProducts (
--             BaseConfigurationID,
--             ProductID,
--             Quantity
--       )
--       VALUES (
--             @NewBaseConfigId,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'),
--             1
--       )

--       INSERT INTO COMM_BaseConfigurationsProducts (
--             BaseConfigurationID,
--             ProductID,
--             Quantity
--       )
--       VALUES (
--             @NewBaseConfigId,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'),
--             1
--       )

--       INSERT INTO COMM_BaseConfigurationsProducts (
--             BaseConfigurationID,
--             ProductID,
--             Quantity
--       )
--       VALUES (
--             @NewBaseConfigId,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'),
--             1
--       )

--       INSERT INTO COMM_BaseConfigurationsProducts (
--             BaseConfigurationID,
--             ProductID,
--             Quantity
--       )
--       VALUES (
--             @NewBaseConfigId,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'),
--             1
--       )

--       INSERT INTO COMM_BaseConfigurationsProducts (
--             BaseConfigurationID,
--             ProductID,
--             Quantity
--       )
--       VALUES (
--             @NewBaseConfigId,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'),
--             1
--       )

-- END

--

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_MISE_XL')
BEGIN

      INSERT INTO COMM_BaseConfigurations (
            BrandID,
            CategoryID,
            [Name],
            DisplayName,
            MainProductCode
      )
      VALUES (
            @BrandId,
            @FiberCategoryId,
            'Fibra Aruba PRO XL MISE',
            'Fibra Aruba PRO XL',
            'FIBER_MISE_XL'
      )

      SET @NewBaseConfigId = SCOPE_IDENTITY()

      INSERT INTO COMM_BaseConfigurationsProducts (
            BaseConfigurationID,
            ProductID,
            Quantity
      )
      VALUES (
            @NewBaseConfigId,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'),
            1
      )

      INSERT INTO COMM_BaseConfigurationsProducts (
            BaseConfigurationID,
            ProductID,
            Quantity
      )
      VALUES (
            @NewBaseConfigId,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'),
            1
      )

      INSERT INTO COMM_BaseConfigurationsProducts (
            BaseConfigurationID,
            ProductID,
            Quantity
      )
      VALUES (
            @NewBaseConfigId,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'),
            1
      )

      INSERT INTO COMM_BaseConfigurationsProducts (
            BaseConfigurationID,
            ProductID,
            Quantity
      )
      VALUES (
            @NewBaseConfigId,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'),
            1
      )

      INSERT INTO COMM_BaseConfigurationsProducts (
            BaseConfigurationID,
            ProductID,
            Quantity
      )
      VALUES (
            @NewBaseConfigId,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'),
            1
      )

END


---------------------------------------------------------------------------------------------------
-- COMM_ProductFeatures
---------------------------------------------------------------------------------------------------

-- IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL') AND ProductFeatureCode = 'FIBER_TECHNOLOGY')
-- BEGIN
--       INSERT INTO COMM_ProductFeatures (
--             ProductID,
--             ProductFeatureCode,
--             [Name],
--             [Value],
--             UnitOfMeasurementID
--       )
--       VALUES (
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             'FIBER_TECHNOLOGY',
--             'Technology for which product is available',
--             'FTTH',
--             10
--       )
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL') AND ProductFeatureCode = 'FIBER_OFFER_GROUP')
-- BEGIN
--       INSERT INTO COMM_ProductFeatures (
--             ProductID,
--             ProductFeatureCode,
--             [Name],
--             [Value],
--             UnitOfMeasurementID
--       )
--       VALUES (
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             'FIBER_OFFER_GROUP',
--             'Virtual offer group to which service belongs',
--             'PRO',
--             10
--       )
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL') AND ProductFeatureCode = 'FIBER_PROVIDER')
-- BEGIN
--       INSERT INTO COMM_ProductFeatures (
--             ProductID,
--             ProductFeatureCode,
--             [Name],
--             [Value],
--             UnitOfMeasurementID
--       )
--       VALUES (
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             'FIBER_PROVIDER',
--             'Provider for which product is available',
--             'OF',
--             10
--       )
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL') AND ProductFeatureCode = 'FIBER_CHARACTERISTICS')
-- BEGIN
--       INSERT INTO COMM_ProductFeatures (
--             ProductID,
--             ProductFeatureCode,
--             [Name],
--             [Value],
--             UnitOfMeasurementID
--       )
--       VALUES (
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             'FIBER_CHARACTERISTICS',
--             'Flags representing custom characteristicts of product',
--             'FIBER_PRO;FIBER_XL',
--             10
--       )
-- END

--

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND ProductFeatureCode = 'FIBER_TECHNOLOGY')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            'FIBER_TECHNOLOGY',
            'Technology for which product is available',
            'FTTH',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND ProductFeatureCode = 'FIBER_OFFER_GROUP')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            'FIBER_OFFER_GROUP',
            'Virtual offer group to which service belongs',
            'MISE',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND ProductFeatureCode = 'FIBER_PROVIDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            'FIBER_PROVIDER',
            'Provider for which product is available',
            'OF',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND ProductFeatureCode = 'FIBER_CHARACTERISTICS')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            'FIBER_CHARACTERISTICS',
            'Flags representing custom characteristicts of product',
            'FIBER_MISE;FIBER_XL',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND ProductFeatureCode = 'CART_DISPLAY_ORDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            'CART_DISPLAY_ORDER',
            'Order in which product is displayed in cart (relative to related products)',
            '1',
            10
      )
END

-------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND ProductFeatureCode = 'CART_DISPLAY_ORDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'),
            'CART_DISPLAY_ORDER',
            'Order in which product is displayed in cart (relative to related products)',
            '2',
            10
      )
END


---------------------------------------------------------------------------------------------------
-- COMM_CatalogRules
---------------------------------------------------------------------------------------------------

-- New root products

-- IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL') AND CatalogRuleTypeID = 1)
-- BEGIN
--       INSERT INTO COMM_CatalogRules (
--             ProductAID,
--             CatalogRuleTypeID,
--             BrandID
--       )
--       VALUES (
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             1,
--             @BrandId
--       )
-- END

--

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND CatalogRuleTypeID = 1)
BEGIN
      INSERT INTO COMM_CatalogRules (
            ProductAID,
            CatalogRuleTypeID,
            BrandID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            1,
            @BrandId
      )
END


-- Required addons for Fibra Aruba PRO XL

-- IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'))
-- BEGIN
-- 	INSERT INTO COMM_CatalogRules (
--             BrandID,
--             CatalogRuleTypeID,
--             ProductAID,
--             ProductBID,
--             MinQuantity,
--             MaxQuantity
--       )
-- 	VALUES ( 
--             @BrandId,
--             2,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'),
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             1,
--             1
--       )
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'))
-- BEGIN
-- 	INSERT INTO COMM_CatalogRules (
--             BrandID,
--             CatalogRuleTypeID,
--             ProductAID,
--             ProductBID,
--             MinQuantity,
--             MaxQuantity
--       )
-- 	VALUES ( 
--             @BrandId,
--             2,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'),
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             1,
--             1
--       )
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'))
-- BEGIN
-- 	INSERT INTO COMM_CatalogRules (
--             BrandID,
--             CatalogRuleTypeID,
--             ProductAID,
--             ProductBID,
--             MinQuantity,
--             MaxQuantity
--       )
-- 	VALUES ( 
--             @BrandId,
--             2,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'),
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             1,
--             1
--       )
-- END

-- IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductCategoryAID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH_DOWNLOAD2500') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'))
-- BEGIN
-- 	INSERT INTO COMM_CatalogRules (
--             BrandID,
--             CatalogRuleTypeID,
--             ProductCategoryAID,
--             ProductBID,
--             MinQuantity,
--             MaxQuantity
--       )
-- 	VALUES ( 
--             @BrandId,
--             2,
--             (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH_DOWNLOAD2500'),
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             1,
--             1
--       )
-- END


-- Required addons for Fibra Aruba PRO XL MISE

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'))
BEGIN
	INSERT INTO COMM_CatalogRules (
            BrandID,
            CatalogRuleTypeID,
            ProductAID,
            ProductBID,
            MinQuantity,
            MaxQuantity
      )
	VALUES ( 
            @BrandId,
            2,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            1,
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'))
BEGIN
	INSERT INTO COMM_CatalogRules (
            BrandID,
            CatalogRuleTypeID,
            ProductAID,
            ProductBID,
            MinQuantity,
            MaxQuantity
      )
	VALUES ( 
            @BrandId,
            2,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            1,
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'))
BEGIN
	INSERT INTO COMM_CatalogRules (
            BrandID,
            CatalogRuleTypeID,
            ProductAID,
            ProductBID,
            MinQuantity,
            MaxQuantity
      )
	VALUES ( 
            @BrandId,
            2,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            1,
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'))
BEGIN
	INSERT INTO COMM_CatalogRules (
            BrandID,
            CatalogRuleTypeID,
            ProductAID,
            ProductBID,
            MinQuantity,
            MaxQuantity
      )
	VALUES ( 
            @BrandId,
            2,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            1,
            1
      )
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductCategoryAID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH_DOWNLOAD2500') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'))
BEGIN
	INSERT INTO COMM_CatalogRules (
            BrandID,
            CatalogRuleTypeID,
            ProductCategoryAID,
            ProductBID,
            MinQuantity,
            MaxQuantity
      )
	VALUES ( 
            @BrandId,
            2,
            (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH_DOWNLOAD2500'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            1,
            1
      )
END


---------------------------------------------------------------------------------------------------
-- COMM_PriceModifierRules
---------------------------------------------------------------------------------------------------

-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL') AND PricingTypeID = 2)
-- BEGIN
--       INSERT INTO COMM_PriceModifierRules (
--             BrandID,
--             PriceListID,
--             ProductID,
--             ParentProductID,
--             PricingTypeID,
--             DiscountRate
--       )
--       VALUES (
--             @BrandId,
--             @PriceListId,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'),
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             2,
--             1
--       )
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL') AND PricingTypeID = 3)
-- BEGIN
--       INSERT INTO COMM_PriceModifierRules (
--             BrandID,
--             PriceListID,
--             ProductID,
--             ParentProductID,
--             PricingTypeID,
--             DiscountRate
--       )
--       VALUES (
--             @BrandId,
--             @PriceListId,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'),
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             3,
--             1
--       )
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL') AND PricingTypeID = 2)
-- BEGIN
--       INSERT INTO COMM_PriceModifierRules (
--             BrandID,
--             PriceListID,
--             ProductID,
--             ParentProductID,
--             PricingTypeID,
--             DiscountRate
--       )
--       VALUES (
--             @BrandId,
--             @PriceListId,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'),
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             2,
--             1
--       )
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL') AND PricingTypeID = 3)
-- BEGIN
--       INSERT INTO COMM_PriceModifierRules (
--             BrandID,
--             PriceListID,
--             ProductID,
--             ParentProductID,
--             PricingTypeID,
--             DiscountRate
--       )
--       VALUES (
--             @BrandId,
--             @PriceListId,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'),
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             3,
--             1
--       )
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL') AND PricingTypeID = 2)
-- BEGIN
--       INSERT INTO COMM_PriceModifierRules (
--             BrandID,
--             PriceListID,
--             ProductID,
--             ParentProductID,
--             PricingTypeID,
--             DiscountRate
--       )
--       VALUES (
--             @BrandId,
--             @PriceListId,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'),
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             2,
--             1
--       )
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL') AND PricingTypeID = 3)
-- BEGIN
--       INSERT INTO COMM_PriceModifierRules (
--             BrandID,
--             PriceListID,
--             ProductID,
--             ParentProductID,
--             PricingTypeID,
--             DiscountRate
--       )
--       VALUES (
--             @BrandId,
--             @PriceListId,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'),
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             3,
--             1
--       )
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL') AND PricingTypeID = 2)
-- BEGIN
--       INSERT INTO COMM_PriceModifierRules (
--             BrandID,
--             PriceListID,
--             ProductID,
--             ParentProductID,
--             PricingTypeID,
--             DiscountRate
--       )
--       VALUES (
--             @BrandId,
--             @PriceListId,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'),
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             2,
--             1
--       )
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL') AND PricingTypeID = 3)
-- BEGIN
--       INSERT INTO COMM_PriceModifierRules (
--             BrandID,
--             PriceListID,
--             ProductID,
--             ParentProductID,
--             PricingTypeID,
--             DiscountRate
--       )
--       VALUES (
--             @BrandId,
--             @PriceListId,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'),
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             3,
--             1
--       )
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL') AND PricingTypeID = 2)
-- BEGIN
--       INSERT INTO COMM_PriceModifierRules (
--             BrandID,
--             PriceListID,
--             ProductID,
--             ParentProductID,
--             PricingTypeID,
--             DiscountRate
--       )
--       VALUES (
--             @BrandId,
--             @PriceListId,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'),
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             2,
--             1
--       )
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL') AND PricingTypeID = 3)
-- BEGIN
--       INSERT INTO COMM_PriceModifierRules (
--             BrandID,
--             PriceListID,
--             ProductID,
--             ParentProductID,
--             PricingTypeID,
--             DiscountRate
--       )
--       VALUES (
--             @BrandId,
--             @PriceListId,
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'),
--             (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO_XL'),
--             3,
--             1
--       )
-- END

--

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 2)
BEGIN
      INSERT INTO COMM_PriceModifierRules (
            BrandID,
            PriceListID,
            ProductID,
            ParentProductID,
            PricingTypeID,
            DiscountRate
      )
      VALUES (
            @BrandId,
            @PriceListId,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            2,
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 3)
BEGIN
      INSERT INTO COMM_PriceModifierRules (
            BrandID,
            PriceListID,
            ProductID,
            ParentProductID,
            PricingTypeID,
            DiscountRate
      )
      VALUES (
            @BrandId,
            @PriceListId,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            3,
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 2)
BEGIN
      INSERT INTO COMM_PriceModifierRules (
            BrandID,
            PriceListID,
            ProductID,
            ParentProductID,
            PricingTypeID,
            DiscountRate
      )
      VALUES (
            @BrandId,
            @PriceListId,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            2,
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 3)
BEGIN
      INSERT INTO COMM_PriceModifierRules (
            BrandID,
            PriceListID,
            ProductID,
            ParentProductID,
            PricingTypeID,
            DiscountRate
      )
      VALUES (
            @BrandId,
            @PriceListId,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            3,
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 2)
BEGIN
      INSERT INTO COMM_PriceModifierRules (
            BrandID,
            PriceListID,
            ProductID,
            ParentProductID,
            PricingTypeID,
            DiscountRate
      )
      VALUES (
            @BrandId,
            @PriceListId,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            2,
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 3)
BEGIN
      INSERT INTO COMM_PriceModifierRules (
            BrandID,
            PriceListID,
            ProductID,
            ParentProductID,
            PricingTypeID,
            DiscountRate
      )
      VALUES (
            @BrandId,
            @PriceListId,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            3,
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 2)
BEGIN
      INSERT INTO COMM_PriceModifierRules (
            BrandID,
            PriceListID,
            ProductID,
            ParentProductID,
            PricingTypeID,
            DiscountRate
      )
      VALUES (
            @BrandId,
            @PriceListId,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            2,
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 3)
BEGIN
      INSERT INTO COMM_PriceModifierRules (
            BrandID,
            PriceListID,
            ProductID,
            ParentProductID,
            PricingTypeID,
            DiscountRate
      )
      VALUES (
            @BrandId,
            @PriceListId,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            3,
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 2)
BEGIN
      INSERT INTO COMM_PriceModifierRules (
            BrandID,
            PriceListID,
            ProductID,
            ParentProductID,
            PricingTypeID,
            DiscountRate
      )
      VALUES (
            @BrandId,
            @PriceListId,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            2,
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 3)
BEGIN
      INSERT INTO COMM_PriceModifierRules (
            BrandID,
            PriceListID,
            ProductID,
            ParentProductID,
            PricingTypeID,
            DiscountRate
      )
      VALUES (
            @BrandId,
            @PriceListId,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            3,
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 2)
BEGIN
      INSERT INTO COMM_PriceModifierRules (
            BrandID,
            PriceListID,
            ProductID,
            ParentProductID,
            PricingTypeID,
            Price
      )
      VALUES (
            @BrandId,
            @PriceListId,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            2,
            10.01
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 3)
BEGIN
      INSERT INTO COMM_PriceModifierRules (
            BrandID,
            PriceListID,
            ProductID,
            ParentProductID,
            PricingTypeID,
            Price
      )
      VALUES (
            @BrandId,
            @PriceListId,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            3,
            10.01
      )
END


---------------------------------------------------------------------------------------------------
-- COMM_Discounts
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_MISE_XL_GOV_OF')
BEGIN
      INSERT INTO COMM_Discounts (
            DiscountCode,
            DiscountDescription,
            BrandID,
            PriceListID,
            ProductID,
            PricingTypeID,
            Context,
            DiscountRate,
            BehaviourType,
            ProductIdDiscount,
            ApplyDuration,
            ValidityBeginUtc,
            ValidityEndUtc,
            RecurringApplicabilityDuration
      )
      VALUES (
            'FIBER_MISE_XL_GOV_OF',
            'Government monthly contribution for Fibra Aruba PRO XL MISE (OpenFiber)',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            2,
            'FIBER_MISE_XL_P1',
            1,
            1,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_MISE_RECURRING'),
            36,
            GETUTCDATE(),
            NULL,
            36
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_MISE_XL_GOV_OF_RENEW')
BEGIN
      INSERT INTO COMM_Discounts (
            DiscountCode,
            DiscountDescription,
            BrandID,
            PriceListID,
            ProductID,
            PricingTypeID,
            Context,
            DiscountRate,
            BehaviourType,
            ProductIdDiscount,
            ApplyDuration,
            ValidityBeginUtc,
            ValidityEndUtc,
            RecurringApplicabilityDuration
      )
      VALUES (
            'FIBER_MISE_XL_GOV_OF_RENEW',
            'Government monthly contribution for Fibra Aruba PRO XL MISE (OpenFiber)',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            3,
            'FIBER_MISE_XL_GOV_OF',
            1,
            1,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_MISE_RECURRING'),
            36,
            GETUTCDATE(),
            NULL,
            36
      )
END


COMMIT