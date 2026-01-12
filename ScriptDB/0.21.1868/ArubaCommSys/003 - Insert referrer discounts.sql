USE ArubaCommSys
GO


SET XACT_ABORT ON
GO

BEGIN TRANSACTION

DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_24C')
DECLARE @DiscountProductId INT = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_REFERRAL_P1A')
DECLARE @DiscountContext NVARCHAR(50) = 'REFERRAL_P1A_REWARD'
DECLARE @ValidityBeginUtc DATETIME = (CAST(GETUTCDATE() AS DATE))

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_2022_REFERRAL_P1A_REWARD')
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
            ApplyToOrder,
            RecurringApplicabilityDuration
      )
      VALUES (
            'FIBER_2022_REFERRAL_P1A_REWARD',
            'Referring person discount (Porta un amico) for Fibra Aruba',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022'),
            3,
            @DiscountContext,
            12.30,
            NULL,
            1,
            @DiscountProductId,
            1,
            @ValidityBeginUtc,
            NULL,
            1,
            NULL
      )

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_2022_WA_REFERRAL_P1A_REWARD')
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
            ApplyToOrder,
            RecurringApplicabilityDuration
      )
      VALUES (
            'FIBER_2022_WA_REFERRAL_P1A_REWARD',
            'Referring person discount (Porta un amico) for Fibra Aruba Aree Bianche',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'),
            3,
            @DiscountContext,
            12.30,
            NULL,
            1,
            @DiscountProductId,
            1,
            @ValidityBeginUtc,
            NULL,
            1,
            NULL
      )

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_2022_ALL_REFERRAL_P1A_REWARD')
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
            ApplyToOrder,
            RecurringApplicabilityDuration
      )
      VALUES (
            'FIBER_2022_ALL_REFERRAL_P1A_REWARD',
            'Referring person discount (Porta un amico) for Fibra Aruba All-in',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'),
            3,
            @DiscountContext,
            12.30,
            NULL,
            1,
            @DiscountProductId,
            1,
            @ValidityBeginUtc,
            NULL,
            1,
            NULL
      )

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_2022_ALL_WA_REFERRAL_P1A_REWARD')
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
            ApplyToOrder,
            RecurringApplicabilityDuration
      )
      VALUES (
            'FIBER_2022_ALL_WA_REFERRAL_P1A_REWARD',
            'Referring person discount (Porta un amico) for Fibra Aruba All-in Aree Bianche',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'),
            3,
            @DiscountContext,
            12.30,
            NULL,
            1,
            @DiscountProductId,
            1,
            @ValidityBeginUtc,
            NULL,
            1,
            NULL
      )

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_PRO_REFERRAL_P1A_REWARD')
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
            ApplyToOrder,
            RecurringApplicabilityDuration
      )
      VALUES (
            'FIBER_PRO_REFERRAL_P1A_REWARD',
            'Referring person discount (Porta un amico) for Fibra Aruba PRO',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'),
            3,
            @DiscountContext,
            12.30,
            NULL,
            1,
            @DiscountProductId,
            1,
            @ValidityBeginUtc,
            NULL,
            1,
            NULL
      )

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_REFERRAL_P1A_REWARD')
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
            ApplyToOrder,
            RecurringApplicabilityDuration
      )
      VALUES (
            'FIBER_FTTC_REFERRAL_P1A_REWARD',
            'Referring person discount (Porta un amico) for FTTC Aruba',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
            3,
            @DiscountContext,
            12.30,
            NULL,
            1,
            @DiscountProductId,
            1,
            @ValidityBeginUtc,
            NULL,
            1,
            NULL
      )

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_ALL_REFERRAL_P1A_REWARD')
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
            ApplyToOrder,
            RecurringApplicabilityDuration
      )
      VALUES (
            'FIBER_FTTC_ALL_REFERRAL_P1A_REWARD',
            'Referring person discount (Porta un amico) for FTTC Aruba All-in',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
            3,
            @DiscountContext,
            12.30,
            NULL,
            1,
            @DiscountProductId,
            1,
            @ValidityBeginUtc,
            NULL,
            1,
            NULL
      )

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_FTTC_PRO_REFERRAL_P1A_REWARD')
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
            ApplyToOrder,
            RecurringApplicabilityDuration
      )
      VALUES (
            'FIBER_FTTC_PRO_REFERRAL_P1A_REWARD',
            'Referring person discount (Porta un amico) for FTTC Aruba PRO',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'),
            3,
            @DiscountContext,
            12.30,
            NULL,
            1,
            @DiscountProductId,
            1,
            @ValidityBeginUtc,
            NULL,
            1,
            NULL
      )

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_MISE_ALL_REFERRAL_P1A_REWARD')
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
            ApplyToOrder,
            RecurringApplicabilityDuration
      )
      VALUES (
            'FIBER_MISE_ALL_REFERRAL_P1A_REWARD',
            'Referring person discount (Porta un amico) for Fibra Aruba PRO MISE',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'),
            3,
            @DiscountContext,
            12.30,
            NULL,
            1,
            @DiscountProductId,
            1,
            @ValidityBeginUtc,
            NULL,
            1,
            NULL
      )

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_MISE_XL_REFERRAL_P1A_REWARD')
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
            ApplyToOrder,
            RecurringApplicabilityDuration
      )
      VALUES (
            'FIBER_MISE_XL_REFERRAL_P1A_REWARD',
            'Referring person discount (Porta un amico) for Fibra Aruba PRO XL MISE',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            3,
            @DiscountContext,
            12.30,
            NULL,
            1,
            @DiscountProductId,
            1,
            @ValidityBeginUtc,
            NULL,
            1,
            NULL
      )

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_BASE_REFERRAL_P1A_REWARD')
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
            ApplyToOrder,
            RecurringApplicabilityDuration
      )
      VALUES (
            'FIBER_BASE_REFERRAL_P1A_REWARD',
            'Referring person discount (Porta un amico) for Fibra Aruba (old)',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_BASE'),
            3,
            @DiscountContext,
            12.30,
            NULL,
            1,
            @DiscountProductId,
            1,
            @ValidityBeginUtc,
            NULL,
            1,
            NULL
      )

END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE PriceListID = @PriceListId AND DiscountCode = 'FIBER_EXTRA_REFERRAL_P1A_REWARD')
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
            ApplyToOrder,
            RecurringApplicabilityDuration
      )
      VALUES (
            'FIBER_EXTRA_REFERRAL_P1A_REWARD',
            'Referring person discount (Porta un amico) for Fibra Aruba Extra',
            @BrandId,
            @PriceListId,
            (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_EXT'),
            3,
            @DiscountContext,
            12.30,
            NULL,
            1,
            @DiscountProductId,
            1,
            @ValidityBeginUtc,
            NULL,
            1,
            NULL
      )

END


COMMIT