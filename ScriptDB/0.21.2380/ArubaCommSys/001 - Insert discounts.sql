USE [ArubaCommSys]
GO


SET XACT_ABORT ON
GO

BEGIN TRANSACTION

DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @ValidityBeginUtc DATETIME = CAST(GETDATE() AS DATE)
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24D')

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_VC_FIBRAINCOMUNE' AND PriceListID = @PriceListId)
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
        'FIBER_2022_VC_FIBRAINCOMUNE',
        'Fake discount used to track orders placed during the "Fibra in Comune" campaign (Fibra Aruba)',
        @BrandId,
        @PriceListId,
        (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022'),
        2,
        'VC_FIBRAINCOMUNE',
        0.0,
        NULL,
        1,
        NULL,
        1,
        @ValidityBeginUtc,
        NULL,
        1
    )
END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_VC_FIBRAINCOMUNE' AND PriceListID = @PriceListId)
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
        'FIBER_2022_ALL_VC_FIBRAINCOMUNE',
        'Fake discount used to track orders placed during the "Fibra in Comune" campaign (Fibra Aruba All-in)',
        @BrandId,
        @PriceListId,
        (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'),
        2,
        'VC_FIBRAINCOMUNE',
        0.0,
        NULL,
        1,
        NULL,
        1,
        @ValidityBeginUtc,
        NULL,
        1
    )
END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WHITEAREA_VC_FIBRAINCOMUNE' AND PriceListID = @PriceListId)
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
        'FIBER_2022_WHITEAREA_VC_FIBRAINCOMUNE',
        'Fake discount used to track orders placed during the "Fibra in Comune" campaign (Fibra Aruba Aree Bianche)',
        @BrandId,
        @PriceListId,
        (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'),
        2,
        'VC_FIBRAINCOMUNE',
        0.0,
        NULL,
        1,
        NULL,
        1,
        @ValidityBeginUtc,
        NULL,
        1
    )
END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WHITEAREA_VC_FIBRAINCOMUNE' AND PriceListID = @PriceListId)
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
        'FIBER_2022_ALL_WHITEAREA_VC_FIBRAINCOMUNE',
        'Fake discount used to track orders placed during the "Fibra in Comune" campaign (Fibra Aruba All-in Aree Bianche)',
        @BrandId,
        @PriceListId,
        (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'),
        2,
        'VC_FIBRAINCOMUNE',
        0.0,
        NULL,
        1,
        NULL,
        1,
        @ValidityBeginUtc,
        NULL,
        1
    )
END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2024_PRO_VC_FIBRAINCOMUNE' AND PriceListID = @PriceListId)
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
        'FIBER_2024_PRO_VC_FIBRAINCOMUNE',
        'Fake discount used to track orders placed during the "Fibra in Comune" campaign (Fibra Aruba PRO)',
        @BrandId,
        @PriceListId,
        (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2024_PRO'),
        2,
        'VC_FIBRAINCOMUNE',
        0.0,
        NULL,
        1,
        NULL,
        1,
        @ValidityBeginUtc,
        NULL,
        1
    )
END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_VC_FIBRAINCOMUNE' AND PriceListID = @PriceListId)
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
        'FIBER_FTTC_VC_FIBRAINCOMUNE',
        'Fake discount used to track orders placed during the "Fibra in Comune" campaign (FTTC Aruba)',
        @BrandId,
        @PriceListId,
        (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
        2,
        'VC_FIBRAINCOMUNE',
        0.0,
        NULL,
        1,
        NULL,
        1,
        @ValidityBeginUtc,
        NULL,
        1
    )
END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_VC_FIBRAINCOMUNE' AND PriceListID = @PriceListId)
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
        'FIBER_FTTC_ALL_VC_FIBRAINCOMUNE',
        'Fake discount used to track orders placed during the "Fibra in Comune" campaign (FTTC Aruba All-in)',
        @BrandId,
        @PriceListId,
        (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
        2,
        'VC_FIBRAINCOMUNE',
        0.0,
        NULL,
        1,
        NULL,
        1,
        @ValidityBeginUtc,
        NULL,
        1
    )
END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_2024_PRO_VC_FIBRAINCOMUNE' AND PriceListID = @PriceListId)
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
        'FIBER_FTTC_2024_PRO_VC_FIBRAINCOMUNE',
        'Fake discount used to track orders placed during the "Fibra in Comune" campaign (FTTC Aruba PRO)',
        @BrandId,
        @PriceListId,
        (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_2024_PRO'),
        2,
        'VC_FIBRAINCOMUNE',
        0.0,
        NULL,
        1,
        NULL,
        1,
        @ValidityBeginUtc,
        NULL,
        1
    )
END


COMMIT