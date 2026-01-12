USE [ArubaCommSys]
GO

SET XACT_ABORT ON
GO


BEGIN TRANSACTION

DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24D')
DECLARE @FiberGenericDiscountId INT = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC')
DECLARE @FiberDiscountValidityBeginUtc DATETIME = '2025-05-28 6:30'
DECLARE @FiberDiscountValidityEndUtc DATETIME = '2025-10-29 8:00'
DECLARE @FiberAllInDiscountValidityBeginUtc DATETIME = '2025-06-04 6:30'
DECLARE @FiberAllInDiscountValidityEndUtc DATETIME = '2025-11-05 8:00'


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_DOWN2500_STD_PROMOSUMMER2025')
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
        'FIBER_DOWN2500_STD_PROMOSUMMER2025',
        '2,5Gbps free forever summer 2025 promo for Fibra Aruba',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
        2,
        '@FOR:FIBER_2022',
        1,
        1,
        @FiberGenericDiscountId,
        NULL,
        @FiberDiscountValidityBeginUtc,
        @FiberDiscountValidityEndUtc,
        NULL
	)
    
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_DOWN2500_STD_PROMOSUMMER2025_RENEW')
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
        'FIBER_DOWN2500_STD_PROMOSUMMER2025_RENEW',
        '2,5Gbps free forever summer 2025 promo for Fibra Aruba',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
        3,
        'FIBER_DOWN2500_STD_PROMOSUMMER2025',
        1,
        1,
        @FiberGenericDiscountId,
        NULL,
        @FiberDiscountValidityBeginUtc,
        NULL,
        NULL
	)

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_DOWN2500_STD_WA_PROMOSUMMER2025')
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
        'FIBER_DOWN2500_STD_WA_PROMOSUMMER2025',
        '2,5Gbps free forever summer 2025 promo for Fibra Aruba Aree Bianche',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
        2,
        '@FOR:FIBER_2022_WHITEAREA',
        1,
        1,
        @FiberGenericDiscountId,
        NULL,
        @FiberDiscountValidityBeginUtc,
        @FiberDiscountValidityEndUtc,
        NULL
	)

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_DOWN2500_STD_WA_PROMOSUMMER2025_RENEW')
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
        'FIBER_DOWN2500_STD_WA_PROMOSUMMER2025_RENEW',
        '2,5Gbps free forever summer 2025 promo for Fibra Aruba Aree Bianche',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
        3,
        'FIBER_DOWN2500_STD_WA_PROMOSUMMER2025',
        1,
        1,
        @FiberGenericDiscountId,
        NULL,
        @FiberDiscountValidityBeginUtc,
        NULL,
        NULL
	)

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_DOWN2500_ALL_PROMOSUMMER2025')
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
        'FIBER_DOWN2500_ALL_PROMOSUMMER2025',
        '2,5Gbps free forever summer 2025 promo for Fibra All In',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
        2,
        '@FOR:FIBER_2022_ALL',
        1,
        1,
        @FiberGenericDiscountId,
        NULL,
        @FiberAllInDiscountValidityBeginUtc,
        @FiberAllInDiscountValidityEndUtc,
        NULL
	)

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_DOWN2500_ALL_PROMOSUMMER2025_RENEW')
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
        'FIBER_DOWN2500_ALL_PROMOSUMMER2025_RENEW',
        '2,5Gbps free forever summer 2025 promo for Fibra All In',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
        3,
        'FIBER_DOWN2500_ALL_PROMOSUMMER2025',
        1,
        1,
        @FiberGenericDiscountId,
        NULL,
        @FiberAllInDiscountValidityBeginUtc,
        NULL,
        NULL
	)

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_DOWN2500_ALL_WA_PROMOSUMMER2025')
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
        'FIBER_DOWN2500_ALL_WA_PROMOSUMMER2025',
        '2,5Gbps free forever summer 2025 promo for Fibra All In Aree Bianche',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
        2,
        '@FOR:FIBER_2022_ALL_WHITEAREA',
        1,
        1,
        @FiberGenericDiscountId,
        NULL,
        @FiberAllInDiscountValidityBeginUtc,
        @FiberAllInDiscountValidityEndUtc,
        NULL
	)

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_DOWN2500_ALL_WA_PROMOSUMMER2025_RENEW')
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
        'FIBER_DOWN2500_ALL_WA_PROMOSUMMER2025_RENEW',
        '2,5Gbps free forever summer 2025 promo for Fibra All In Aree Bianche',
        @BrandId,
        @PriceListId,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
        3,
        'FIBER_DOWN2500_ALL_WA_PROMOSUMMER2025',
        1,
        1,
        @FiberGenericDiscountId,
        NULL,
        @FiberAllInDiscountValidityBeginUtc,
        NULL,
        NULL
	)

END

COMMIT
