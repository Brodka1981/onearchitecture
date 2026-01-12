USE ArubaCommSys

SET XACT_ABORT ON
GO

BEGIN TRANSACTION

DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22A')
DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')


---------------------------------------------------------------------------------------------------
-- COMM_Products
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC')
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
            'FIBER_FTTC',
            'FTTC Aruba',
            VatRateID,
            SellerSubjectID,
            ProductCategoryID,
            'FTTC Aruba'
      FROM COMM_Products WHERE ProductCode = 'FIBER_2022'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL')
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
            'FIBER_FTTC_ALL',
            'FTTC Aruba All-in',
            VatRateID,
            SellerSubjectID,
            ProductCategoryID,
            'FTTC Aruba All-in'
      FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO')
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
            'FIBER_FTTC_PRO',
            'FTTC Aruba PRO',
            VatRateID,
            SellerSubjectID,
            ProductCategoryID,
            'FTTC Aruba PRO'
      FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'

END


---------------------------------------------------------------------------------------------------
-- COMM_ProductTechnorailSingleMappings
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'))
BEGIN

      INSERT INTO COMM_ProductTechnorailSingleMappings (
            MappingTypeID,
            ProductID,
            TechnorailID
      )
      VALUES (
            1,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
            5780
      )

END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'))
BEGIN

      INSERT INTO COMM_ProductTechnorailSingleMappings (
            MappingTypeID,
            ProductID,
            TechnorailID
      )
      VALUES (
            1,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
            5781
      )
      
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'))
BEGIN

      INSERT INTO COMM_ProductTechnorailSingleMappings (
            MappingTypeID,
            ProductID,
            TechnorailID
      )
      VALUES (
            1,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'),
            5782
      )
      
END


---------------------------------------------------------------------------------------------------
-- COMM_PriceListElements
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'))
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
      SELECT
            Price,
            MaxDurationPeriods,
            DurationPeriods,
            PeriodTypeID,
            PricingTypeID,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
            StatusID,
            PriceListID,
            GETUTCDATE(),
            'system'
      FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022')

END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'))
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
      SELECT
            Price,
            MaxDurationPeriods,
            DurationPeriods,
            PeriodTypeID,
            PricingTypeID,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
            StatusID,
            PriceListID,
            GETUTCDATE(),
            'system'
      FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL')

END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'))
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
      SELECT
            Price,
            MaxDurationPeriods,
            DurationPeriods,
            PeriodTypeID,
            PricingTypeID,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'),
            StatusID,
            PriceListID,
            GETUTCDATE(),
            'system'
      FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO')

END


---------------------------------------------------------------------------------------------------
-- COMM_BaseConfigurations
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_FTTC')
BEGIN

      INSERT INTO COMM_BaseConfigurations (
            BrandID,
            CategoryID,
            [Name],
            DisplayName,
            MainProductCode
      )
      SELECT
            BrandID,
            CategoryID,
            'FTTC Aruba',
            'FTTC Aruba',
            'FIBER_FTTC'
      FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_2022'

END

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_FTTC_ALL')
BEGIN

      INSERT INTO COMM_BaseConfigurations (
            BrandID,
            CategoryID,
            [Name],
            DisplayName,
            MainProductCode
      )
      SELECT
            BrandID,
            CategoryID,
            'FTTC Aruba All-in',
            'FTTC Aruba All-in',
            'FIBER_FTTC_ALL'
      FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_2022_ALL'

END

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_FTTC_PRO')
BEGIN

      INSERT INTO COMM_BaseConfigurations (
            BrandID,
            CategoryID,
            [Name],
            DisplayName,
            MainProductCode
      )
      SELECT
            BrandID,
            CategoryID,
            'FTTC Aruba PRO',
            'FTTC Aruba PRO',
            'FIBER_FTTC_PRO'
      FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_PRO'

END


