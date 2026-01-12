USE ArubaCommSys

SET XACT_ABORT ON
GO

DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_23A')
DECLARE @GenericDiscountProductId INT = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC')


BEGIN TRANSACTION


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_PRO_VC_MASTERCARD15X12')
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
            'FIBER_PRO_VC_MASTERCARD15X12',
            'Voucher Mastercard 15%x12m for Fibra Aruba PRO',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'),
            2,
            'VC_MASTERCARD15X12',
            NULL,
            0.15,
            1,
            @GenericDiscountProductId,
            12,
            GETUTCDATE(),
            NULL,
            12
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_PRO_VC_MASTERCARD15X12_RENEW')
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
            'FIBER_PRO_VC_MASTERCARD15X12_RENEW',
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
      FROM COMM_Discounts WHERE DiscountCode = 'FIBER_PRO_VC_MASTERCARD15X12'

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PRO_VC_MASTERCARD15X12')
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
            'FIBER_FTTC_PRO_VC_MASTERCARD15X12',
            'Voucher Mastercard 15%x12m for FTTC Aruba PRO',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'),
            2,
            'VC_MASTERCARD15X12',
            NULL,
            0.15,
            1,
            @GenericDiscountProductId,
            12,
            GETUTCDATE(),
            NULL,
            12
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PRO_VC_MASTERCARD15X12_RENEW')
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
            'FIBER_FTTC_PRO_VC_MASTERCARD15X12_RENEW',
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
      FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PRO_VC_MASTERCARD15X12'

END

-------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_VC_LOTTOMATICA20X6')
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
            'FIBER_2022_VC_LOTTOMATICA20X6',
            'Voucher Lottomatica 20%x6m for Fibra Aruba',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022'),
            2,
            'VC_LOTTOMATICA20X6',
            NULL,
            0.2,
            1,
            @GenericDiscountProductId,
            6,
            GETUTCDATE(),
            NULL,
            6
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_VC_LOTTOMATICA20X6_RENEW')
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
            'FIBER_2022_VC_LOTTOMATICA20X6_RENEW',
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
      FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_VC_LOTTOMATICA20X6'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WA_VC_LOTTOMATICA20X6')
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
            'FIBER_2022_WA_VC_LOTTOMATICA20X6',
            'Voucher Lottomatica 20%x6m for Fibra Aruba Aree Bianche',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'),
            2,
            'VC_LOTTOMATICA20X6',
            NULL,
            0.2,
            1,
            @GenericDiscountProductId,
            6,
            GETUTCDATE(),
            NULL,
            6
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WA_VC_LOTTOMATICA20X6_RENEW')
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
            'FIBER_2022_WA_VC_LOTTOMATICA20X6_RENEW',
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
      FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WA_VC_LOTTOMATICA20X6'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_VC_LOTTOMATICA20X6')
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
            'FIBER_2022_ALL_VC_LOTTOMATICA20X6',
            'Voucher Lottomatica 20%x6m for Fibra Aruba All-in',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'),
            2,
            'VC_LOTTOMATICA20X6',
            NULL,
            0.2,
            1,
            @GenericDiscountProductId,
            6,
            GETUTCDATE(),
            NULL,
            6
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_VC_LOTTOMATICA20X6_RENEW')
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
            'FIBER_2022_ALL_VC_LOTTOMATICA20X6_RENEW',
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
      FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_VC_LOTTOMATICA20X6'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WA_VC_LOTTOMATICA20X6')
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
            'FIBER_2022_ALL_WA_VC_LOTTOMATICA20X6',
            'Voucher Lottomatica 20%x6m for Fibra Aruba All-in Aree Bianche',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'),
            2,
            'VC_LOTTOMATICA20X6',
            NULL,
            0.2,
            1,
            @GenericDiscountProductId,
            6,
            GETUTCDATE(),
            NULL,
            6
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WA_VC_LOTTOMATICA20X6_RENEW')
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
            'FIBER_2022_ALL_WA_VC_LOTTOMATICA20X6_RENEW',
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
      FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WA_VC_LOTTOMATICA20X6'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_PRO_VC_LOTTOMATICA20X6')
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
            'FIBER_PRO_VC_LOTTOMATICA20X6',
            'Voucher Lottomatica 20%x6m for Fibra Aruba PRO',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'),
            2,
            'VC_LOTTOMATICA20X6',
            NULL,
            0.2,
            1,
            @GenericDiscountProductId,
            6,
            GETUTCDATE(),
            NULL,
            6
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_PRO_VC_LOTTOMATICA20X6_RENEW')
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
            'FIBER_PRO_VC_LOTTOMATICA20X6_RENEW',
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
      FROM COMM_Discounts WHERE DiscountCode = 'FIBER_PRO_VC_LOTTOMATICA20X6'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_VC_LOTTOMATICA20X6')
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
            'FIBER_FTTC_VC_LOTTOMATICA20X6',
            'Voucher Lottomatica 20%x6m for FTTC Aruba',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
            2,
            'VC_LOTTOMATICA20X6',
            NULL,
            0.2,
            1,
            @GenericDiscountProductId,
            6,
            GETUTCDATE(),
            NULL,
            6
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_VC_LOTTOMATICA20X6_RENEW')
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
            'FIBER_FTTC_VC_LOTTOMATICA20X6_RENEW',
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
      FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_VC_LOTTOMATICA20X6'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_VC_LOTTOMATICA20X6')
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
            'FIBER_FTTC_ALL_VC_LOTTOMATICA20X6',
            'Voucher Lottomatica 20%x6m for FTTC Aruba All-in',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
            2,
            'VC_LOTTOMATICA20X6',
            NULL,
            0.2,
            1,
            @GenericDiscountProductId,
            6,
            GETUTCDATE(),
            NULL,
            6
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_VC_LOTTOMATICA20X6_RENEW')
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
            'FIBER_FTTC_ALL_VC_LOTTOMATICA20X6_RENEW',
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
      FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_VC_LOTTOMATICA20X6'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PRO_VC_LOTTOMATICA20X6')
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
            'FIBER_FTTC_PRO_VC_LOTTOMATICA20X6',
            'Voucher Lottomatica 20%x6m for FTTC Aruba PRO',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'),
            2,
            'VC_LOTTOMATICA20X6',
            NULL,
            0.2,
            1,
            @GenericDiscountProductId,
            6,
            GETUTCDATE(),
            NULL,
            6
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PRO_VC_LOTTOMATICA20X6_RENEW')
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
            'FIBER_FTTC_PRO_VC_LOTTOMATICA20X6_RENEW',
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
      FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PRO_VC_LOTTOMATICA20X6'

END


COMMIT