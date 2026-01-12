USE ArubaCommSys

SET XACT_ABORT ON
GO

BEGIN TRANSACTION

DECLARE @PriceListCode VARCHAR(50) = 'CONNECTIVITY_22A'

DECLARE @CompanyId INT = (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA')
DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @VatRateId INT = 1
DECLARE @CurrencyId INT = (SELECT CurrencyID FROM COMM_Currencies where CurrencyCode = 'EUR')
DECLARE @PeriodTypeID INT = (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i')
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = @PriceListCode)
DECLARE @MasterCategoryId INT = (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'CONNECTIVITY')
DECLARE @FiberCategoryId INT = (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER')
DECLARE @DiscountCategoryId INT = (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_DISCOUNTS')
DECLARE @ExtraCostsCategoryId INT = (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_EXTRA_COSTS')
DECLARE @MiseContributionCategoryId INT = (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_CONTRIBUTIONS_MISE_INITIAL')


-- IF @MiseContributionCategoryId IS NULL
-- BEGIN
	
-- 	INSERT INTO [dbo].[COMM_ProductCategories]
--            ([ProductCategoryCode]
--            ,[Name]
--            ,[ParentCategoryID]
--            ,[SellerSubjectID])
--      VALUES
--            ('FIBER_CONTRIBUTIONS_MISE_INITIAL',
--             'One-time contributions for Fibra PRO MISE',
--             @FiberCategoryId,
--             @CompanyId)

-- 	SET @MiseContributionCategoryId = SCOPE_IDENTITY()
-- END

-- UPDATE COMM_ProductCategories SET [Name] = 'One-time contributions for Fibra PRO MISE' WHERE ProductCategoryId = @MiseContributionCategoryId

IF NOT EXISTS(SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL')
BEGIN

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           ('FIBER_MISE_ALL',
            'Fibra Aruba PRO',
            @VatRateId,
            @CompanyId,
            @FiberCategoryId,
            'Fibra Aruba PRO')
END

UPDATE COMM_Products SET [Name] = 'Fibra Aruba PRO', DisplayName = 'Fibra Aruba PRO' WHERE ProductCode = 'FIBER_MISE_ALL'

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND ProductFeatureCode = 'SALES_AREA')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 'SALES_AREA', 'Buyers group for which service is intended', 'MISE', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'))
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 5639 , NULL)
END

-- IF NOT EXISTS(SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_AB')
-- BEGIN

-- 	INSERT INTO [dbo].[COMM_Products]
--            ([ProductCode]
--            ,[Name]
--            ,[VatRateID]
--            ,[SellerSubjectID]
--            ,[ProductCategoryID]
--            ,[DisplayName])
--      VALUES
--            ('FIBER_CONTRIBUTION_MISE_INITIAL_OF_AB',
--             'Rilegamento in Fibra Ottica (AB Open Fiber)',
--             @VatRateId,
--             @CompanyId,
--             @MiseContributionCategoryId,
--             'Rilegamento in Fibra Ottica (AB Open Fiber)')
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_AB') AND ProductFeatureCode = 'AVAILABILITY_AREA')
-- BEGIN
--       INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
--       VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_AB'), 'AVAILABILITY_AREA', 'Area where product is available', 'AB', 10)
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_AB') AND ProductFeatureCode = 'FIBER_PROVIDER')
-- BEGIN
--       INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
--       VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_AB'), 'FIBER_PROVIDER', 'Provider for which product is available', 'P1', 10)
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_AB'))
-- BEGIN
--       INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
--       VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_AB'), 5640 , NULL)
-- END

-- IF NOT EXISTS(SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_CD')
-- BEGIN

-- 	INSERT INTO [dbo].[COMM_Products]
--            ([ProductCode]
--            ,[Name]
--            ,[VatRateID]
--            ,[SellerSubjectID]
--            ,[ProductCategoryID]
--            ,[DisplayName])
--      VALUES
--            ('FIBER_CONTRIBUTION_MISE_INITIAL_OF_CD',
--             'Rilegamento in Fibra Ottica (CD Open Fiber)',
--             @VatRateId,
--             @CompanyId,
--             @MiseContributionCategoryId,
--             'Rilegamento in Fibra Ottica (CD Open Fiber)')
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_CD') AND ProductFeatureCode = 'AVAILABILITY_AREA')
-- BEGIN
--       INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
--       VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_CD'), 'AVAILABILITY_AREA', 'Area where product is available', 'CD', 10)
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_CD') AND ProductFeatureCode = 'FIBER_PROVIDER')
-- BEGIN
--       INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
--       VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_CD'), 'FIBER_PROVIDER', 'Provider for which product is available', 'P1', 10)
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_CD'))
-- BEGIN
--       INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
--       VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_CD'), 5641 , NULL)
-- END

-- IF NOT EXISTS(SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_FW')
-- BEGIN

-- 	INSERT INTO [dbo].[COMM_Products]
--            ([ProductCode]
--            ,[Name]
--            ,[VatRateID]
--            ,[SellerSubjectID]
--            ,[ProductCategoryID]
--            ,[DisplayName])
--      VALUES
--            ('FIBER_CONTRIBUTION_MISE_INITIAL_FW',
--             'Rilegamento in Fibra Ottica (Fastweb)',
--             @VatRateId,
--             @CompanyId,
--             @MiseContributionCategoryId,
--             'Rilegamento in Fibra Ottica (Fastweb)')
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_FW') AND ProductFeatureCode = 'FIBER_PROVIDER')
-- BEGIN
--       INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
--       VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_FW'), 'FIBER_PROVIDER', 'Provider for which product is available', 'P2', 10)
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_FW'))
-- BEGIN
--       INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
--       VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_FW'), 5642 , NULL)
-- END

-- IF NOT EXISTS(SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_MISE_INITIAL')
-- BEGIN

-- 	INSERT INTO [dbo].[COMM_Products]
--            ([ProductCode]
--            ,[Name]
--            ,[VatRateID]
--            ,[SellerSubjectID]
--            ,[ProductCategoryID]
--            ,[DisplayName])
--      VALUES
--            ('FIBER_DISCOUNT_MISE_INITIAL',
--             'Contributo ministeriale rilegamento',
--             @VatRateId,
--             @CompanyId,
--             @DiscountCategoryId,
--             'Contributo ministeriale rilegamento')
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_MISE_INITIAL'))
-- BEGIN
--       INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
--       VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_MISE_INITIAL'), 5643, NULL)
-- END

IF NOT EXISTS(SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_MISE_RECURRING')
BEGIN

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           ('FIBER_DISCOUNT_MISE_RECURRING',
            'Contributo ministeriale canone mensile',
            @VatRateId,
            @CompanyId,
            @DiscountCategoryId,
            'Contributo ministeriale canone mensile')
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_MISE_RECURRING'))
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_MISE_RECURRING'), 5644, NULL)
END

IF NOT EXISTS(SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT')
BEGIN

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           ('FIBER_EXTRA_MISE_VAT',
            'Fibra PRO MISE VAT amount to pay',
            @VatRateId,
            @CompanyId,
            @ExtraCostsCategoryId,
            'Fibra PRO MISE VAT amount to pay')
END

UPDATE COMM_Products SET [Name] = 'Fibra PRO MISE VAT amount to pay', DisplayName = 'Fibra PRO MISE VAT amount to pay' WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT'

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT'))
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT'), 5645, NULL)
END




IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND PricingTypeID = 2)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (27.78,12,1,@PeriodTypeID,2,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND PricingTypeID = 3)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (27.78,12,1,@PeriodTypeID,3,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END

-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_AB') AND PricingTypeID = 1)
-- BEGIN	

-- 	INSERT INTO [dbo].[COMM_PriceListElements]
--            ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
--            ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
--      VALUES
--            (120,12,1,@PeriodTypeID,1,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_AB'),1,@PriceListId,
--             GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_CD') AND PricingTypeID = 1)
-- BEGIN	

-- 	INSERT INTO [dbo].[COMM_PriceListElements]
--            ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
--            ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
--      VALUES
--            (273.78,12,1,@PeriodTypeID,1,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_CD'),1,@PriceListId,
--             GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_FW') AND PricingTypeID = 1)
-- BEGIN	

-- 	INSERT INTO [dbo].[COMM_PriceListElements]
--            ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
--            ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
--      VALUES
--            (70,12,1,@PeriodTypeID,1,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_FW'),1,@PriceListId,
--             GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
-- END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT') AND PricingTypeID = 2)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (5.01,12,1,@PeriodTypeID,2,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT') AND PricingTypeID = 3)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (5.01,12,1,@PeriodTypeID,3,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END



-- new root products
IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND CatalogRuleTypeID = 1)
BEGIN
     INSERT INTO COMM_CatalogRules (ProductAID, CatalogRuleTypeID, BrandID)
     VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 1, @BrandId)
END

-- required addons for MISE all-in

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 1, 1)
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 1, 1)
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 1, 1)
END

-- IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductCategoryAID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_CONTRIBUTIONS_MISE_INITIAL') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'))
-- BEGIN
-- 	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductCategoryAID, ProductBID, MinQuantity, MaxQuantity)
-- 	VALUES(@BrandId, 2, (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_CONTRIBUTIONS_MISE_INITIAL'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 1, 1)
-- END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 1, 1)
END


-- base configs
DECLARE @NewBaseConfigId INT

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_MISE_ALL')
BEGIN
     INSERT INTO COMM_BaseConfigurations (BrandID, CategoryID, [Name], DisplayName, MainProductCode)
     VALUES (@BrandId, @FiberCategoryId, 'Fibra Aruba PRO', 'Fibra Aruba PRO', 'FIBER_MISE_ALL')

     SET @NewBaseConfigId = SCOPE_IDENTITY()

     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES (@NewBaseConfigId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), 1)

     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES (@NewBaseConfigId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'), 1)

     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES (@NewBaseConfigId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), 1)
END

UPDATE COMM_BaseConfigurations SET [Name] = 'Fibra Aruba PRO', DisplayName = 'Fibra Aruba PRO' WHERE MainProductCode = 'FIBER_MISE_ALL'


-- price modifiers for MISE all-in

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 3, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 3, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 3, 1)
END


-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_AB') AND PricingTypeID = 2)
-- BEGIN
-- 	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
-- 	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_AB'), 2, 26.65)
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_CD') AND PricingTypeID = 2)
-- BEGIN
-- 	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
-- 	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_CD'), 2, 54.38)
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_FW') AND PricingTypeID = 2)
-- BEGIN
-- 	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, Price)
-- 	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_FW'), 2, 17.63)
-- END



-- DISCOUNTS

-- IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_GOV_OF_AB')
-- BEGIN
-- 	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, DiscountRate, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
-- 	VALUES('FIBER_CONTRIBUTION_MISE_INITIAL_GOV_OF_AB', 'Government contribution for initial fiber contribution (AB OpenFiber)', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_AB'), 1, 1, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_MISE_INITIAL'), NULL, '2022-02-01 00:00:00', NULL, NULL)
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_GOV_OF_CD')
-- BEGIN
-- 	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, DiscountRate, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
-- 	VALUES('FIBER_CONTRIBUTION_MISE_INITIAL_GOV_OF_CD', 'Government contribution for initial fiber contribution (CD OpenFiber)', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_CD'), 1, 1, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_MISE_INITIAL'), NULL, '2022-02-01 00:00:00', NULL, NULL)
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_GOV_FW')
-- BEGIN
-- 	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, DiscountRate, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
-- 	VALUES('FIBER_CONTRIBUTION_MISE_INITIAL_GOV_FW', 'Government contribution for initial fiber contribution (Fastweb)', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_FW'), 1, 1, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_MISE_INITIAL'), NULL, '2022-02-01 00:00:00', NULL, NULL)
-- END


IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_MISE_ALL_GOV_OF')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Context, DiscountRate, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_MISE_ALL_GOV_OF', 'Government monthly contribution for Fibra Aruba PRO MISE (OpenFiber)', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 2, 'FIBER_MISE_ALL_P1', 1, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_MISE_RECURRING'), 18, '2022-02-01 00:00:00', NULL, 18)
END

UPDATE COMM_Discounts SET DiscountDescription = 'Government monthly contribution for Fibra Aruba PRO MISE (OpenFiber)' WHERE DiscountCode = 'FIBER_MISE_ALL_GOV_OF'

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_MISE_ALL_GOV_OF_RENEW')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Context, DiscountRate, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_MISE_ALL_GOV_OF_RENEW', 'Government monthly contribution for Fibra Aruba PRO MISE (OpenFiber)', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 3, 'FIBER_MISE_ALL_GOV_OF', 1, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_MISE_RECURRING'), 18, '2022-02-01 00:00:00', NULL, 18)
END

UPDATE COMM_Discounts SET DiscountDescription = 'Government monthly contribution for Fibra Aruba PRO MISE (OpenFiber)' WHERE DiscountCode = 'FIBER_MISE_ALL_GOV_OF_RENEW'

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_MISE_ALL_GOV_FW')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Context, Discount, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_MISE_ALL_GOV_FW', 'Government monthly contribution for Fibra Aruba PRO MISE (Fastweb)', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 2, 'FIBER_MISE_ALL_P2', 16.67, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_MISE_RECURRING'), 18, '2022-02-01 00:00:00', NULL, 18)
END

