USE [ArubaCommSys]
GO

SET XACT_ABORT ON
GO


BEGIN TRANSACTION

DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24D')
DECLARE @FiberDiscountValidityBeginUtc DATETIME = '2025-05-28 6:30'
DECLARE @FiberDiscountValidityEndUtc DATETIME = '2025-10-29 8:00'
DECLARE @FiberAllInDiscountValidityBeginUtc DATETIME = '2025-06-04 6:30'
DECLARE @FiberAllInDiscountValidityEndUtc DATETIME = '2025-11-05 8:00'


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_PROMOSUMMER2025')
BEGIN

    INSERT INTO COMM_Discounts (
        DiscountCode,
        DiscountDescription,
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        ValidityBeginUtc,
        ValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    ) 
    SELECT 
        'FIBER_2022_PROMOSUMMER2025',
        'Summer 2025 promo for Fibra Aruba',
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        @FiberDiscountValidityBeginUtc,
        @FiberDiscountValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_2022_PROMOAPRIL2025' AND PriceListId = @PriceListId

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_PROMOSUMMER2025_RENEW')
BEGIN

    INSERT INTO COMM_Discounts (
        DiscountCode,
        DiscountDescription,
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        ValidityBeginUtc,
        ValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    ) 
    SELECT 
        'FIBER_2022_PROMOSUMMER2025_RENEW',
        'Summer 2025 promo for Fibra Aruba',
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        'FIBER_2022_PROMOSUMMER2025',
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        @FiberDiscountValidityBeginUtc,
        NULL,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_2022_PROMOAPRIL2025_RENEW' AND PriceListId = @PriceListId

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WA_PROMOSUMMER2025')
BEGIN

    INSERT INTO COMM_Discounts (
        DiscountCode,
        DiscountDescription,
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        ValidityBeginUtc,
        ValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    ) 
    SELECT 
        'FIBER_2022_WA_PROMOSUMMER2025',
        'Summer 2025 promo for Fibra Aruba Aree Bianche',
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        @FiberDiscountValidityBeginUtc,
        @FiberDiscountValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_2022_WA_PROMOAPRIL2025' AND PriceListId = @PriceListId

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WA_PROMOSUMMER2025_RENEW')
BEGIN

    INSERT INTO COMM_Discounts (
        DiscountCode,
        DiscountDescription,
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        ValidityBeginUtc,
        ValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    ) 
    SELECT 
        'FIBER_2022_WA_PROMOSUMMER2025_RENEW',
        'Summer 2025 promo for Fibra Aruba Aree Bianche',
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        'FIBER_2022_WA_PROMOSUMMER2025',
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        @FiberDiscountValidityBeginUtc,
        NULL,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_2022_WA_PROMOAPRIL2025_RENEW' AND PriceListId = @PriceListId

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PROMOSUMMER2025')
BEGIN

    INSERT INTO COMM_Discounts (
        DiscountCode,
        DiscountDescription,
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        ValidityBeginUtc,
        ValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_FTTC_PROMOSUMMER2025',
        'Summer 2025 promo for FTTC Aruba',
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        @FiberDiscountValidityBeginUtc,
        @FiberDiscountValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_FTTC_PROMOAPRIL2025' AND PriceListId = @PriceListId

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PROMOSUMMER2025_RENEW')
BEGIN

    INSERT INTO COMM_Discounts (
        DiscountCode,
        DiscountDescription,
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        ValidityBeginUtc,
        ValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_FTTC_PROMOSUMMER2025_RENEW',
        'Summer 2025 promo for FTTC Aruba',
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        'FIBER_FTTC_PROMOSUMMER2025',
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        @FiberDiscountValidityBeginUtc,
        NULL,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_FTTC_PROMOAPRIL2025_RENEW' AND PriceListId = @PriceListId

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_PROMOSUMMER2025')
BEGIN

    INSERT INTO COMM_Discounts (
        DiscountCode,
        DiscountDescription,
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        ValidityBeginUtc,
        ValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    ) 
    SELECT 
        'FIBER_2022_ALL_PROMOSUMMER2025',
        'Summer 2025 promo for Fibra All In',
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        @FiberAllInDiscountValidityBeginUtc,
        @FiberAllInDiscountValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_2022_ALL_PROMOAPRIL2025' AND PriceListId = @PriceListId

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_PROMOSUMMER2025_RENEW')
BEGIN

    INSERT INTO COMM_Discounts (
        DiscountCode,
        DiscountDescription,
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        ValidityBeginUtc,
        ValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    ) 
    SELECT 
        'FIBER_2022_ALL_PROMOSUMMER2025_RENEW',
        'Summer 2025 promo for Fibra All In',
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        'FIBER_2022_ALL_PROMOSUMMER2025',
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        @FiberAllInDiscountValidityBeginUtc,
        NULL,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_2022_ALL_PROMOAPRIL2025_RENEW' AND PriceListId = @PriceListId

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WA_PROMOSUMMER2025')
BEGIN

    INSERT INTO COMM_Discounts (
        DiscountCode,
        DiscountDescription,
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        ValidityBeginUtc,
        ValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    ) 
    SELECT 
        'FIBER_2022_ALL_WA_PROMOSUMMER2025',
        'Summer 2025 promo for Fibra All In Aree Bianche',
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        @FiberAllInDiscountValidityBeginUtc,
        @FiberAllInDiscountValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_2022_ALL_WA_PROMOAPRIL2025' AND PriceListId = @PriceListId

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WA_PROMOSUMMER2025_RENEW')
BEGIN

    INSERT INTO COMM_Discounts (
        DiscountCode,
        DiscountDescription,
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        ValidityBeginUtc,
        ValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    ) 
    SELECT 
        'FIBER_2022_ALL_WA_PROMOSUMMER2025_RENEW',
        'Summer 2025 promo for Fibra All In Aree Bianche',
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        'FIBER_2022_ALL_WA_PROMOSUMMER2025',
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        @FiberAllInDiscountValidityBeginUtc,
        NULL,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_2022_ALL_WA_PROMOAPRIL2025_RENEW' AND PriceListId = @PriceListId

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_PROMOSUMMER2025')
BEGIN

    INSERT INTO COMM_Discounts (
        DiscountCode,
        DiscountDescription,
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        ValidityBeginUtc,
        ValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_FTTC_ALL_PROMOSUMMER2025',
        'Summer 2025 promo for FTTC All In',
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        @FiberAllInDiscountValidityBeginUtc,
        @FiberAllInDiscountValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_FTTC_ALL_PROMOAPRIL2025' AND PriceListId = @PriceListId

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_PROMOSUMMER2025_RENEW')
BEGIN

    INSERT INTO COMM_Discounts (
        DiscountCode,
        DiscountDescription,
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        Context,
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        ValidityBeginUtc,
        ValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    )
    SELECT
        'FIBER_FTTC_ALL_PROMOSUMMER2025_RENEW',
        'Summer 2025 promo for FTTC All In',
        BrandID,
        PriceListID,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        'FIBER_FTTC_ALL_PROMOSUMMER2025',
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        @FiberAllInDiscountValidityBeginUtc,
        NULL,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_FTTC_ALL_PROMOAPRIL2025_RENEW' AND PriceListId = @PriceListId

END

COMMIT