---------------------------------------------------------------------------------------------------
-- COMM_BaseConfigurationsProducts
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_FTTC'))
BEGIN

      INSERT INTO COMM_BaseConfigurationsProducts (
            BaseConfigurationID,
            ProductID,
            Quantity
      )
      SELECT
            (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_FTTC'),
            ProductID,
            Quantity
      FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_2022')

END

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_FTTC_ALL'))
BEGIN

      INSERT INTO COMM_BaseConfigurationsProducts (
            BaseConfigurationID,
            ProductID,
            Quantity
      )
      SELECT
            (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_FTTC_ALL'),
            ProductID,
            Quantity
      FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_2022_ALL')

END

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_FTTC_PRO'))
BEGIN

      INSERT INTO COMM_BaseConfigurationsProducts (
            BaseConfigurationID,
            ProductID,
            Quantity
      )
      SELECT
            (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_FTTC_PRO'),
            ProductID,
            Quantity
      FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_PRO')

END


---------------------------------------------------------------------------------------------------
-- COMM_CatalogRules
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE CatalogRuleTypeID = 2 AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'))
BEGIN

      INSERT INTO COMM_CatalogRules (
            BrandID,
            CatalogRuleTypeID,
            ProductAID,
            ProductBID,
            ProductCategoryAID,
            ProductCategoryBID,
            MinQuantity,
            MaxQuantity
      )
      SELECT
            BrandID,
            CatalogRuleTypeID,
            ProductAID,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
            ProductCategoryAID,
            ProductCategoryBID,
            MinQuantity,
            MaxQuantity
      FROM COMM_CatalogRules WHERE CatalogRuleTypeID = 2 AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022')

END

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE CatalogRuleTypeID = 2 AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'))
BEGIN

      INSERT INTO COMM_CatalogRules (
            BrandID,
            CatalogRuleTypeID,
            ProductAID,
            ProductBID,
            ProductCategoryAID,
            ProductCategoryBID,
            MinQuantity,
            MaxQuantity
      )
      SELECT
            BrandID,
            CatalogRuleTypeID,
            ProductAID,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
            ProductCategoryAID,
            ProductCategoryBID,
            MinQuantity,
            MaxQuantity
      FROM COMM_CatalogRules WHERE CatalogRuleTypeID = 2 AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL')

END

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE CatalogRuleTypeID = 2 AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'))
BEGIN

      INSERT INTO COMM_CatalogRules (
            BrandID,
            CatalogRuleTypeID,
            ProductAID,
            ProductBID,
            ProductCategoryAID,
            ProductCategoryBID,
            MinQuantity,
            MaxQuantity
      )
      SELECT
            BrandID,
            CatalogRuleTypeID,
            ProductAID,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'),
            ProductCategoryAID,
            ProductCategoryBID,
            MinQuantity,
            MaxQuantity
      FROM COMM_CatalogRules WHERE CatalogRuleTypeID = 2 AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO')

END


---------------------------------------------------------------------------------------------------
-- COMM_PriceModifierRules
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE PriceListID = @PriceListId AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'))
BEGIN

      INSERT INTO COMM_PriceModifierRules (
            BrandID,
            PriceListID,
            ProductID,
            ParentProductID,
            PricingTypeID,
            DiscountRate
      )
      SELECT
            BrandID,
            PriceListID,
            ProductID,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
            PricingTypeID,
            DiscountRate
      FROM COMM_PriceModifierRules WHERE PriceListID = @PriceListId AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022')

END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE PriceListID = @PriceListId AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'))
BEGIN

      INSERT INTO COMM_PriceModifierRules (
            BrandID,
            PriceListID,
            ProductID,
            ParentProductID,
            PricingTypeID,
            DiscountRate
      )
      SELECT
            BrandID,
            PriceListID,
            ProductID,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
            PricingTypeID,
            DiscountRate
      FROM COMM_PriceModifierRules WHERE PriceListID = @PriceListId AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL')

END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE PriceListID = @PriceListId AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'))
BEGIN

      INSERT INTO COMM_PriceModifierRules (
            BrandID,
            PriceListID,
            ProductID,
            ParentProductID,
            PricingTypeID,
            DiscountRate
      )
      SELECT
            BrandID,
            PriceListID,
            ProductID,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'),
            PricingTypeID,
            DiscountRate
      FROM COMM_PriceModifierRules WHERE PriceListID = @PriceListId AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO')

END


---------------------------------------------------------------------------------------------------
-- COMM_Discounts
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PROMOAPRIL2022')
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
            ApplyToOrder,
            RecurringApplicabilityDuration
      )
      SELECT
            'FIBER_FTTC_PROMOAPRIL2022',
            'April 2022 promo for FTTC Aruba',
            BrandID,
            PriceListID,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
            PricingTypeID,
            Context,
            Discount,
            BehaviourType,
            ProductIdDiscount,
            ApplyDuration,
            ValidityBeginUtc,
            ValidityEndUtc,
            ApplyToOrder,
            RecurringApplicabilityDuration
      FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_PROMOAPRIL2022'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PROMOAPRIL2022_RENEW')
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
            ApplyToOrder,
            RecurringApplicabilityDuration
      )
      SELECT
            'FIBER_FTTC_PROMOAPRIL2022_RENEW',
            'April 2022 promo for FTTC Aruba',
            BrandID,
            PriceListID,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
            PricingTypeID,
            'FIBER_FTTC_PROMOAPRIL2022',
            Discount,
            BehaviourType,
            ProductIdDiscount,
            ApplyDuration,
            ValidityBeginUtc,
            ValidityEndUtc,
            ApplyToOrder,
            RecurringApplicabilityDuration
      FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_PROMOAPRIL2022_RENEW'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_PROMOMAY2022')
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
            ApplyToOrder,
            RecurringApplicabilityDuration
      )
      SELECT
            'FIBER_FTTC_ALL_PROMOMAY2022',
            'May 2022 promo for FTTC All In',
            BrandID,
            PriceListID,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
            PricingTypeID,
            Context,
            Discount,
            BehaviourType,
            ProductIdDiscount,
            ApplyDuration,
            ValidityBeginUtc,
            ValidityEndUtc,
            ApplyToOrder,
            RecurringApplicabilityDuration
      FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_PROMOMAY2022'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_PROMOMAY2022_RENEW')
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
            ApplyToOrder,
            RecurringApplicabilityDuration
      )
      SELECT
            'FIBER_FTTC_ALL_PROMOMAY2022_RENEW',
            'May 2022 promo for FTTC All In',
            BrandID,
            PriceListID,
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
            PricingTypeID,
            'FIBER_FTTC_ALL_PROMOMAY2022',
            Discount,
            BehaviourType,
            ProductIdDiscount,
            ApplyDuration,
            ValidityBeginUtc,
            ValidityEndUtc,
            ApplyToOrder,
            RecurringApplicabilityDuration
      FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_PROMOMAY2022_RENEW'

