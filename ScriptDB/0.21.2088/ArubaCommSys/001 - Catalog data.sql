USE [ArubaCommSys]
GO


SET XACT_ABORT ON
GO

BEGIN TRANSACTION


DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24D')


---------------------------------------------------------------------------------------------------
-- COMM_Products
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO')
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
        'FIBER_2024_PRO',
        'Fibra Aruba PRO',
        1,
        (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA'),
        (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'),
        'Fibra Aruba PRO'
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO')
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
        'FIBER_FTTC_2024_PRO',
        'FTTC Aruba PRO',
        1,
        (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA'),
        (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'),
        'FTTC Aruba PRO'
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE_4CH')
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
        'FIBER_ADDON_VOICE_4CH',
        'Opzione 4 canali VOIP',
        1,
        (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA'),
        (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_ADDONS'),
        'Opzione 4 canali VOIP'
    )

END


---------------------------------------------------------------------------------------------------
-- COMM_ProductTechnorailSingleMappings
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'))
BEGIN

    INSERT INTO COMM_ProductTechnorailSingleMappings (
        MappingTypeID,
        ProductID,
        TechnorailID
    )
    VALUES (
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        7434
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'))
BEGIN

    INSERT INTO COMM_ProductTechnorailSingleMappings (
        MappingTypeID,
        ProductID,
        TechnorailID
    )
    VALUES (
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        7435
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE_4CH'))
BEGIN

    INSERT INTO COMM_ProductTechnorailSingleMappings (
        MappingTypeID,
        ProductID,
        TechnorailID
    )
    VALUES (
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE_4CH'),
        7436
    )

END


---------------------------------------------------------------------------------------------------
-- COMM_PriceListElements
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'))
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
        CreatedBy,
        ModifyOnUtc,
        ModifiedBy,
        ModifierCallback,
        ValidityBeginUtc,
        ValidityEndUtc
    )
    SELECT 
        Price,
        MaxDurationPeriods,
        DurationPeriods,
        PeriodTypeID,
        PricingTypeID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        StatusID,
        PriceListID,
        GETUTCDATE(),
        'system',
        NULL,
        NULL,
        ModifierCallback,
        NULL,
        NULL
    FROM COMM_PriceListElements PLE1
    WHERE PLE1.PriceListID = @PriceListId AND PLE1.ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO')
        AND NOT EXISTS (SELECT 1 FROM COMM_PriceListElements PLE2 WHERE PLE2.PriceListID = @PriceListId AND PLE2.ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO') AND PLE2.PricingTypeID = PLE1.PricingTypeID)

END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'))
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
        CreatedBy,
        ModifyOnUtc,
        ModifiedBy,
        ModifierCallback,
        ValidityBeginUtc,
        ValidityEndUtc
    )
    SELECT 
        Price,
        MaxDurationPeriods,
        DurationPeriods,
        PeriodTypeID,
        PricingTypeID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        StatusID,
        PriceListID,
        GETUTCDATE(),
        'system',
        NULL,
        NULL,
        ModifierCallback,
        NULL,
        NULL
    FROM COMM_PriceListElements PLE1
    WHERE PLE1.PriceListID = @PriceListId AND PLE1.ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO')
        AND NOT EXISTS (SELECT 1 FROM COMM_PriceListElements PLE2 WHERE PLE2.PriceListID = @PriceListId AND PLE2.ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO') AND PLE2.PricingTypeID = PLE1.PricingTypeID)

END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE_4CH') AND PricingTypeID = 2)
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
        CreatedBy,
        ModifyOnUtc,
        ModifiedBy,
        ModifierCallback,
        ValidityBeginUtc,
        ValidityEndUtc
    )
    VALUES (
        2.46,
        12,
        1,
        (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i'),
        2,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE_4CH'),
        1,
        @PriceListId,
        GETUTCDATE(),
        'system',
        NULL,
        NULL,
        NULL,
        NULL,
        NULL
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE_4CH') AND PricingTypeID = 3)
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
        CreatedBy,
        ModifyOnUtc,
        ModifiedBy,
        ModifierCallback,
        ValidityBeginUtc,
        ValidityEndUtc
    )
    VALUES (
        2.46,
        12,
        1,
        (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i'),
        3,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE_4CH'),
        1,
        @PriceListId,
        GETUTCDATE(),
        'system',
        NULL,
        NULL,
        NULL,
        NULL,
        NULL
    )

END


---------------------------------------------------------------------------------------------------
-- COMM_BaseConfigurations
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_2024_PRO')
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
        'Fibra Aruba PRO',
        'Fibra Aruba PRO',
        'FIBER_2024_PRO'
    FROM COMM_BaseConfigurations
    WHERE MainProductCode = 'FIBER_MISE_XL'

END

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_FTTC_2024_PRO')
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
        [Name],
        DisplayName,
        'FIBER_FTTC_2024_PRO'
    FROM COMM_BaseConfigurations
    WHERE MainProductCode = 'FIBER_FTTC_PRO'

END


---------------------------------------------------------------------------------------------------
-- COMM_BaseConfigurationsProducts
---------------------------------------------------------------------------------------------------

-- FIBER_2024_PRO

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_2024_PRO'))
BEGIN

    INSERT INTO COMM_BaseConfigurationsProducts (
        BaseConfigurationID,
        ProductID,
        Quantity
    )
    SELECT
        (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_2024_PRO'),
        ProductID,
        Quantity
    FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_MISE_XL')

END

-- FIBER_FTTC_2024_PRO

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_FTTC_2024_PRO'))
BEGIN

    INSERT INTO COMM_BaseConfigurationsProducts (
        BaseConfigurationID,
        ProductID,
        Quantity
    )
    SELECT
        (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_FTTC_2024_PRO'),
        ProductID,
        Quantity
    FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_FTTC_PRO')

END


---------------------------------------------------------------------------------------------------
-- COMM_ProductFeatures
---------------------------------------------------------------------------------------------------

-- FIBER_2024_PRO

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'))
BEGIN

    INSERT INTO COMM_ProductFeatures (
        ProductID,
        ProductFeatureCode,
        [Name],
        [Value],
        UnitOfMeasurementID
    )
    SELECT 
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        ProductFeatureCode,
        [Name],
        [Value],
        UnitOfMeasurementID
    FROM COMM_ProductFeatures
    WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND ProductFeatureCode NOT LIKE 'FIBER_SPEED_%'
        OR ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND ProductFeatureCode LIKE 'FIBER_SPEED_%'
        
END

-- FIBER_FTTC_2024_PRO

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'))
BEGIN

    INSERT INTO COMM_ProductFeatures (
        ProductID,
        ProductFeatureCode,
        [Name],
        [Value],
        UnitOfMeasurementID
    )
    SELECT 
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        ProductFeatureCode,
        [Name],
        [Value],
        UnitOfMeasurementID
    FROM COMM_ProductFeatures
    WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO')
        
END


---------------------------------------------------------------------------------------------------
-- COMM_CatalogRules
---------------------------------------------------------------------------------------------------

-- main product rules (1 - A is main product)

-- FIBER_2024_PRO

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO') AND CatalogRuleTypeID = 1)
BEGIN

    INSERT INTO COMM_CatalogRules (
        ProductAID,
        CatalogRuleTypeID,
        BrandID
    )
    VALUES (
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        1,
        @BrandId
    )

END

-- FIBER_FTTC_2024_PRO

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO') AND CatalogRuleTypeID = 1)
BEGIN

    INSERT INTO COMM_CatalogRules (
        ProductAID,
        CatalogRuleTypeID,
        BrandID
    )
    VALUES (
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        1,
        @BrandId
    )

END

-- addon rules (2 - A is addon for B)

-- FIBER_2024_PRO

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'))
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
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        ProductCategoryAID,
        ProductCategoryBID,
        MinQuantity,
        MaxQuantity
    FROM COMM_CatalogRules WHERE CatalogRuleTypeID = 2 AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL')
        AND (ProductAID IS NULL OR ProductAID != (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT'))

END


-- FIBER_FTTC_2024_PRO

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'))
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
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        ProductCategoryAID,
        ProductCategoryBID,
        MinQuantity,
        MaxQuantity
    FROM COMM_CatalogRules WHERE CatalogRuleTypeID = 2 AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO')

END


-- incompatibility rules (3 - A is incompatibile with B)

-- FIBER_2024_PRO

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'))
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
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        ProductCategoryAID,
        ProductCategoryBID,
        MinQuantity,
        MaxQuantity
    FROM COMM_CatalogRules WHERE CatalogRuleTypeID = 3 AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND ProductAID IN (SELECT ProductID FROM COMM_Products WHERE ProductCode IN ('FIBER_ADDON_UPLOAD500', 'FIBER_ADDON_UPLOAD1000'))

END


---------------------------------------------------------------------------------------------------
-- COMM_PriceModifierRules
---------------------------------------------------------------------------------------------------

-- FIBER_2024_PRO

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'))
BEGIN

    INSERT INTO COMM_PriceModifierRules (
        BrandID,
        CustomerID,
        PriceListID,
        ProductID,
        CategoryID,
        ParentProductID,
        ParentCategoryID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        PricingTypeID,
        DiscountRate,
        Price,
        CustomModifier,
        FromQuantity
    )
    SELECT
        BrandID,
        CustomerID,
        PriceListID,
        ProductID,
        CategoryID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        ParentCategoryID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        PricingTypeID,
        DiscountRate,
        Price,
        CustomModifier,
        FromQuantity
    FROM COMM_PriceModifierRules WHERE PriceListID = @PriceListId AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL')
        AND ProductID != (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT')

END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE_4CH') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO') AND PricingTypeID = 2)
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
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE_4CH'),
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        2,
        1
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE_4CH') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO') AND PricingTypeID = 3)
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
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE_4CH'),
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        3,
        1
      )

END

-- FIBER_FTTC_2024_PRO

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'))
BEGIN

    INSERT INTO COMM_PriceModifierRules (
        BrandID,
        CustomerID,
        PriceListID,
        ProductID,
        CategoryID,
        ParentProductID,
        ParentCategoryID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        PricingTypeID,
        DiscountRate,
        Price,
        CustomModifier,
        FromQuantity
    )
    SELECT
        BrandID,
        CustomerID,
        PriceListID,
        ProductID,
        CategoryID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        ParentCategoryID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        PricingTypeID,
        DiscountRate,
        Price,
        CustomModifier,
        FromQuantity
    FROM COMM_PriceModifierRules WHERE PriceListID = @PriceListId AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO')

END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE_4CH') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO') AND PricingTypeID = 2)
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
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE_4CH'),
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        2,
        1
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE_4CH') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO') AND PricingTypeID = 3)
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
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE_4CH'),
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        3,
        1
      )

END


---------------------------------------------------------------------------------------------------
-- COMM_Discounts
---------------------------------------------------------------------------------------------------

-- FIBER_2024_PRO

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_2024_PRO_VC_FIBRA1EURO')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_2024_PRO_VC_FIBRA1EURO',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        PricingTypeID,
        Context,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_PRO_VC_FIBRA1EURO'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_2024_PRO_VC_MASTERCARD15X12')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_2024_PRO_VC_MASTERCARD15X12',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        PricingTypeID,
        Context,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_PRO_VC_MASTERCARD15X12'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_2024_PRO_VC_MASTERCARD15X12_RENEW')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_2024_PRO_VC_MASTERCARD15X12_RENEW',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        PricingTypeID,
        'FIBER_2024_PRO_VC_MASTERCARD15X12',
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_PRO_VC_MASTERCARD15X12_RENEW'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_2024_PRO_VC_LOTTOMATICA20X6')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_2024_PRO_VC_LOTTOMATICA20X6',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        PricingTypeID,
        Context,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_PRO_VC_LOTTOMATICA20X6'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_2024_PRO_VC_LOTTOMATICA20X6_RENEW')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_2024_PRO_VC_LOTTOMATICA20X6_RENEW',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        PricingTypeID,
        'FIBER_2024_PRO_VC_LOTTOMATICA20X6',
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_PRO_VC_LOTTOMATICA20X6_RENEW'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_2024_PRO_VC_TRANSCOM20X6')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_2024_PRO_VC_TRANSCOM20X6',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        PricingTypeID,
        Context,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_PRO_VC_TRANSCOM20X6'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_2024_PRO_VC_TRANSCOM20X6_RENEW')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_2024_PRO_VC_TRANSCOM20X6_RENEW',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        PricingTypeID,
        'FIBER_2024_PRO_VC_TRANSCOM20X6',
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_PRO_VC_TRANSCOM20X6_RENEW'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_2024_PRO_REFERRAL_P1A')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_2024_PRO_REFERRAL_P1A',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        PricingTypeID,
        Context,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_PRO_REFERRAL_P1A'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_2024_PRO_REFERRAL_P1A_REWARD')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_2024_PRO_REFERRAL_P1A_REWARD',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        PricingTypeID,
        Context,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_PRO_REFERRAL_P1A_REWARD'

