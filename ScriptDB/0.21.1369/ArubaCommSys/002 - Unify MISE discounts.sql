USE ArubaCommSys
GO

SET XACT_ABORT ON
GO

BEGIN TRANSACTION


UPDATE COMM_Discounts
SET ValidityEndUtc = ValidityBeginUtc
WHERE ValidityEndUtc IS NULL AND DiscountCode IN (
	'FIBER_MISE_ALL_GOV_OF', 
	'FIBER_MISE_ALL_GOV_OF_RENEW', 
	'FIBER_MISE_ALL_GOV_FW', 
	'FIBER_MISE_ALL_GOV_FW_RENEW', 
	'FIBER_MISE_ALL_ARU_FW', 
	'FIBER_MISE_ALL_ARU_FW_RENEW', 
	'FIBER_MISE_XL_GOV_OF',
	'FIBER_MISE_XL_GOV_OF_RENEW'
)

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_MISE_XL_GOV')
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
	  SELECT
		'FIBER_MISE_XL_GOV',
		'Government monthly contribution for Fibra Aruba PRO XL MISE',
		BrandID,
		PriceListID,
		ProductID,
		PricingTypeID,
		NULL,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        NULL,
        RecurringApplicabilityDuration
	FROM COMM_Discounts WHERE DiscountCode = 'FIBER_MISE_XL_GOV_OF'
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_MISE_XL_GOV_RENEW')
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
	  SELECT
		'FIBER_MISE_XL_GOV_RENEW',
		'Government monthly contribution for Fibra Aruba PRO XL MISE',
		BrandID,
		PriceListID,
		ProductID,
		PricingTypeID,
		'FIBER_MISE_XL_GOV',
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        NULL,
        RecurringApplicabilityDuration
	FROM COMM_Discounts WHERE DiscountCode = 'FIBER_MISE_XL_GOV_OF_RENEW'
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_MISE_ALL_GOV')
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
	  SELECT
		'FIBER_MISE_ALL_GOV',
		'Government monthly contribution for Fibra Aruba PRO MISE',
		BrandID,
		PriceListID,
		ProductID,
		PricingTypeID,
		NULL,
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        NULL,
        RecurringApplicabilityDuration
	FROM COMM_Discounts WHERE DiscountCode = 'FIBER_MISE_ALL_GOV_OF'
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_MISE_ALL_GOV_RENEW')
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
	  SELECT
		'FIBER_MISE_ALL_GOV_RENEW',
		'Government monthly contribution for Fibra Aruba PRO MISE',
		BrandID,
		PriceListID,
		ProductID,
		PricingTypeID,
		'FIBER_MISE_ALL_GOV',
        DiscountRate,
        BehaviourType,
        ProductIdDiscount,
        ApplyDuration,
        ValidityBeginUtc,
        NULL,
        RecurringApplicabilityDuration
	FROM COMM_Discounts WHERE DiscountCode = 'FIBER_MISE_ALL_GOV_OF_RENEW'
END


COMMIT