END



-- NEW PRODUCT FEATURES

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022') AND ProductFeatureCode = 'FIBER_TECHNOLOGY')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022'), 'FIBER_TECHNOLOGY', 'Technology for which product is available', 'FTTH', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA') AND ProductFeatureCode = 'FIBER_TECHNOLOGY')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'), 'FIBER_TECHNOLOGY', 'Technology for which product is available', 'FTTH', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND ProductFeatureCode = 'FIBER_TECHNOLOGY')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 'FIBER_TECHNOLOGY', 'Technology for which product is available', 'FTTH', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA') AND ProductFeatureCode = 'FIBER_TECHNOLOGY')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'), 'FIBER_TECHNOLOGY', 'Technology for which product is available', 'FTTH', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND ProductFeatureCode = 'FIBER_TECHNOLOGY')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 'FIBER_TECHNOLOGY', 'Technology for which product is available', 'FTTH', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND ProductFeatureCode = 'FIBER_TECHNOLOGY')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 'FIBER_TECHNOLOGY', 'Technology for which product is available', 'FTTH', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC') AND ProductFeatureCode = 'FIBER_TECHNOLOGY')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'), 'FIBER_TECHNOLOGY', 'Technology for which product is available', 'FTTC', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL') AND ProductFeatureCode = 'FIBER_TECHNOLOGY')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'), 'FIBER_TECHNOLOGY', 'Technology for which product is available', 'FTTC', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO') AND ProductFeatureCode = 'FIBER_TECHNOLOGY')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'), 'FIBER_TECHNOLOGY', 'Technology for which product is available', 'FTTC', 10)
END



-- NEW ROOT PRODUCTS

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC') AND CatalogRuleTypeID = 1)
BEGIN
     INSERT INTO COMM_CatalogRules (ProductAID, CatalogRuleTypeID, BrandID)
     VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'), 1, @BrandId)
END

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL') AND CatalogRuleTypeID = 1)
BEGIN
     INSERT INTO COMM_CatalogRules (ProductAID, CatalogRuleTypeID, BrandID)
     VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'), 1, @BrandId)
END

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO') AND CatalogRuleTypeID = 1)
BEGIN
     INSERT INTO COMM_CatalogRules (ProductAID, CatalogRuleTypeID, BrandID)
     VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'), 1, @BrandId)
END


COMMIT