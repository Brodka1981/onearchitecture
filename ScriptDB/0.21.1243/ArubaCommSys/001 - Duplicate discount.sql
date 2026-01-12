USE ArubaCommSys

SET XACT_ABORT ON
GO

BEGIN TRANSACTION 

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_PROMOAUGUST2022')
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
		BehaviourType,
		ProductIdDiscount,
		ApplyDuration,
		ValidityBeginUtc,
		ValidityEndUtc,
		ApplyToOrder,
		RecurringApplicabilityDuration
	) 
	SELECT 
		'FIBER_2022_PROMOAUGUST2022',
		'August 2022 promo for Fibra Aruba 2022',
		BrandID,
		PriceListID,
		ProductID,
		PricingTypeID,
		Context,
		Discount,
		BehaviourType,
		ProductIdDiscount,
		6,
		'2022-08-12 8:30:01',
		'2022-12-01 8:30',
		ApplyToOrder,
		6
	FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_PROMOAPRIL2022'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_PROMOAUGUST2022_RENEW')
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
		BehaviourType,
		ProductIdDiscount,
		ApplyDuration,
		ValidityBeginUtc,
		ValidityEndUtc,
		ApplyToOrder,
		RecurringApplicabilityDuration
	) 
	SELECT 
		'FIBER_2022_PROMOAUGUST2022_RENEW',
		'August 2022 promo for Fibra Aruba 2022',
		BrandID,
		PriceListID,
		ProductID,
		PricingTypeID,
		'FIBER_2022_PROMOAUGUST2022',
		Discount,
		BehaviourType,
		ProductIdDiscount,
		6,
		'2022-08-12 8:30:01',
		NULL,
		ApplyToOrder,
		6
	FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_PROMOAPRIL2022_RENEW'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WA_PROMOAUGUST2022')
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
		BehaviourType,
		ProductIdDiscount,
		ApplyDuration,
		ValidityBeginUtc,
		ValidityEndUtc,
		ApplyToOrder,
		RecurringApplicabilityDuration
	) 
	SELECT 
		'FIBER_2022_WA_PROMOAUGUST2022',
		'August 2022 promo for Fibra Aruba 2022 Aree Bianche',
		BrandID,
		PriceListID,
		ProductID,
		PricingTypeID,
		Context,
		Discount,
		BehaviourType,
		ProductIdDiscount,
		6,
		'2022-08-12 8:30:01',
		'2022-12-01 8:30',
		ApplyToOrder,
		6
	FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WA_PROMOAPRIL2022'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WA_PROMOAUGUST2022_RENEW')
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
		BehaviourType,
		ProductIdDiscount,
		ApplyDuration,
		ValidityBeginUtc,
		ValidityEndUtc,
		ApplyToOrder,
		RecurringApplicabilityDuration
	) 
	SELECT 
		'FIBER_2022_WA_PROMOAUGUST2022_RENEW',
		'August 2022 promo for Fibra Aruba 2022 Aree Bianche',
		BrandID,
		PriceListID,
		ProductID,
		PricingTypeID,
		'FIBER_2022_WA_PROMOAUGUST2022',
		Discount,
		BehaviourType,
		ProductIdDiscount,
		6,
		'2022-08-12 8:30:01',
		NULL,
		ApplyToOrder,
		6
	FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WA_PROMOAPRIL2022_RENEW'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_PROMOAUGUST2022')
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
		BehaviourType,
		ProductIdDiscount,
		ApplyDuration,
		ValidityBeginUtc,
		ValidityEndUtc,
		ApplyToOrder,
		RecurringApplicabilityDuration
	) 
	SELECT 
		'FIBER_2022_ALL_PROMOAUGUST2022',
		'August 2022 promo for Fibra All In',
		BrandID,
		PriceListID,
		ProductID,
		PricingTypeID,
		Context,
		Discount,
		BehaviourType,
		ProductIdDiscount,
		6,
		'2022-08-26 8:30:01',
		'2022-12-15 8:30',
		ApplyToOrder,
		6
	FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_PROMOMAY2022'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_PROMOAUGUST2022_RENEW')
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
		BehaviourType,
		ProductIdDiscount,
		ApplyDuration,
		ValidityBeginUtc,
		ValidityEndUtc,
		ApplyToOrder,
		RecurringApplicabilityDuration
	) 
	SELECT 
		'FIBER_2022_ALL_PROMOAUGUST2022_RENEW',
		'August 2022 promo for Fibra All In',
		BrandID,
		PriceListID,
		ProductID,
		PricingTypeID,
		'FIBER_2022_ALL_PROMOAUGUST2022',
		Discount,
		BehaviourType,
		ProductIdDiscount,
		6,
		'2022-08-26 8:30:01',
		NULL,
		ApplyToOrder,
		6
	FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_PROMOMAY2022_RENEW'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WA_PROMOAUGUST2022')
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
		BehaviourType,
		ProductIdDiscount,
		ApplyDuration,
		ValidityBeginUtc,
		ValidityEndUtc,
		ApplyToOrder,
		RecurringApplicabilityDuration
	) 
	SELECT 
		'FIBER_2022_ALL_WA_PROMOAUGUST2022',
		'August 2022 promo for Fibra All In Aree Bianche',
		BrandID,
		PriceListID,
		ProductID,
		PricingTypeID,
		Context,
		Discount,
		BehaviourType,
		ProductIdDiscount,
		6,
		'2022-08-26 8:30:01',
		'2022-12-15 8:30',
		ApplyToOrder,
		6
	FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WA_PROMOMAY2022'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WA_PROMOAUGUST2022_RENEW')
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
		BehaviourType,
		ProductIdDiscount,
		ApplyDuration,
		ValidityBeginUtc,
		ValidityEndUtc,
		ApplyToOrder,
		RecurringApplicabilityDuration
	) 
	SELECT 
		'FIBER_2022_ALL_WA_PROMOAUGUST2022_RENEW',
		'August 2022 promo for Fibra All In Aree Bianche',
		BrandID,
		PriceListID,
		ProductID,
		PricingTypeID,
		'FIBER_2022_ALL_WA_PROMOAUGUST2022',
		Discount,
		BehaviourType,
		ProductIdDiscount,
		6,
		'2022-08-26 8:30:01',
		NULL,
		ApplyToOrder,
		6
	FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WA_PROMOMAY2022_RENEW'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PROMOAUGUST2022')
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
		BehaviourType,
		ProductIdDiscount,
		ApplyDuration,
		ValidityBeginUtc,
		ValidityEndUtc,
		ApplyToOrder,
		RecurringApplicabilityDuration
	)
	SELECT
		'FIBER_FTTC_PROMOAUGUST2022',
		'August 2022 promo for FTTC Aruba',
		BrandID,
		PriceListID,
		ProductID,
		PricingTypeID,
		Context,
		Discount,
		BehaviourType,
		ProductIdDiscount,
		6,
		'2022-08-12 8:30:01',
		'2022-12-01 8:30',
		ApplyToOrder,
		6
	FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PROMOAPRIL2022'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PROMOAUGUST2022_RENEW')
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
		BehaviourType,
		ProductIdDiscount,
		ApplyDuration,
		ValidityBeginUtc,
		ValidityEndUtc,
		ApplyToOrder,
		RecurringApplicabilityDuration
	)
	SELECT
		'FIBER_FTTC_PROMOAUGUST2022_RENEW',
		'August 2022 promo for FTTC Aruba',
		BrandID,
		PriceListID,
		ProductID,
		PricingTypeID,
		'FIBER_FTTC_PROMOAUGUST2022',
		Discount,
		BehaviourType,
		ProductIdDiscount,
		6,
		'2022-08-12 8:30:01',
		NULL,
		ApplyToOrder,
		6
	FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_PROMOAPRIL2022_RENEW'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_PROMOAUGUST2022')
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
		BehaviourType,
		ProductIdDiscount,
		ApplyDuration,
		ValidityBeginUtc,
		ValidityEndUtc,
		ApplyToOrder,
		RecurringApplicabilityDuration
	)
	SELECT
		'FIBER_FTTC_ALL_PROMOAUGUST2022',
		'August 2022 promo for FTTC All In',
		BrandID,
		PriceListID,
		ProductID,
		PricingTypeID,
		Context,
		Discount,
		BehaviourType,
		ProductIdDiscount,
		6,
		'2022-08-26 8:30:01',
		'2022-12-15 8:30',
		ApplyToOrder,
		6
	FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_PROMOMAY2022'

END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_PROMOAUGUST2022_RENEW')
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
		BehaviourType,
		ProductIdDiscount,
		ApplyDuration,
		ValidityBeginUtc,
		ValidityEndUtc,
		ApplyToOrder,
		RecurringApplicabilityDuration
	)
	SELECT
		'FIBER_FTTC_ALL_PROMOAUGUST2022_RENEW',
		'August 2022 promo for FTTC All In',
		BrandID,
		PriceListID,
		ProductID,
		PricingTypeID,
		'FIBER_FTTC_ALL_PROMOAUGUST2022',
		Discount,
		BehaviourType,
		ProductIdDiscount,
		6,
		'2022-08-26 8:30:01',
		NULL,
		ApplyToOrder,
		6
	FROM COMM_Discounts WHERE DiscountCode = 'FIBER_FTTC_ALL_PROMOMAY2022_RENEW'

END


COMMIT