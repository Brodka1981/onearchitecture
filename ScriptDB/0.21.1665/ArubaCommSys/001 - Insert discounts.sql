USE ArubaCommSys

SET XACT_ABORT ON
GO

BEGIN TRANSACTION

DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_23A')
DECLARE @GenericDiscountProductId INT = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC')


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_VC_FIBRA1EURO')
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
            'FIBER_2022_VC_FIBRA1EURO',
            'Voucher 1 Euro for Fibra Aruba',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022'),
            2,
            'VC_FIBRA1EURO',
            0.82,
            0.00,
            1,
            @GenericDiscountProductId,
            1,
            GETUTCDATE(),
            NULL,
            NULL
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WA_VC_FIBRA1EURO')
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
            'FIBER_2022_WA_VC_FIBRA1EURO',
            'Voucher 1 Euro for Fibra Aruba Aree Bianche',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'),
            2,
            'VC_FIBRA1EURO',
            0.82,
            0.00,
            1,
            @GenericDiscountProductId,
            1,
            GETUTCDATE(),
            NULL,
            NULL
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_VC_FIBRA1EURO')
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
            'FIBER_2022_ALL_VC_FIBRA1EURO',
            'Voucher 1 Euro for Fibra Aruba All-in',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'),
            2,
            'VC_FIBRA1EURO',
            0.82,
            0.00,
            1,
            @GenericDiscountProductId,
            1,
            GETUTCDATE(),
            NULL,
            NULL
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WA_VC_FIBRA1EURO')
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
            'FIBER_2022_ALL_WA_VC_FIBRA1EURO',
            'Voucher 1 Euro for Fibra Aruba All-in Aree Bianche',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'),
            2,
            'VC_FIBRA1EURO',
            0.82,
            0.00,
            1,
            @GenericDiscountProductId,
            1,
            GETUTCDATE(),
            NULL,
            NULL
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_PRO_VC_FIBRA1EURO')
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
            'FIBER_PRO_VC_FIBRA1EURO',
            'Voucher 1 Euro for Fibra Aruba PRO',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'),
            2,
            'VC_FIBRA1EURO',
            0.82,
            0.00,
            1,
            @GenericDiscountProductId,
            1,
            GETUTCDATE(),
            NULL,
            NULL
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_VC_FIBRA1EURO')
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
            'FIBER_FTTC_VC_FIBRA1EURO',
            'Voucher 1 Euro for FTTC Aruba',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
            2,
            'VC_FIBRA1EURO',
            0.82,
            0.00,
            1,
            @GenericDiscountProductId,
            1,
            GETUTCDATE(),
            NULL,
            NULL
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_VC_FIBRA1EURO')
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
            'FIBER_FTTC_ALL_VC_FIBRA1EURO',
            'Voucher 1 Euro for FTTC Aruba All-in',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
            2,
            'VC_FIBRA1EURO',
            0.82,
            0.00,
            1,
            @GenericDiscountProductId,
            1,
            GETUTCDATE(),
            NULL,
            NULL
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PRO_VC_FIBRA1EURO')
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
            'FIBER_FTTC_PRO_VC_FIBRA1EURO',
            'Voucher 1 Euro for FTTC Aruba PRO',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'),
            2,
            'VC_FIBRA1EURO',
            0.82,
            0.00,
            1,
            @GenericDiscountProductId,
            1,
            GETUTCDATE(),
            NULL,
            NULL
      )
END


COMMIT