USE ArubaCommSys

SET XACT_ABORT ON
GO

BEGIN TRANSACTION

DECLARE @PriceListCode VARCHAR(50) = 'CONNECTIVITY_21B'
DECLARE @PriceListName VARCHAR(50) = 'CONNECTIVITY Revolution v1'
DECLARE @PriceListValidityStartDate DATETIME = GETUTCDATE()


DECLARE @CompanyId INT = (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA')
DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @VatRateId INT = 1
DECLARE @CurrencyId INT = (SELECT CurrencyID FROM COMM_Currencies where CurrencyCode = 'EUR')
DECLARE @PeriodTypeID INT = (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i')
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = @PriceListCode)
DECLARE @MasterCategoryId INT = (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'CONNECTIVITY')
DECLARE @FiberCategoryId INT = (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER')
DECLARE @DiscountCategoryId INT = (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_DISCOUNTS')



IF @DiscountCategoryId IS NULL
BEGIN
	
	INSERT INTO [dbo].[COMM_ProductCategories]
           ([ProductCategoryCode]
           ,[Name]
           ,[ParentCategoryID]
           ,[SellerSubjectID])
     VALUES
           ('FIBER_DISCOUNTS',
            'Discounts Fibra',
            @FiberCategoryId,
            @CompanyId)

	SET @DiscountCategoryId = SCOPE_IDENTITY()
END

IF NOT EXISTS(SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC')
BEGIN

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           ('FIBER_DISCOUNT_GENERIC',
            'Sconto',
            @VatRateId,
            @CompanyId,
            @DiscountCategoryId,
            'Sconto')
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC'))
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC'), 5543, NULL)
END

IF NOT EXISTS(SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_PROMONATALE2021')
BEGIN

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           ('FIBER_DISCOUNT_PROMONATALE2021',
            'Sconto per Promo Natalizia 2021',
            @VatRateId,
            @CompanyId,
            @DiscountCategoryId,
            'Sconto per Promo Natalizia 2021')
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_PROMONATALE2021'))
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_PROMONATALE2021'), 5544 , NULL)
END


SET @PriceListId = (SELECT PriceListID FROM COMM_PriceLists where PriceListCode = @PriceListCode)
IF @PriceListId IS NULL
BEGIN	
	INSERT INTO [dbo].[COMM_PriceLists]
           ([PriceListCode]
           ,[Name]
           ,[CurrencyID]
           ,[BrandID]
           ,[CompanyID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ValidityBeginUtc]
           ,[ProductCategoryID])
     VALUES
           (@PriceListCode,
            @PriceListName,
            @CurrencyId,
            @BrandId,
            @CompanyId,
            GETUTCDATE(),
            'system',
            null,
            null,
            @PriceListValidityStartDate,
            @MasterCategoryId)

	SET @PriceListId = SCOPE_IDENTITY()
END 

IF NOT EXISTS(SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = @PriceListId)
BEGIN

	-- take previous pricelist as a base for the new pricelist
	INSERT INTO COMM_PriceListElements(Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID, CreatedOnUtc, CreatedBy)
	SELECT Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, @PriceListId, GETUTCDATE(), 'system' FROM COMM_PriceListElements PLE1 
	WHERE PLE1.PriceListID = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_21A')
		AND NOT EXISTS (SELECT 1 FROM COMM_PriceListElements PLE2 WHERE PLE2.PriceListID = @PriceListId AND PLE2.ProductID = PLE1.ProductID AND PLE2.PricingTypeID = PLE1.PricingTypeID)

END

-- update Fibra and Fibra Extra monthly prices
UPDATE COMM_PriceListElements
SET Price = 21.70
WHERE PriceListID = @PriceListId AND PricingTypeID IN(2,3) AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_BASE')

UPDATE COMM_PriceListElements
SET Price = 24.50
WHERE PriceListID = @PriceListId AND PricingTypeID IN(2,3) AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXT')

-- make activation free
UPDATE COMM_PriceListElements
SET Price = 0,
	PricingTypeID = 1
WHERE PriceListID = @PriceListId AND PricingTypeID = 2 AND ProductID IN(SELECT ProductID FROM COMM_Products WHERE ProductCode IN('FIBER_ACTIVATION_BASE', 'FIBER_ACTIVATION_BASE_EXT'))

DELETE FROM COMM_PriceListElements
WHERE PriceListID = @PriceListId AND PricingTypeID = 3 AND ProductID IN(SELECT ProductID FROM COMM_Products WHERE ProductCode IN('FIBER_ACTIVATION_BASE', 'FIBER_ACTIVATION_BASE_EXT'))

-- fake product for discount vouchers no longer needed
DELETE FROM COMM_CatalogRules
WHERE ProductAID IN(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DISCOUNTVOUCHERS')

DELETE FROM COMM_PriceListElements
WHERE PriceListID = @PriceListId AND ProductID IN(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DISCOUNTVOUCHERS')

DELETE FROM COMM_BaseConfigurationsProducts WHERE ProductID IN(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DISCOUNTVOUCHERS')


UPDATE COMM_Products SET [Name] = 'Attivazione aree bianche', DisplayName = 'Attivazione aree bianche' WHERE ProductCode = 'FIBER_ACTIVATION_WHITEAREA'
UPDATE COMM_Products SET [Name] = 'Attivazione aree bianche (ext)', DisplayName = 'Attivazione aree bianche (ext)' WHERE ProductCode = 'FIBER_ACTIVATION_WHITEAREA_EXT'


-- DISCOUNTS

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_BASE_PROMONATALE2021')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Discount, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_BASE_PROMONATALE2021', 'Christmas 2021 promo for Fibra Aruba', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_BASE'), 2, 7.36, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_PROMONATALE2021'), 12, '2021-12-06 00:00:00', '2022-01-31 23:59:59', 12)
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_BASE_PROMONATALE2021_RENEW')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Context, Discount, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_BASE_PROMONATALE2021_RENEW', 'Christmas 2021 promo for Fibra Aruba', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_BASE'), 3, 'FIBER_BASE_PROMONATALE2021', 7.36, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_PROMONATALE2021'), 12, '2021-12-06 00:00:00', NULL, 12)
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_EXT_PROMONATALE2021')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Discount, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_EXT_PROMONATALE2021', 'Christmas 2021 promo for Fibra Aruba Extra', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_EXT'), 2, 4.25, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_PROMONATALE2021'), 12, '2021-12-06 00:00:00', '2022-01-31 23:59:59', 12)
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_EXT_PROMONATALE2021_RENEW')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Context, Discount, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_EXT_PROMONATALE2021_RENEW', 'Christmas 2021 promo for Fibra Aruba Extra', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_EXT'), 3, 'FIBER_EXT_PROMONATALE2021', 4.25, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_PROMONATALE2021'), 12, '2021-12-06 00:00:00', NULL, 12)
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_ACTIVATION_WHITEAREA_PROMONATALE2021')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, DiscountRate, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_ACTIVATION_WHITEAREA_PROMONATALE2021', 'Christmas 2021 promo for Attivazione aree bianche', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_ACTIVATION_WHITEAREA'), 2, 1, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC'), NULL, '2021-12-06 00:00:00', '2022-01-31 23:59:59', NULL)
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_ACTIVATION_WHITEAREA_PROMONATALE2021_RENEW')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Context, DiscountRate, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_ACTIVATION_WHITEAREA_PROMONATALE2021_RENEW', 'Christmas 2021 promo for Attivazione aree bianche', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_ACTIVATION_WHITEAREA'), 3, 'FIBER_ACTIVATION_WHITEAREA_PROMONATALE2021', 1, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC'), NULL, '2021-12-06 00:00:00', NULL, NULL)
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_ACTIVATION_WHITEAREA_EXT_PROMONATALE2021')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, DiscountRate, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_ACTIVATION_WHITEAREA_EXT_PROMONATALE2021', 'Christmas 2021 promo for Attivazione aree bianche (ext)', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_ACTIVATION_WHITEAREA_EXT'), 2, 1, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC'), NULL, '2021-12-06 00:00:00', '2022-01-31 23:59:59', NULL)
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_ACTIVATION_WHITEAREA_EXT_PROMONATALE21_RENEW')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Context, DiscountRate, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_ACTIVATION_WHITEAREA_EXT_PROMONATALE21_RENEW', 'Christmas 2021 promo for Attivazione aree bianche (ext)', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_ACTIVATION_WHITEAREA_EXT'), 3, 'FIBER_ACTIVATION_WHITEAREA_EXT_PROMONATALE2021', 1, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC'), NULL, '2021-12-06 00:00:00', NULL, NULL)
END


-- hotfixes made after deploying in TEST (this is why those changes were not made in the original INSERT statements)
UPDATE COMM_Discounts SET Discount = 4.26 WHERE DiscountCode IN('FIBER_EXT_PROMONATALE2021','FIBER_EXT_PROMONATALE2021_RENEW')


COMMIT
