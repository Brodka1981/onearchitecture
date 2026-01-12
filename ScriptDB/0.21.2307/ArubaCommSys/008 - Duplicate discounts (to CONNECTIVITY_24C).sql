USE [ArubaCommSys]
GO


SET XACT_ABORT ON
GO

BEGIN TRANSACTION

DECLARE @CurrentPriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24D')
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24C')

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
    SELECT
        D1.DiscountCode,
        D1.DiscountDescription,
        D1.BrandID,
        @PriceListId,
        D1.ProductID,
        D1.PricingTypeID,
        D1.Context,
        D1.Discount,
        D1.DiscountRate,
        D1.BehaviourType,
        D1.ProductIdDiscount,
        D1.ApplyDuration,
        D1.ValidityBeginUtc,
        D1.ValidityEndUtc,
        D1.RecurringApplicabilityDuration
    FROM COMM_Discounts D1
    LEFT JOIN COMM_Discounts D2 ON D2.DiscountCode = D1.DiscountCode AND D2.PriceListID = @PriceListId
    WHERE D1.PriceListID = @CurrentPriceListId
        AND D1.DiscountCode IN (
            'FIBER_2022_DISABILITIESBILLING', 'FIBER_2022_DISABILITIESBILLING_RENEW',
            'FIBER_2022_ALL_DISABILITIESBILLING', 'FIBER_2022_ALL_DISABILITIESBILLING_RENEW',
            'FIBER_2022_WHITEAREA_DISABILITIESBILLING', 'FIBER_2022_WHITEAREA_DISABILITIESBILLING_RENEW',
            'FIBER_2022_ALL_WHITEAREA_DISABILITIESBILLING', 'FIBER_2022_ALL_WHITEAREA_DISABILITIESBILLING_RENEW',
            'FIBER_PRO_DISABILITIESBILLING', 'FIBER_PRO_DISABILITIESBILLING_RENEW',
            'FIBER_FTTC_DISABILITIESBILLING', 'FIBER_FTTC_DISABILITIESBILLING_RENEW',
            'FIBER_FTTC_ALL_DISABILITIESBILLING', 'FIBER_FTTC_ALL_DISABILITIESBILLING_RENEW',
            'FIBER_FTTC_PRO_DISABILITIESBILLING', 'FIBER_FTTC_PRO_DISABILITIESBILLING_RENEW')
        AND D2.DiscountId IS NULL

END

COMMIT
