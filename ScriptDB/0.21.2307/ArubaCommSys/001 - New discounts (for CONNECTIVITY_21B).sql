USE [ArubaCommSys]
GO


SET XACT_ABORT ON
GO

BEGIN TRANSACTION

DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @FiberGenericDiscountId INT = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC')
DECLARE @ValidityBeginUtc DATETIME = CAST(GETDATE() AS DATE)
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_21B')

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_BASE_DISABILITIESBILLING' AND PriceListID = @PriceListId)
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
        RecurringApplicabilityDuration
    )
    VALUES (
        'FIBER_BASE_DISABILITIESBILLING',
        'Custom billing rates for people with disabilities (Fibra Aruba)',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_BASE'),
        3,
        '@BILLING:DISABILITIES',
        NULL,
        0.5,
        1,
        @FiberGenericDiscountId,
        NULL,
        @ValidityBeginUtc,
        NULL,
        NULL
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_BASE_DISABILITIESBILLING_RENEW' AND PriceListID = @PriceListId)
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
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_BASE_DISABILITIESBILLING_RENEW',
        DiscountDescription,
        BrandID,
        PriceListID,
        ProductID,
        3,
        DiscountCode,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE DiscountCode = 'FIBER_BASE_DISABILITIESBILLING' AND PriceListID = @PriceListId

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_EXT_DISABILITIESBILLING' AND PriceListID = @PriceListId)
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
        RecurringApplicabilityDuration
    )
    VALUES (
        'FIBER_EXT_DISABILITIESBILLING',
        'Custom billing rates for people with disabilities (Fibra Aruba Extra)',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXT'),
        3,
        '@BILLING:DISABILITIES',
        NULL,
        0.5,
        1,
        @FiberGenericDiscountId,
        NULL,
        @ValidityBeginUtc,
        NULL,
        NULL
    )

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_EXT_DISABILITIESBILLING_RENEW' AND PriceListID = @PriceListId)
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
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_EXT_DISABILITIESBILLING_RENEW',
        DiscountDescription,
        BrandID,
        PriceListID,
        ProductID,
        3,
        DiscountCode,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        ValidityEndUtc,
        RecurringApplicabilityDuration
    FROM COMM_Discounts WHERE DiscountCode = 'FIBER_EXT_DISABILITIESBILLING' AND PriceListID = @PriceListId

END

COMMIT