UPDATE COMM_Discounts SET DiscountDescription = 'Government monthly contribution for Fibra Aruba PRO MISE (Fastweb)' WHERE DiscountCode = 'FIBER_MISE_ALL_GOV_FW'

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_MISE_ALL_GOV_FW_RENEW')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Context, Discount, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_MISE_ALL_GOV_FW_RENEW', 'Government monthly contribution for Fibra Aruba PRO MISE (Fastweb)', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 3, 'FIBER_MISE_ALL_GOV_FW', 16.67, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_MISE_RECURRING'), 18, '2022-02-01 00:00:00', NULL, 18)
END

UPDATE COMM_Discounts SET DiscountDescription = 'Government monthly contribution for Fibra Aruba PRO MISE (Fastweb)' WHERE DiscountCode = 'FIBER_MISE_ALL_GOV_FW_RENEW'

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_MISE_ALL_ARU_FW')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Context, Discount, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_MISE_ALL_ARU_FW', 'Aruba monthly contribution for Fibra Aruba PRO MISE (Fastweb)', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 2, 'FIBER_MISE_ALL_P2', 11.11, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC'), 18, '2022-02-01 00:00:00', NULL, 18)
END

UPDATE COMM_Discounts SET DiscountDescription = 'Aruba monthly contribution for Fibra Aruba PRO MISE (Fastweb)' WHERE DiscountCode = 'FIBER_MISE_ALL_ARU_FW'

