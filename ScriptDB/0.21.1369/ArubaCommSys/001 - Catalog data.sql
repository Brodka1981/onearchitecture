USE ArubaCommSys
GO

SET XACT_ABORT ON
GO

BEGIN TRANSACTION


DECLARE @CompanyId INT = (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA')
DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @VatRateId INT = 1
DECLARE @PeriodTypeID INT = (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i')
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B')



---------------------------------------------------------------------------------------------------
-- COMM_Products
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000')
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
            'FIBER_ADDON_UPLOAD1000',
            'Upload fino a 1000Mbps',
            @VatRateId,
            @CompanyId,
            (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH'),
            'Upload fino a 1000Mbps'
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000')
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
           'FIBER_ADDON_DOWNLOAD2500_UP1000',
            'Opzione 2500/1000 Mbps',
            @VatRateId,
            @CompanyId,
            (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH_DOWNLOAD2500'),
            'Opzione 2500/1000 Mbps'
      )
END


---------------------------------------------------------------------------------------------------
-- COMM_ProductTechnorailSingleMappings
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'))
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (
            MappingTypeID,
            ProductID,
            TechnorailID,
            IDVarianteArticolo_Technorail
      )
      VALUES (
            1,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'),
            6247,
            NULL
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'))
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (
            MappingTypeID,
            ProductID,
            TechnorailID,
            IDVarianteArticolo_Technorail
      )
      VALUES (
            1,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
            6248,
            NULL
      )
END


---------------------------------------------------------------------------------------------------
-- COMM_BaseConfigurationsProducts
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_MISE_XL') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'))
BEGIN
      INSERT INTO COMM_BaseConfigurationsProducts (
            BaseConfigurationID,
            ProductID,
            Quantity
      )
      VALUES (
            (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_MISE_XL'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
            1
      )
END


---------------------------------------------------------------------------------------------------
-- COMM_ProductFeatures
---------------------------------------------------------------------------------------------------

-- ProductCode = FIBER_ADDON_DOWNLOAD2500_UP1000

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000') AND ProductFeatureCode = 'FIBER_PROVIDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
            'FIBER_PROVIDER',
            'Provider for which product is available',
            'FW',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000') AND ProductFeatureCode = 'FIBER_TECHNOLOGY')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
            'FIBER_TECHNOLOGY',
            'Technology for which product is available',
            'FTTH',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000') AND ProductFeatureCode = 'INCLUDED_VIRTUAL_PRODUCTS')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
            'INCLUDED_VIRTUAL_PRODUCTS',
            'Product codes of included virtual products',
            'FIBER_ADDON_UPLOAD1000',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000') AND ProductFeatureCode = 'CART_DISPLAY_ORDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
            'CART_DISPLAY_ORDER',
            'Order in which product is displayed in cart (relative to related products)',
            '1',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000') AND ProductFeatureCode = 'FIBER_CHARACTERISTICS')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
            'FIBER_CHARACTERISTICS',
            'Flags representing custom characteristicts of product',
            'EXTRA_DOWNLOAD;EXTRA_UPLOAD',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000') AND ProductFeatureCode = 'FIBER_PRODUCT_TYPE')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
            'FIBER_PRODUCT_TYPE',
            'Type of fiber product',
            'FIBER_BANDWIDTH',
            10
      )
END

-- ProductCode = FIBER_ADDON_UPLOAD1000

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000') AND ProductFeatureCode = 'FIBER_PROVIDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'),
            'FIBER_PROVIDER',
            'Provider for which product is available',
            'FW',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000') AND ProductFeatureCode = 'FIBER_TECHNOLOGY')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'),
            'FIBER_TECHNOLOGY',
            'Technology for which product is available',
            'FTTH',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000') AND ProductFeatureCode = 'CART_DISPLAY_ORDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'),
            'CART_DISPLAY_ORDER',
            'Order in which product is displayed in cart (relative to related products)',
            '2',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000') AND ProductFeatureCode = 'FIBER_CHARACTERISTICS')
BEGIN

      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'),
            'FIBER_CHARACTERISTICS',
            'Flags representing custom characteristicts of product',
            'EXTRA_UPLOAD',
            10
      )
END

-- ProductCode = FIBER_ROUTER_FRITZ_5530

DELETE FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ProductFeatureCode = 'FIBER_PROVIDER'

-- since extra download option is now available also for FW then we can now offer MISE XL also under FW coverage
DELETE FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND ProductFeatureCode = 'FIBER_PROVIDER'


---------------------------------------------------------------------------------------------------
-- COMM_PriceListElements
---------------------------------------------------------------------------------------------------

-- ProductCode = FIBER_ADDON_UPLOAD1000

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000') AND PricingTypeID = 2)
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
            1.64,
            12,
            1,
            @PeriodTypeId,
            2,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'),
            1,
            @PriceListId,
            GETUTCDATE(),
            'system'
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000') AND PricingTypeID = 3)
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
            1.64,
            12,
            1,
            @PeriodTypeId,
            3,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'),
            1,
            @PriceListId,
            GETUTCDATE(),
            'system'
      )
END

-- ProductCode = FIBER_ADDON_DOWNLOAD2500_UP1000

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000') AND PricingTypeID = 2)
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
            5.74,
            12,
            1,
            @PeriodTypeId,
            2,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
            1,
            @PriceListId,
            GETUTCDATE(),
            'system'
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000') AND PricingTypeID = 3)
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
            5.74,
            12,
            1,
            @PeriodTypeId,
            3,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
            1,
            @PriceListId,
            GETUTCDATE(),
            'system'
      )
END


---------------------------------------------------------------------------------------------------
-- COMM_CatalogRules
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'))
BEGIN
      INSERT INTO COMM_CatalogRules (
            BrandID,
            CatalogRuleTypeID,
            ProductAID,
            ProductBID
      )
      VALUES (
            @BrandId,
            3,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000')
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'))
BEGIN
      INSERT INTO COMM_CatalogRules (
            BrandID,
            CatalogRuleTypeID,
            ProductAID,
            ProductBID
      )
      VALUES (
            @BrandId,
            3,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000')
      )
END


---------------------------------------------------------------------------------------------------
-- COMM_PriceModifierRules
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 2)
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
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            2,
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 3)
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
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            3,
            1
      )
END


COMMIT