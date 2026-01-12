USE ArubaCommSys

SET XACT_ABORT ON
GO

BEGIN TRANSACTION 

DECLARE @PriceListCode VARCHAR(50) = 'CONNECTIVITY_23A'
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = @PriceListCode)

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_PROMOMARCH2023')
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
        'FIBER_2022_PROMOMARCH2023',
        'March 2023 promo for Fibra Aruba 2022',
        BrandID,
        @PriceListId,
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
        6,
        ApplyQuantity,
        OrderIndex,
        '2023-03-08 9:30',
        '2023-06-14 8:30',
        AddDuration,
        ApplyToOrder,
        6
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_2022_PROMODECEMBER2022'
    AND PriceListId = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B')

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_PROMOMARCH2023_RENEW')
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
        'FIBER_2022_PROMOMARCH2023_RENEW',
        'March 2023 promo for Fibra Aruba 2022',
        BrandID,
        @PriceListId,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        'FIBER_2022_PROMOMARCH2023',
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        6,
        ApplyQuantity,
        OrderIndex,
        '2023-03-08 9:30',
        NULL,
        AddDuration,
        ApplyToOrder,
        6
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_2022_PROMODECEMBER2022_RENEW'
    AND PriceListId = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B')

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WA_PROMOMARCH2023')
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
        'FIBER_2022_WA_PROMOMARCH2023',
        'March 2023 promo for Fibra Aruba 2022 Aree Bianche',
        BrandID,
        @PriceListId,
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
        6,
        ApplyQuantity,
        OrderIndex,
        '2023-03-08 9:30',
        '2023-06-14 8:30',
        AddDuration,
        ApplyToOrder,
        6
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_2022_WA_PROMODECEMBER2022'
    AND PriceListId = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B')

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WA_PROMOMARCH2023_RENEW')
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
        'FIBER_2022_WA_PROMOMARCH2023_RENEW',
        'March 2023 promo for Fibra Aruba 2022 Aree Bianche',
        BrandID,
        @PriceListId,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        'FIBER_2022_WA_PROMOMARCH2023',
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        6,
        ApplyQuantity,
        OrderIndex,
        '2023-03-08 9:30',
        NULL,
        AddDuration,
        ApplyToOrder,
        6
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_2022_WA_PROMODECEMBER2022_RENEW'
    AND PriceListId = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B')

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_PROMOMARCH2023')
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
        'FIBER_2022_ALL_PROMOMARCH2023',
        'March 2023 promo for Fibra All In',
        BrandID,
        @PriceListId,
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
        6,
        ApplyQuantity,
        OrderIndex,
        '2023-03-14 9:30',
        '2023-06-21 8:30',
        AddDuration,
        ApplyToOrder,
        6
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_2022_ALL_PROMODECEMBER2022'
    AND PriceListId = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B')

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_PROMOMARCH2023_RENEW')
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
        'FIBER_2022_ALL_PROMOMARCH2023_RENEW',
        'March 2023 promo for Fibra All In',
        BrandID,
        @PriceListId,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        'FIBER_2022_ALL_PROMOMARCH2023',
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        6,
        ApplyQuantity,
        OrderIndex,
        '2023-03-14 9:30',
        NULL,
        AddDuration,
        ApplyToOrder,
        6
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_2022_ALL_PROMODECEMBER2022_RENEW'
    AND PriceListId = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B')

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WA_PROMOMARCH2023')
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
        'FIBER_2022_ALL_WA_PROMOMARCH2023',
        'March 2023 promo for Fibra All In Aree Bianche',
        BrandID,
        @PriceListId,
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
        6,
        ApplyQuantity,
        OrderIndex,
        '2023-03-14 9:30',
        '2023-06-21 8:30',
        AddDuration,
        ApplyToOrder,
        6
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_2022_ALL_WA_PROMODECEMBER2022'
    AND PriceListId = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B')

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WA_PROMOMARCH2023_RENEW')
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
        'FIBER_2022_ALL_WA_PROMOMARCH2023_RENEW',
        'March 2023 promo for Fibra All In Aree Bianche',
        BrandID,
        @PriceListId,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        'FIBER_2022_ALL_WA_PROMOMARCH2023',
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        6,
        ApplyQuantity,
        OrderIndex,
        '2023-03-14 9:30',
        NULL,
        AddDuration,
        ApplyToOrder,
        6
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_2022_ALL_WA_PROMODECEMBER2022_RENEW'
    AND PriceListId = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B')

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PROMOMARCH2023')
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
        'FIBER_FTTC_PROMOMARCH2023',
        'March 2023 promo for FTTC Aruba',
        BrandID,
        @PriceListId,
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
        6,
        ApplyQuantity,
        OrderIndex,
        '2023-03-08 9:30',
        '2023-06-14 8:30',
        AddDuration,
        ApplyToOrder,
        6
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_FTTC_PROMODECEMBER2022'
    AND PriceListId = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B')

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PROMOMARCH2023_RENEW')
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
        'FIBER_FTTC_PROMOMARCH2023_RENEW',
        'March 2023 promo for FTTC Aruba',
        BrandID,
        @PriceListId,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        'FIBER_FTTC_PROMOMARCH2023',
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        6,
        ApplyQuantity,
        OrderIndex,
        '2023-03-08 9:30',
        NULL,
        AddDuration,
        ApplyToOrder,
        6
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_FTTC_PROMODECEMBER2022_RENEW'
    AND PriceListId = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B')

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_PROMOMARCH2023')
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
        'FIBER_FTTC_ALL_PROMOMARCH2023',
        'March 2023 promo for FTTC All In',
        BrandID,
        @PriceListId,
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
        6,
        ApplyQuantity,
        OrderIndex,
        '2023-03-14 9:30',
        '2023-06-21 8:30',
        AddDuration,
        ApplyToOrder,
        6
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_FTTC_ALL_PROMODECEMBER2022'
    AND PriceListId = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B')

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_PROMOMARCH2023_RENEW')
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
        'FIBER_FTTC_ALL_PROMOMARCH2023_RENEW',
        'March 2023 promo for FTTC All In',
        BrandID,
        @PriceListId,
        ProductID,
        CategoryID,
        PricingTypeID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        'FIBER_FTTC_ALL_PROMOMARCH2023',
        FromQuantity,
        ToQuantity,
        FromDuration,
        ToDuration,
        Discount,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        6,
        ApplyQuantity,
        OrderIndex,
        '2023-03-14 9:30',
        NULL,
        AddDuration,
        ApplyToOrder,
        6
    FROM COMM_Discounts
    WHERE DiscountCode = 'FIBER_FTTC_ALL_PROMODECEMBER2022_RENEW'
    AND PriceListId = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B')

END

COMMIT