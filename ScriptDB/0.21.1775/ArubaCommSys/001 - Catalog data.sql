USE [ArubaCommSys]
GO


SET XACT_ABORT ON
GO

BEGIN TRANSACTION


DECLARE @CompanyId INT = (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA')
DECLARE @PeriodTypeId INT = (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i')


---------------------------------------------------------------------------------------------------
-- COMM_Products
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_ROUTERBUYOUT')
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
        'FIBER_EXTRA_ROUTERBUYOUT',
        'Riscatto Router',
        1,
        @CompanyId,
        (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_EXTRA_COSTS'),
        'Riscatto Router'
    )

END


---------------------------------------------------------------------------------------------------
-- COMM_ProductTechnorailSingleMappings
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_ROUTERBUYOUT'))
BEGIN

    INSERT INTO COMM_ProductTechnorailSingleMappings (
        MappingTypeID,
        ProductID,
        TechnorailID
    )
    VALUES (
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_ROUTERBUYOUT'),
        7071
    )

END


---------------------------------------------------------------------------------------------------
-- COMM_PriceListElements
---------------------------------------------------------------------------------------------------

IF EXISTS (SELECT 1 FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24B') AND NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24B') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_ROUTERBUYOUT') AND PricingTypeID = 1)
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
        49.18,
        12,
        1,
        @PeriodTypeId,
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_ROUTERBUYOUT'),
        1,
        (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24B'),
        GETUTCDATE(),
        'system',
        NULL,
        NULL,
        NULL,
        NULL,
        NULL
    )

END

IF EXISTS (SELECT 1 FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24C') AND NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24C') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_ROUTERBUYOUT') AND PricingTypeID = 1)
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
        49.18,
        12,
        1,
        @PeriodTypeId,
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_ROUTERBUYOUT'),
        1,
        (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24C'),
        GETUTCDATE(),
        'system',
        NULL,
        NULL,
        NULL,
        NULL,
        NULL
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24A') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_ROUTERBUYOUT') AND PricingTypeID = 1)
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
        49.18,
        12,
        1,
        @PeriodTypeId,
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_ROUTERBUYOUT'),
        1,
        (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24A'),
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

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_21B') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_ROUTERBUYOUT') AND PricingTypeID = 1)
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
        49.18,
        12,
        1,
        @PeriodTypeId,
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_ROUTERBUYOUT'),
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

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22A') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_ROUTERBUYOUT') AND PricingTypeID = 1)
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
        49.18,
        12,
        1,
        @PeriodTypeId,
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_ROUTERBUYOUT'),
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

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_ROUTERBUYOUT') AND PricingTypeID = 1)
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
        49.18,
        12,
        1,
        @PeriodTypeId,
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_ROUTERBUYOUT'),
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

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_23A') AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_ROUTERBUYOUT') AND PricingTypeID = 1)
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
        49.18,
        12,
        1,
        @PeriodTypeId,
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_ROUTERBUYOUT'),
        1,
        (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_23A'),
        GETUTCDATE(),
        'system',
        NULL,
        NULL,
        NULL,
        NULL,
        NULL
    )

END


COMMIT