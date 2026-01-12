USE [ArubaCommSys]
GO


SET XACT_ABORT ON
GO

BEGIN TRANSACTION


DECLARE @CompanyId INT = (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA')
DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24D')


---------------------------------------------------------------------------------------------------
-- COMM_ProductCategories
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_YOLO')
BEGIN

    INSERT INTO COMM_ProductCategories (
        ProductCategoryCode,
        [Name],
        ParentCategoryID,
        SellerSubjectID
    )
    VALUES (
        'FIBER_YOLO',
        'Yolo services Fibra',
        (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'),
        @CompanyId
    )

END


---------------------------------------------------------------------------------------------------
-- COMM_Products
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_HOMEASSISTANCE')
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
        'FIBER_YOLO_HOMEASSISTANCE',
        'Yolo Assistenza Casa',
        1,
        @CompanyId,
        (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_YOLO'),
        'Yolo Assistenza Casa'
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_CYBERSECPLUS')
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
        'FIBER_YOLO_CYBERSECPLUS',
        'Yolo Cybersecurity Plus',
        1,
        @CompanyId,
        (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_YOLO'),
        'Yolo Cybersecurity Plus'
    )

END


---------------------------------------------------------------------------------------------------
-- COMM_ProductTechnorailSingleMappings
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_HOMEASSISTANCE'))
BEGIN

    INSERT INTO COMM_ProductTechnorailSingleMappings (
        MappingTypeID,
        ProductID,
        TechnorailID
    )
    VALUES (
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_HOMEASSISTANCE'),
        7210
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_CYBERSECPLUS'))
BEGIN

    INSERT INTO COMM_ProductTechnorailSingleMappings (
        MappingTypeID,
        ProductID,
        TechnorailID
    )
    VALUES (
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_CYBERSECPLUS'),
        7211
    )

END


---------------------------------------------------------------------------------------------------
-- COMM_PriceListElements
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_HOMEASSISTANCE') AND PricingTypeID = 2)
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
        4.09,
        12,
        1,
        (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i'),
        2,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_HOMEASSISTANCE'),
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

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_HOMEASSISTANCE') AND PricingTypeID = 3)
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
        4.09,
        12,
        1,
        (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i'),
        3,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_HOMEASSISTANCE'),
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


IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_CYBERSECPLUS') AND PricingTypeID = 2)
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
        6.55,
        12,
        1,
        (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i'),
        2,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_CYBERSECPLUS'),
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

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_CYBERSECPLUS') AND PricingTypeID = 3)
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
        6.55,
        12,
        1,
        (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i'),
        3,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_CYBERSECPLUS'),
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
-- COMM_ProductFeatures
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_HOMEASSISTANCE') AND ProductFeatureCode = 'FIBER_PRODUCT_TYPE')
BEGIN

    INSERT INTO COMM_ProductFeatures (
        ProductID,
        ProductFeatureCode,
        [Name],
        [Value],
        UnitOfMeasurementID
    )
    VALUES (
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_HOMEASSISTANCE'),
        'FIBER_PRODUCT_TYPE',
        'Type of fiber product',
        'FIBER_YOLO_HOMEASSISTANCE',
        10
    )

END


IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_CYBERSECPLUS') AND ProductFeatureCode = 'FIBER_PRODUCT_TYPE')
BEGIN

    INSERT INTO COMM_ProductFeatures (
        ProductID,
        ProductFeatureCode,
        [Name],
        [Value],
        UnitOfMeasurementID
    )
    VALUES (
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_CYBERSECPLUS'),
        'FIBER_PRODUCT_TYPE',
        'Type of fiber product',
        'FIBER_YOLO_CYBERSECURITY',
        10
    )

END


---------------------------------------------------------------------------------------------------
-- COMM_CatalogRules
---------------------------------------------------------------------------------------------------

-- addon rule (2 - A is addon for B)

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_HOMEASSISTANCE') AND ProductCategoryBID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'))
BEGIN

    INSERT INTO COMM_CatalogRules (
        BrandID,
        CatalogRuleTypeID,
        ProductAID,
        ProductCategoryBID,
        MinQuantity,
        MaxQuantity
    )
    VALUES (
        @BrandId,
        2,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_HOMEASSISTANCE'),
        (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'),
        0,
        1
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_CYBERSECPLUS') AND ProductCategoryBID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'))
BEGIN

    INSERT INTO COMM_CatalogRules (
        BrandID,
        CatalogRuleTypeID,
        ProductAID,
        ProductCategoryBID,
        MinQuantity,
        MaxQuantity
    )
    VALUES (
        @BrandId,
        2,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_CYBERSECPLUS'),
        (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'),
        0,
        1
    )

END

-- incompatibility rules (3)

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_HOMEASSISTANCE') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'))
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
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_HOMEASSISTANCE'),
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'),
        NULL,
        NULL
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_HOMEASSISTANCE') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'))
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
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_HOMEASSISTANCE'),
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
        NULL,
        NULL
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_CYBERSECPLUS') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'))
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
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_CYBERSECPLUS'),
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'),
        NULL,
        NULL
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 3 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_CYBERSECPLUS') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'))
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
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_YOLO_CYBERSECPLUS'),
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
        NULL,
        NULL
    )

END


COMMIT