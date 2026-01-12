USE ArubaCommSys
GO

SET XACT_ABORT ON
GO

BEGIN TRANSACTION

DECLARE @CompanyId INT = (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA')
DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @VatRateId INT = 1
DECLARE @PeriodTypeID INT = (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i')
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24D')



---------------------------------------------------------------------------------------------------
-- COMM_Products
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA')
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
            'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA',
            'Opzione 2500/1000 Mbps aree bianche',
            @VatRateId,
            @CompanyId,
            (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_BANDWIDTH'),
            'Opzione 2500/1000 Mbps aree bianche'
      )
END


---------------------------------------------------------------------------------------------------
-- COMM_ProductTechnorailSingleMappings
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA') AND MappingTypeID = 1)
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (
            MappingTypeID,
            ProductID,
            TechnorailID,
            IDVarianteArticolo_Technorail
      )
      VALUES (
            1,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
            7559,
            NULL
      )
END


---------------------------------------------------------------------------------------------------
-- COMM_BaseConfigurationsProducts
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_MISE_XL') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'))
BEGIN
      INSERT INTO COMM_BaseConfigurationsProducts (
            BaseConfigurationID,
            ProductID,
            Quantity
      )
      VALUES (
            (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_MISE_XL'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_2024_PRO') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'))
BEGIN
      INSERT INTO COMM_BaseConfigurationsProducts (
            BaseConfigurationID,
            ProductID,
            Quantity
      )
      VALUES (
            (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_2024_PRO'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
            1
      )
END


---------------------------------------------------------------------------------------------------
-- COMM_ProductFeatures
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA') AND ProductFeatureCode = 'CART_DISPLAY_ORDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
            'CART_DISPLAY_ORDER',
            'Order in which product is displayed in cart (relative to related products)',
            '2',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA') AND ProductFeatureCode = 'FIBER_CHARACTERISTICS')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
            'FIBER_CHARACTERISTICS',
            'Flags representing custom characteristicts of product',
            'EXTRA_DOWNLOAD;EXTRA_UPLOAD',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA') AND ProductFeatureCode = 'FIBER_PRODUCT_TYPE')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
            'FIBER_PRODUCT_TYPE',
            'Type of fiber product',
            'FIBER_BANDWIDTH',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA') AND ProductFeatureCode = 'FIBER_TECHNOLOGY')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
            'FIBER_TECHNOLOGY',
            'Technology for which product is available',
            'FTTH',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA') AND ProductFeatureCode = 'FIBER_TECHNOLOGY_VARIANT_CLUSTERED')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
            'FIBER_TECHNOLOGY_VARIANT_CLUSTERED',
            'Cluster technology variant for which product is available',
            'OF_FTTH_CD',
            10
      )
END

UPDATE COMM_ProductFeatures SET [Value] = 'FW_FTTH;OF_FTTH_I1G;OF_FTTH_I1G_XGSPON;OF_FTTH_AB;OF_FTTH_AB_XGSPON' WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000') AND ProductFeatureCode = 'FIBER_TECHNOLOGY_VARIANT_CLUSTERED'

UPDATE COMM_ProductFeatures SET [Value] = '1000' WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD'

UPDATE COMM_ProductFeatures SET [Value] = '1000' WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD'

DELETE COMM_ProductFeatures
WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO') AND ProductFeatureCode IN ('FIBER_SPEED_UP_STD_FW_FTTH', 'FIBER_SPEED_UP_STD_OF_FTTH_I1G', 'FIBER_SPEED_UP_STD_OF_FTTH_I1G_XGSPON')

DELETE COMM_ProductFeatures
WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND ProductFeatureCode IN ('FIBER_SPEED_UP_STD_FW_FTTH', 'FIBER_SPEED_UP_STD_OF_FTTH_I1G', 'FIBER_SPEED_UP_STD_OF_FTTH_I1G_XGSPON')


---------------------------------------------------------------------------------------------------
-- COMM_PriceListElements
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA') AND PricingTypeID = 2)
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
            3.28,
            12,
            1,
            @PeriodTypeId,
            2,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
            1,
            @PriceListId,
            GETUTCDATE(),
            'system'
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA') AND PricingTypeID = 3)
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
            3.28,
            12,
            1,
            @PeriodTypeId,
            3,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
            1,
            @PriceListId,
            GETUTCDATE(),
            'system'
      )
END

-- FIBER_ADDON_DOWNLOAD2500 is no longer available for sale
UPDATE COMM_PriceListElements SET ValidityEndUtc = GETUTCDATE() WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500') AND PricingTypeID = 2 AND PriceListID = @PriceListId

-- FIBER_ADDON_DOWNLOAD2500_WHITEAREA is no longer available for sale
UPDATE COMM_PriceListElements SET ValidityEndUtc = GETUTCDATE() WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA') AND PricingTypeID = 2 AND PriceListId = @PriceListId


---------------------------------------------------------------------------------------------------
-- COMM_CatalogRules
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'))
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
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA')
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'))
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
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA')
      )
END


---------------------------------------------------------------------------------------------------
-- COMM_PriceModifierRules
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 2)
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
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            2,
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND PricingTypeID = 3)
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
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            3,
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO') AND PricingTypeID = 2)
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
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
            2,
            1
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO') AND PricingTypeID = 3)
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
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
            3,
            1
      )
END


COMMIT