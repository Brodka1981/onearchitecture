USE ArubaCommSys

SET XACT_ABORT ON
GO

BEGIN TRANSACTION

DECLARE @PriceListCode VARCHAR(50) = 'CONNECTIVITY_23A'
DECLARE @PriceListName VARCHAR(50) = 'CONNECTIVITY Fiber 2023 v1'
DECLARE @PriceListValidityStartDate DATETIME = '2023-03-08 09:30:00'

DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = @PriceListCode)



---------------------------------------------------------------------------------------------------
-- COMM_PriceLists
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_PriceLists WHERE PriceListCode = @PriceListCode)
BEGIN

    INSERT INTO COMM_PriceLists (
        PriceListCode,
        [Name],
        CurrencyID,
        BrandID,
        CompanyID,
        CreatedOnUtc,
        CreatedBy,
        ModifyOnUtc,
        ModifiedBy,
        ValidityBeginUtc,
        ProductCategoryID
    )
    SELECT
        @PriceListCode,
        @PriceListName,
        CurrencyID,
        BrandID,
        CompanyID,
        GETUTCDATE(),
        'system',
        NULL,
        NULL,
        @PriceListValidityStartDate,
        ProductCategoryID
    FROM COMM_PriceLists
    WHERE PriceListCode = 'CONNECTIVITY_22B'

    SET @PriceListId = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = @PriceListCode)

END


---------------------------------------------------------------------------------------------------
-- COMM_PriceListElements - take previous pricelist as a base for the new pricelist
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = @PriceListId)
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
    SELECT
        Price,
        MaxDurationPeriods,
        DurationPeriods,
        PeriodTypeID,
        PricingTypeID,
        ProductID,
        StatusID,
        @PriceListId,
        GETUTCDATE(),
        'system',
        NULL,
        NULL,
        ModifierCallback,
        ValidityBeginUtc,
        ValidityEndUtc
    FROM COMM_PriceListElements PLE1
    WHERE PLE1.PriceListID = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B')
    AND NOT EXISTS (SELECT 1 FROM COMM_PriceListElements PLE2 WHERE PLE2.PriceListID = @PriceListId AND PLE2.ProductID = PLE1.ProductID AND PLE2.PricingTypeID = PLE1.PricingTypeID)

END

-- update price for: Indirizzo IPv4 statico

UPDATE COMM_PriceListElements
SET Price = 3.28
WHERE PriceListID = @PriceListId AND PricingTypeID IN (2, 3) AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4')


---------------------------------------------------------------------------------------------------
-- COMM_PriceModifierRules
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE PriceListID = @PriceListId)
BEGIN

    INSERT INTO COMM_PriceModifierRules (
        BrandID,
        CustomerID,
        PriceListID,
        ProductID,
        CategoryID,
        ParentProductID,
        ParentCategoryID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        PricingTypeID,
        DiscountRate,
        Price,
        CustomModifier,
        FromQuantity
    )
    SELECT
        BrandID,
        CustomerID,
        @PriceListId,
        ProductID,
        CategoryID,
        ParentProductID,
        ParentCategoryID,
        ProvisioningParameterName,
        ProvisioningParameterValueExpression,
        PricingTypeID,
        DiscountRate,
        Price,
        CustomModifier,
        FromQuantity
    FROM COMM_PriceModifierRules PMR1
    WHERE PMR1.PriceListID IN (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B')
    AND NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules PMR2 WHERE PMR2.PriceListID = @PriceListId AND PMR2.ProductID = PMR1.ProductID AND PMR2.PricingTypeID = PMR1.PricingTypeID)

END


---------------------------------------------------------------------------------------------------
-- COMM_Discounts
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE PriceListID = @PriceListId)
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
        DiscountCode,
        DiscountDescription,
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
        ApplyDuration,
        ApplyQuantity,
        OrderIndex,
        ValidityBeginUtc,
        ValidityEndUtc,
        AddDuration,
        ApplyToOrder,
        RecurringApplicabilityDuration
    FROM COMM_Discounts D1
    WHERE D1.PriceListID IN (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22B')
    AND D1.DiscountCode IN ('FIBER_2022_ALL_PROMODECEMBER2022', 'FIBER_2022_ALL_PROMODECEMBER2022_RENEW',
        'FIBER_2022_ALL_WA_PROMODECEMBER2022', 'FIBER_2022_ALL_WA_PROMODECEMBER2022_RENEW',
        'FIBER_FTTC_ALL_PROMODECEMBER2022', 'FIBER_FTTC_ALL_PROMODECEMBER2022_RENEW',
        'FIBER_MISE_ALL_GOV', 'FIBER_MISE_ALL_GOV_RENEW',
        'FIBER_MISE_XL_GOV', 'FIBER_MISE_XL_GOV_RENEW')
    AND NOT EXISTS (SELECT 1 FROM COMM_Discounts D2 WHERE D2.PriceListID = @PriceListId AND D2.ProductID = D1.ProductID AND D2.PricingTypeID = D1.PricingTypeID)

END

COMMIT