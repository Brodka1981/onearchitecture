USE ArubaCommSys

SET XACT_ABORT ON
GO

BEGIN TRANSACTION

DECLARE @PriceListCode VARCHAR(50) = 'CONNECTIVITY_22A'
DECLARE @PriceListName VARCHAR(50) = 'CONNECTIVITY Fiber 2022'
DECLARE @PriceListValidityStartDate DATETIME = '2022-02-01'


DECLARE @CompanyId INT = (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA')
DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @VatRateId INT = 1
DECLARE @CurrencyId INT = (SELECT CurrencyID FROM COMM_Currencies where CurrencyCode = 'EUR')
DECLARE @PeriodTypeID INT = (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i')
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = @PriceListCode)
DECLARE @OldPriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_21B')
DECLARE @MasterCategoryId INT = (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'CONNECTIVITY')
DECLARE @FiberCategoryId INT = (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER')
DECLARE @DiscountCategoryId INT = (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_DISCOUNTS')
DECLARE @AddonCategoryId INT = (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_ADDONS')



IF NOT EXISTS(SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE')
BEGIN

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           ('FIBER_ADDON_VOICE',
            'Aruba Fonia',
            @VatRateId,
            @CompanyId,
            @AddonCategoryId,
            'Aruba Fonia')
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'))
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), 5603, NULL)
END

IF NOT EXISTS(SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_2022')
BEGIN

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           ('FIBER_2022',
            'Fibra Aruba',
            @VatRateId,
            @CompanyId,
            @FiberCategoryId,
            'Fibra Aruba')
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022') AND ProductFeatureCode = 'AVAILABILITY_AREA')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022'), 'AVAILABILITY_AREA', 'Area where service is available', 'AB', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022'))
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022'), 5601 , NULL)
END

IF NOT EXISTS(SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA')
BEGIN

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           ('FIBER_2022_WHITEAREA',
            'Fibra Aruba Aree Bianche',
            @VatRateId,
            @CompanyId,
            @FiberCategoryId,
            'Fibra Aruba Aree Bianche')
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA') AND ProductFeatureCode = 'AVAILABILITY_AREA')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'), 'AVAILABILITY_AREA', 'Area where service is available', 'CD', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'))
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'), 5602 , NULL)
END

IF NOT EXISTS(SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL')
BEGIN

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           ('FIBER_2022_ALL',
            'Fibra All In',
            @VatRateId,
            @CompanyId,
            @FiberCategoryId,
            'Fibra All In')
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND ProductFeatureCode = 'AVAILABILITY_AREA')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 'AVAILABILITY_AREA', 'Area where service is available', 'AB', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'))
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 5607 , NULL)
END

IF NOT EXISTS(SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA')
BEGIN

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           ('FIBER_2022_ALL_WHITEAREA',
            'Fibra All In Aree Bianche',
            @VatRateId,
            @CompanyId,
            @FiberCategoryId,
            'Fibra All In Aree Bianche')
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA') AND ProductFeatureCode = 'AVAILABILITY_AREA')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'), 'AVAILABILITY_AREA', 'Area where service is available', 'CD', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'))
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'), 5608 , NULL)
END


UPDATE COMM_Products SET [Name] = 'Fibra Aruba', DisplayName = 'Fibra Aruba' WHERE ProductCode = 'FIBER_2022'
UPDATE COMM_Products SET [Name] = 'Fibra Aruba Aree Bianche', DisplayName = 'Fibra Aruba Aree Bianche' WHERE ProductCode = 'FIBER_2022_WHITEAREA'
UPDATE COMM_Products SET [Name] = 'Fibra All In', DisplayName = 'Fibra All In' WHERE ProductCode = 'FIBER_2022_ALL'
UPDATE COMM_Products SET [Name] = 'Fibra All In Aree Bianche', DisplayName = 'Fibra All In Aree Bianche' WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'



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

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListID = @PriceListId)
BEGIN

	-- take previous pricelist as a base for the new pricelist
	INSERT INTO COMM_PriceListElements(Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID, CreatedOnUtc, CreatedBy)
	SELECT Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, @PriceListId, GETUTCDATE(), 'system' FROM COMM_PriceListElements PLE1 
	WHERE PLE1.PriceListID = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_21B')
		AND NOT EXISTS (SELECT 1 FROM COMM_PriceListElements PLE2 WHERE PLE2.PriceListID = @PriceListId AND PLE2.ProductID = PLE1.ProductID AND PLE2.PricingTypeID = PLE1.PricingTypeID)

END

-- do not include discountinued products in the new pricelist
DELETE FROM COMM_PriceListElements
WHERE PriceListID = @PriceListId AND ProductID IN (SELECT ProductID FROM COMM_Products WHERE ProductCode IN (
      'FIBER_BASE', 'FIBER_ACTIVATION_BASE', 'FIBER_ACTIVATION_WHITEAREA', 'FIBER_SUPPORT_INCLUDED_BASE', 
      'FIBER_EXT', 'FIBER_ACTIVATION_BASE_EXT', 'FIBER_ACTIVATION_WHITEAREA_EXT', 'FIBER_SUPPORT_INCLUDED_EXT', 'FIBER_ROUTER_FRITZ_7530_EXT'
))

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022') AND PricingTypeID = 2)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (21.70,12,1,@PeriodTypeID,2,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022') AND PricingTypeID = 3)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (21.70,12,1,@PeriodTypeID,3,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA') AND PricingTypeID = 2)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (25.79,12,1,@PeriodTypeID,2,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA') AND PricingTypeID = 3)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (25.79,12,1,@PeriodTypeID,3,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND PricingTypeID = 2)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (24.51,12,1,@PeriodTypeID,2,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND PricingTypeID = 3)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (24.51,12,1,@PeriodTypeID,3,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA') AND PricingTypeID = 2)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (28.61,12,1,@PeriodTypeID,2,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA') AND PricingTypeID = 3)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (28.61,12,1,@PeriodTypeID,3,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND PricingTypeID = 2)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (3.28,12,1,@PeriodTypeID,2,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND PricingTypeID = 3)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (3.28,12,1,@PeriodTypeID,3,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @OldPriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND PricingTypeID = 2)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (3.28,12,1,@PeriodTypeID,2,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'),1,@OldPriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @OldPriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND PricingTypeID = 3)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (3.28,12,1,@PeriodTypeID,3,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'),1,@OldPriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END