IF NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = 'FIBER_MISE_ALL_ARU_FW_RENEW')
BEGIN
	INSERT INTO COMM_Discounts(DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, Context, Discount, BehaviourType, ProductIdDiscount, ApplyDuration, ValidityBeginUtc, ValidityEndUtc, RecurringApplicabilityDuration)
	VALUES('FIBER_MISE_ALL_ARU_FW_RENEW', 'Aruba monthly contribution for Fibra Aruba PRO MISE (Fastweb)', @BrandId, @PriceListId, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), 3, 'FIBER_MISE_ALL_ARU_FW', 11.11, 1, (SELECT ProductId FROM COMM_Products WHERE ProductCode = 'FIBER_DISCOUNT_GENERIC'), 18, '2022-02-01 00:00:00', NULL, 18)
END

UPDATE COMM_Discounts SET DiscountDescription = 'Aruba monthly contribution for Fibra Aruba PRO MISE (Fastweb)' WHERE DiscountCode = 'FIBER_MISE_ALL_ARU_FW_RENEW'



IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4') AND ProductFeatureCode = 'FIBER_PRODUCT_TYPE')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'), 'FIBER_PRODUCT_TYPE', 'Type of fiber product', 'FIBER_STATICIP', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ProductFeatureCode = 'FIBER_PRODUCT_TYPE')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), 'FIBER_PRODUCT_TYPE', 'Type of fiber product', 'FIBER_VOICE', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT') AND ProductFeatureCode = 'FIBER_PRODUCT_TYPE')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT'), 'FIBER_PRODUCT_TYPE', 'Type of fiber product', 'FIBER_MISE_VAT_COST', 10)
END


-- IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_AB') AND ProductFeatureCode = 'FIBER_ADDON_TYPE')
-- BEGIN
--       INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
--       VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_AB'), 'FIBER_ADDON_TYPE', 'Custom fiber addon type', 'FIXED', 10)
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_CD') AND ProductFeatureCode = 'FIBER_ADDON_TYPE')
-- BEGIN
--       INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
--       VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_OF_CD'), 'FIBER_ADDON_TYPE', 'Custom fiber addon type', 'FIXED', 10)
-- END

-- IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_FW') AND ProductFeatureCode = 'FIBER_ADDON_TYPE')
-- BEGIN
--       INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
--       VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_CONTRIBUTION_MISE_INITIAL_FW'), 'FIBER_ADDON_TYPE', 'Custom fiber addon type', 'FIXED', 10)
-- END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT') AND ProductFeatureCode = 'FIBER_ADDON_TYPE')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT'), 'FIBER_ADDON_TYPE', 'Custom fiber addon type', 'FIXED', 10)
END

COMMIT
