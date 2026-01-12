USE [ArubaCommSys]
GO


SET XACT_ABORT ON
GO

BEGIN TRANSACTION

DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @FiberGenericDiscountId INT = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC')
DECLARE @ValidityBeginUtc DATETIME = CAST(GETDATE() AS DATE)
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24D')

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_DISABILITIESBILLING' AND PriceListID = @PriceListId)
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
        'FIBER_2022_DISABILITIESBILLING',
        'Custom billing rates for people with disabilities (Fibra Aruba)',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022'),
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

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_DISABILITIESBILLING_RENEW' AND PriceListID = @PriceListId)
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
        'FIBER_2022_DISABILITIESBILLING_RENEW',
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
    FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_DISABILITIESBILLING' AND PriceListID = @PriceListId

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_DISABILITIESBILLING' AND PriceListID = @PriceListId)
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
        'FIBER_2022_ALL_DISABILITIESBILLING',
        'Custom billing rates for people with disabilities (Fibra Aruba All-in)',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'),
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

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_DISABILITIESBILLING_RENEW' AND PriceListID = @PriceListId)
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
        'FIBER_2022_ALL_DISABILITIESBILLING_RENEW',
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
    FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_DISABILITIESBILLING' AND PriceListID = @PriceListId

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WHITEAREA_DISABILITIESBILLING' AND PriceListID = @PriceListId)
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
        'FIBER_2022_WHITEAREA_DISABILITIESBILLING',
        'Custom billing rates for people with disabilities (Fibra Aruba Aree Bianche)',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'),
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

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WHITEAREA_DISABILITIESBILLING_RENEW' AND PriceListID = @PriceListId)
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
        'FIBER_2022_WHITEAREA_DISABILITIESBILLING_RENEW',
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
    FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WHITEAREA_DISABILITIESBILLING' AND PriceListID = @PriceListId

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WHITEAREA_DISABILITIESBILLING' AND PriceListID = @PriceListId)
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
        'FIBER_2022_ALL_WHITEAREA_DISABILITIESBILLING',
        'Custom billing rates for people with disabilities (Fibra Aruba All-in Aree Bianche)',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'),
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

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WHITEAREA_DISABILITIESBILLING_RENEW' AND PriceListID = @PriceListId)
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
        'FIBER_2022_ALL_WHITEAREA_DISABILITIESBILLING_RENEW',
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
    FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WHITEAREA_DISABILITIESBILLING' AND PriceListID = @PriceListId

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_PRO_DISABILITIESBILLING' AND PriceListID = @PriceListId)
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
        'FIBER_PRO_DISABILITIESBILLING',
        'Custom billing rates for people with disabilities (Fibra Aruba PRO)',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'),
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

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_PRO_DISABILITIESBILLING_RENEW' AND PriceListID = @PriceListId)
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
        'FIBER_PRO_DISABILITIESBILLING_RENEW',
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
    FROM COMM_Discounts WHERE DiscountCode = 'FIBER_PRO_DISABILITIESBILLING' AND PriceListID = @PriceListId

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2024_PRO_DISABILITIESBILLING' AND PriceListID = @PriceListId)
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
        'FIBER_2024_PRO_DISABILITIESBILLING',
        'Custom billing rates for people with disabilities (Fibra Aruba PRO)',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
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

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2024_PRO_DISABILITIESBILLING_RENEW' AND PriceListID = @PriceListId)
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
        'FIBER_2024_PRO_DISABILITIESBILLING_RENEW',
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
    FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2024_PRO_DISABILITIESBILLING' AND PriceListID = @PriceListId

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_DISABILITIESBILLING' AND PriceListID = @PriceListId)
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
        'FIBER_FTTC_DISABILITIESBILLING',
        'Custom billing rates for people with disabilities (FTTC Aruba)',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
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

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_DISABILITIESBILLING_RENEW' AND PriceListID = @PriceListId)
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
        'FIBER_FTTC_DISABILITIESBILLING_RENEW',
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
    FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_DISABILITIESBILLING' AND PriceListID = @PriceListId

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_DISABILITIESBILLING' AND PriceListID = @PriceListId)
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
        'FIBER_FTTC_ALL_DISABILITIESBILLING',
        'Custom billing rates for people with disabilities (FTTC Aruba All-in)',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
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

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_DISABILITIESBILLING_RENEW' AND PriceListID = @PriceListId)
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
        'FIBER_FTTC_ALL_DISABILITIESBILLING_RENEW',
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
    FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_DISABILITIESBILLING' AND PriceListID = @PriceListId

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PRO_DISABILITIESBILLING' AND PriceListID = @PriceListId)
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
        'FIBER_FTTC_PRO_DISABILITIESBILLING',
        'Custom billing rates for people with disabilities (FTTC Aruba PRO)',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'),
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

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PRO_DISABILITIESBILLING_RENEW' AND PriceListID = @PriceListId)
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
        'FIBER_FTTC_PRO_DISABILITIESBILLING_RENEW',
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
    FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PRO_DISABILITIESBILLING' AND PriceListID = @PriceListId

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_2024_PRO_DISABILITIESBILLING' AND PriceListID = @PriceListId)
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
        'FIBER_FTTC_2024_PRO_DISABILITIESBILLING',
        'Custom billing rates for people with disabilities (FTTC Aruba PRO)',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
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

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_2024_PRO_DISABILITIESBILLING_RENEW' AND PriceListID = @PriceListId)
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
        'FIBER_FTTC_2024_PRO_DISABILITIESBILLING_RENEW',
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
    FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_2024_PRO_DISABILITIESBILLING' AND PriceListID = @PriceListId

END

COMMIT