-- update prices
-- in case if original entries were already deployed

UPDATE COMM_PriceListElements
SET Price = 1.80
WHERE PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530')

UPDATE COMM_PriceListElements
SET Price = 21.70
WHERE PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022')

UPDATE COMM_PriceListElements
SET Price = 25.79
WHERE PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA')

UPDATE COMM_PriceListElements
SET Price = 24.51
WHERE PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL')

UPDATE COMM_PriceListElements
SET Price = 28.61
WHERE PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA')

UPDATE COMM_PriceListElements
SET Price = 3.28
WHERE PriceListID IN (@PriceListId, @OldPriceListId) AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE')



-- it's more clear to use specific (product based) addon rules than generic (category based) rules
DELETE FROM COMM_CatalogRules
WHERE ProductCategoryAID IN(SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode IN('FIBER_ACTIVATION', 'FIBER_SUPPORT'))
	AND CatalogRuleTypeID = 2

-- incompatibility rules are only useful for addons that can be selected by customer
DELETE FROM COMM_CatalogRules
WHERE ProductAID IN(SELECT ProductID FROM COMM_Products WHERE ProductCode IN('FIBER_ACTIVATION_WHITEAREA', 'FIBER_ACTIVATION_WHITEAREA_EXT', 'FIBER_ACTIVATION_BASE', 'FIBER_ACTIVATION_BASE_EXT'))
	AND CatalogRuleTypeID = 3




-- standard activation addons
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ACTIVATION_BASE') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_BASE'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ACTIVATION_BASE'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_BASE'), 1, 1)
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ACTIVATION_BASE_EXT') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXT'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ACTIVATION_BASE_EXT'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXT'), 1, 1)
END

-- whitearea activation addons
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ACTIVATION_WHITEAREA') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_BASE'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ACTIVATION_WHITEAREA'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_BASE'), 0, 1)
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ACTIVATION_WHITEAREA_EXT') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXT'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ACTIVATION_WHITEAREA_EXT'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXT'), 0, 1)
END