END

-- FIBER_FTTC_2024_PRO

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_2024_PRO_VC_FIBRA1EURO')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_FTTC_2024_PRO_VC_FIBRA1EURO',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        PricingTypeID,
        Context,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_PRO_VC_FIBRA1EURO'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_2024_PRO_VC_MASTERCARD15X12')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_FTTC_2024_PRO_VC_MASTERCARD15X12',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        PricingTypeID,
        Context,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_PRO_VC_MASTERCARD15X12'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_2024_PRO_VC_MASTERCARD15X12_RENEW')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_FTTC_2024_PRO_VC_MASTERCARD15X12_RENEW',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        PricingTypeID,
        'FIBER_FTTC_2024_PRO_VC_MASTERCARD15X12',
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_PRO_VC_MASTERCARD15X12_RENEW'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_2024_PRO_VC_LOTTOMATICA20X6')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_FTTC_2024_PRO_VC_LOTTOMATICA20X6',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        PricingTypeID,
        Context,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_PRO_VC_LOTTOMATICA20X6'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_2024_PRO_VC_LOTTOMATICA20X6_RENEW')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_FTTC_2024_PRO_VC_LOTTOMATICA20X6_RENEW',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        PricingTypeID,
        'FIBER_FTTC_2024_PRO_VC_LOTTOMATICA20X6',
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_PRO_VC_LOTTOMATICA20X6_RENEW'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_2024_PRO_VC_TRANSCOM20X6')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_FTTC_2024_PRO_VC_TRANSCOM20X6',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        PricingTypeID,
        Context,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_PRO_VC_TRANSCOM20X6'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_2024_PRO_VC_TRANSCOM20X6_RENEW')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_FTTC_2024_PRO_VC_TRANSCOM20X6_RENEW',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        PricingTypeID,
        'FIBER_FTTC_2024_PRO_VC_TRANSCOM20X6',
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_PRO_VC_TRANSCOM20X6_RENEW'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_2024_PRO_REFERRAL_P1A')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_FTTC_2024_PRO_REFERRAL_P1A',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        PricingTypeID,
        Context,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_PRO_REFERRAL_P1A'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_2024_PRO_REFERRAL_P1A_REWARD')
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
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_FTTC_2024_PRO_REFERRAL_P1A_REWARD',
        DiscountDescription,
        BrandID,
        PriceListID,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        PricingTypeID,
        Context,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_PRO_REFERRAL_P1A_REWARD'

END

COMMIT