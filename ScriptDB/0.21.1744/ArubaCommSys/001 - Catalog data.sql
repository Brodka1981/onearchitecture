USE [ArubaCommSys]
GO


SET XACT_ABORT ON
GO

BEGIN TRANSACTION


DECLARE @CompanyId INT = (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA')
DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @PeriodTypeID INT = (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i')
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_23A')


---------------------------------------------------------------------------------------------------
-- COMM_ProductCategories
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_VOUCHER')
BEGIN

    INSERT INTO COMM_ProductCategories (
        ProductCategoryCode,
        [Name],
        ParentCategoryID,
        SellerSubjectID
    )
    VALUES (
        'FIBER_VOUCHER',
        'Voucher Fibra',
        (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'),
        @CompanyId
    )

END


---------------------------------------------------------------------------------------------------
-- COMM_Products
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M')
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
        'FIBER_VOUCHER_XBOX3M',
        '3 mesi di Xbox Game Pass Ultimate',
        1,
        @CompanyId,
        (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_VOUCHER'),
        '3 mesi di Xbox Game Pass Ultimate'
    )

END


---------------------------------------------------------------------------------------------------
-- COMM_ProductTechnorailSingleMappings
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M'))
BEGIN

    INSERT INTO COMM_ProductTechnorailSingleMappings (
        MappingTypeID,
        ProductID,
        TechnorailID
    )
    VALUES (
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M'),
        6103
    )

END


---------------------------------------------------------------------------------------------------
-- COMM_PriceListElements
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M') AND PricingTypeID = 1)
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
        36.88,
        12,
        1,
        @PeriodTypeId,
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M'),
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

-- obsolete price lists

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_21B') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M') AND PricingTypeID = 1)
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
        36.88,
        12,
        1,
        @PeriodTypeId,
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M'),
        1,
        (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_21B'),
        GETUTCDATE(),
        'system',
        NULL,
        NULL,
        NULL,
        NULL,
        NULL
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22A') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M') AND PricingTypeID = 1)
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
        36.88,
        12,
        1,
        @PeriodTypeId,
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M'),
        1,
        (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22A'),
        GETUTCDATE(),
        'system',
        NULL,
        NULL,
        NULL,
        NULL,
        NULL
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M') AND PricingTypeID = 1)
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
        36.88,
        12,
        1,
        @PeriodTypeId,
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M'),
        1,
        (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B'),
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
-- COMM_ProductFeatures
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M') AND ProductFeatureCode = 'FIBER_CHARACTERISTICS')
BEGIN

    INSERT INTO COMM_ProductFeatures (
        ProductID,
        ProductFeatureCode,
        [Name],
        [Value],
        UnitOfMeasurementID
    )
    VALUES (
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M'),
        'FIBER_CHARACTERISTICS',
        'Flags representing custom characteristicts of product',
        'XBOX_GAME_PASS',
        10
    )

END


---------------------------------------------------------------------------------------------------
-- COMM_Discounts
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_VOUCHER_XBOX3M_NEWLINE')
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
        'FIBER_VOUCHER_XBOX3M_NEWLINE',
        'Free Xbox Game Pass Ultimate for new fiber activations',
        @BrandId,
        @PriceListId,
        (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M'),
        1,
        NULL,
        1,
        1,
        NULL,
        1,
        CAST(GETUTCDATE() AS DATE),
        CAST(DATEADD(MONTH, 6, GETUTCDATE()) AS DATE),
        NULL
    )

END


---------------------------------------------------------------------------------------------------
-- COMM_CatalogRules
---------------------------------------------------------------------------------------------------

-- addon rule (2)

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductCategoryAID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_VOUCHER') AND ProductCategoryBID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'))
BEGIN

    INSERT INTO COMM_CatalogRules (
        BrandID,
        CatalogRuleTypeID,
        ProductCategoryAID,
        ProductCategoryBID,
        MinQuantity,
        MaxQuantity
    )
    VALUES (
        @BrandId,
        2,
        (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_VOUCHER'),
        (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'),
        0,
        1
    )

END

-- incompatibile rules (3)

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'))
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
        3,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M'),
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'),
        NULL,
        NULL
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'))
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
        3,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_VOUCHER_XBOX3M'),
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
        NULL,
        NULL
    )

END


COMMIT