-- support addons
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductCategoryAID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_SUPPORT') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_BASE'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductCategoryAID, ProductBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_SUPPORT'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_BASE'), 1, 1)
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductCategoryAID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_SUPPORT') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXT'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductCategoryAID, ProductBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_SUPPORT'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXT'), 1, 1)
END

-- new root products
IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022') AND CatalogRuleTypeID = 1)
BEGIN
     INSERT INTO COMM_CatalogRules (ProductAID, CatalogRuleTypeID, BrandID)
     VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022'), 1, @BrandId)
END

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA') AND CatalogRuleTypeID = 1)
BEGIN
     INSERT INTO COMM_CatalogRules (ProductAID, CatalogRuleTypeID, BrandID)
     VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'), 1, @BrandId)
END

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND CatalogRuleTypeID = 1)
BEGIN
     INSERT INTO COMM_CatalogRules (ProductAID, CatalogRuleTypeID, BrandID)
     VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 1, @BrandId)
END

IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA') AND CatalogRuleTypeID = 1)
BEGIN
     INSERT INTO COMM_CatalogRules (ProductAID, CatalogRuleTypeID, BrandID)
     VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'), 1, @BrandId)
END

-- voice as an addon

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ProductCategoryBID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductCategoryBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'), 0, 1)
END

-- required addons for "all in" fibers

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 1, 1)
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'), 1, 1)
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 1, 1)
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'), 1, 1)
END


-- base configs
DECLARE @NewBaseConfigId INT

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_2022_ALL')
BEGIN
     INSERT INTO COMM_BaseConfigurations (BrandID, CategoryID, [Name], DisplayName, MainProductCode)
     VALUES (@BrandId, @FiberCategoryId, 'Fibra All In', 'Fibra All In', 'FIBER_2022_ALL')

     SET @NewBaseConfigId = SCOPE_IDENTITY()

     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES (@NewBaseConfigId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), 1)

     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES (@NewBaseConfigId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_2022_ALL_WHITEAREA')
BEGIN
     INSERT INTO COMM_BaseConfigurations (BrandID, CategoryID, [Name], DisplayName, MainProductCode)
     VALUES (@BrandId, @FiberCategoryId, 'Fibra All In Aree Bianche', 'Fibra All In Aree Bianche', 'FIBER_2022_ALL_WHITEAREA')

     SET @NewBaseConfigId = SCOPE_IDENTITY()

     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES (@NewBaseConfigId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), 1)

     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES (@NewBaseConfigId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), 1)
END

UPDATE COMM_BaseConfigurations SET [Name] = 'Fibra All In', DisplayName = 'Fibra All In' WHERE MainProductCode = 'FIBER_2022_ALL'
UPDATE COMM_BaseConfigurations SET [Name] = 'Fibra All In Aree Bianche', DisplayName = 'Fibra All In Aree Bianche' WHERE MainProductCode = 'FIBER_2022_ALL_WHITEAREA'


-- price modifiers for "all in" fibers

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 3, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 3, 1)
END


IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'), 3, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'), 3, 1)
END



-- DISCOUNTS

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_LAUNCH')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Discount, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_2022_LAUNCH', 'Launch promo for Fibra Aruba 2022', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022'), 2, 7.2, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC'), 12, '2022-02-01 00:00:00', '2022-04-11 23:59:59', 12)
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_LAUNCH_RENEW')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Context, Discount, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_2022_LAUNCH_RENEW', 'Launch promo for Fibra Aruba 2022', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022'), 3, 'FIBER_2022_LAUNCH', 7.2, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC'), 12, '2022-02-01 00:00:00', NULL, 12)
END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WA_LAUNCH')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Discount, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_2022_WA_LAUNCH', 'Launch promo for Fibra Aruba 2022 Aree Bianche', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'), 2, 7.19, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC'), 12, '2022-02-01 00:00:00', '2022-04-11 23:59:59', 12)
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_WA_LAUNCH_RENEW')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Context, Discount, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_2022_WA_LAUNCH_RENEW', 'Launch promo for Fibra Aruba 2022 Aree Bianche', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'), 3, 'FIBER_2022_WA_LAUNCH', 7.19, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC'), 12, '2022-02-01 00:00:00', NULL, 12)
END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_LAUNCH')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Discount, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_2022_ALL_LAUNCH', 'Launch promo for Fibra All In', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 2, 8.21, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC'), 12, '2022-02-01 00:00:00', '2022-04-26 23:59:59', 12)
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_LAUNCH_RENEW')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Context, Discount, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_2022_ALL_LAUNCH_RENEW', 'Launch promo for Fibra All In', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), 3, 'FIBER_2022_ALL_LAUNCH', 8.21, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC'), 12, '2022-02-01 00:00:00', NULL, 12)
END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WA_LAUNCH')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Discount, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_2022_ALL_WA_LAUNCH', 'Launch promo for Fibra All In Aree Bianche', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'), 2, 8.21, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC'), 12, '2022-02-01 00:00:00', '2022-04-26 23:59:59', 12)
END

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_2022_ALL_WA_LAUNCH_RENEW')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Context, Discount, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_2022_ALL_WA_LAUNCH_RENEW', 'Launch promo for Fibra All In Aree Bianche', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'), 3, 'FIBER_2022_ALL_WA_LAUNCH', 8.21, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC'), 12, '2022-02-01 00:00:00', NULL, 12)
END

