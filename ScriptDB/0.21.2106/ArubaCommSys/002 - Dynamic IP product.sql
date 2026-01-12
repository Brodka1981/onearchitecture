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

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_DYNAMICIPV4')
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
        'FIBER_EXTRA_DYNAMICIPV4',
        'Attivazione IPv4 pubblico dinamico',
        1,
        (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA'),
        (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_EXTRA_COSTS'),
        'Attivazione IPv4 pubblico dinamico'
    )

END


---------------------------------------------------------------------------------------------------
-- COMM_ProductTechnorailSingleMappings
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_DYNAMICIPV4'))
BEGIN

    INSERT INTO COMM_ProductTechnorailSingleMappings (
        MappingTypeID,
        ProductID,
        TechnorailID
    )
    VALUES (
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_DYNAMICIPV4'),
        7439
    )

END


---------------------------------------------------------------------------------------------------
-- COMM_PriceListElements
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_DYNAMICIPV4') AND PricingTypeID = 1)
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
        8.2,
        12,
        1,
        (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i'),
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_DYNAMICIPV4'),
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

COMMIT