-- in case if original entries were already deployed

UPDATE COMM_Discounts SET DiscountDescription = 'Launch promo for Fibra Aruba 2022' WHERE DiscountCode IN ('FIBER_2022_LAUNCH', 'FIBER_2022_LAUNCH_RENEW')
UPDATE COMM_Discounts SET DiscountDescription = 'Launch promo for Fibra Aruba 2022 Aree Bianche' WHERE DiscountCode IN ('FIBER_2022_WA_LAUNCH', 'FIBER_2022_WA_LAUNCH_RENEW')
UPDATE COMM_Discounts SET DiscountDescription = 'Launch promo for Fibra All In' WHERE DiscountCode IN ('FIBER_2022_ALL_LAUNCH', 'FIBER_2022_ALL_LAUNCH_RENEW')
UPDATE COMM_Discounts SET DiscountDescription = 'Launch promo for Fibra All In Aree Bianche' WHERE DiscountCode IN ('FIBER_2022_ALL_WA_LAUNCH', 'FIBER_2022_ALL_WA_LAUNCH_RENEW')

UPDATE COMM_Discounts SET Discount = 7.2 WHERE DiscountCode IN ('FIBER_2022_LAUNCH', 'FIBER_2022_LAUNCH_RENEW')
UPDATE COMM_Discounts SET Discount = 7.19 WHERE DiscountCode IN ('FIBER_2022_WA_LAUNCH', 'FIBER_2022_WA_LAUNCH_RENEW')
UPDATE COMM_Discounts SET Discount = 8.21 WHERE DiscountCode IN ('FIBER_2022_ALL_LAUNCH', 'FIBER_2022_ALL_LAUNCH_RENEW')
UPDATE COMM_Discounts SET Discount = 8.21 WHERE DiscountCode IN ('FIBER_2022_ALL_WA_LAUNCH', 'FIBER_2022_ALL_WA_LAUNCH_RENEW')

UPDATE COMM_Discounts SET ValidityBeginUtc = '2022-02-01 00:00:00', ValidityEndUtc = '2022-04-11 23:59:59' WHERE DiscountCode IN ('FIBER_2022_LAUNCH', 'FIBER_2022_WA_LAUNCH')
UPDATE COMM_Discounts SET ValidityBeginUtc = '2022-02-01 00:00:00', ValidityEndUtc = NULL WHERE DiscountCode IN ('FIBER_2022_LAUNCH_RENEW', 'FIBER_2022_WA_LAUNCH_RENEW')
UPDATE COMM_Discounts SET ValidityBeginUtc = '2022-02-01 00:00:00', ValidityEndUtc = '2022-04-26 23:59:59' WHERE DiscountCode IN ('FIBER_2022_ALL_LAUNCH', 'FIBER_2022_ALL_WA_LAUNCH')
UPDATE COMM_Discounts SET ValidityBeginUtc = '2022-02-01 00:00:00', ValidityEndUtc = NULL WHERE DiscountCode IN ('FIBER_2022_ALL_LAUNCH_RENEW', 'FIBER_2022_ALL_WA_LAUNCH_RENEW')

COMMIT
