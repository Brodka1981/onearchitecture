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


UPDATE COMM_Products SET [Name] = 'Fibra Aruba PRO MISE', DisplayName = 'Fibra Aruba PRO' WHERE ProductCode = 'FIBER_MISE_ALL'
UPDATE COMM_Products SET [Name] = 'Fibra Aruba PRO MISE VAT amount to pay', DisplayName = 'Fibra Aruba PRO MISE VAT amount to pay' WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT'


IF NOT EXISTS(SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_PRO')
BEGIN

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           ('FIBER_PRO',
            'Fibra Aruba PRO',
            @VatRateId,
            @CompanyId,
            @FiberCategoryId,
            'Fibra Aruba PRO')
END

UPDATE COMM_Products SET [Name] = 'Fibra Aruba PRO', DisplayName = 'Fibra Aruba PRO' WHERE ProductCode = 'FIBER_PRO'

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'))
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 5504 , NULL)
END



IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND PricingTypeID = 2)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
      VALUES
           (27.78,12,1,@PeriodTypeID,2,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND PricingTypeID = 3)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
      VALUES
           (27.78,12,1,@PeriodTypeID,3,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END



-- new root products
IF NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND CatalogRuleTypeID = 1)
BEGIN
     INSERT INTO COMM_CatalogRules (ProductAID, CatalogRuleTypeID, BrandID)
     VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 1, @BrandId)
END

-- required addons for Fiber PRO

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 1, 1)
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 1, 1)
END

IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') AND ProductBID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 1, 1)
END



-- base configs
DECLARE @NewBaseConfigId INT

IF NOT EXISTS (SELECT 1 FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_PRO')
BEGIN
     INSERT INTO COMM_BaseConfigurations (BrandID, CategoryID, [Name], DisplayName, MainProductCode)
     VALUES (@BrandId, @FiberCategoryId, 'Fibra Aruba PRO', 'Fibra Aruba PRO', 'FIBER_PRO')

     SET @NewBaseConfigId = SCOPE_IDENTITY()

     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES (@NewBaseConfigId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), 1)

     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES (@NewBaseConfigId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'), 1)

     INSERT INTO COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
     VALUES (@NewBaseConfigId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), 1)
END

UPDATE COMM_BaseConfigurations SET [Name] = 'Fibra Aruba PRO', DisplayName = 'Fibra Aruba PRO' WHERE MainProductCode = 'FIBER_PRO'
UPDATE COMM_BaseConfigurations SET [Name] = 'Fibra Aruba PRO MISE', DisplayName = 'Fibra Aruba PRO' WHERE MainProductCode = 'FIBER_MISE_ALL'


-- price modifiers for Fiber PRO

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_STATICIPV4'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 3, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_VOICE'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 3, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND PricingTypeID = 2)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 2, 1)
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceModifierRules WHERE BrandID = @BrandId AND PriceListID = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530') AND ParentProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND PricingTypeID = 3)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, ParentProductID, PricingTypeID, DiscountRate)
	VALUES (@BrandId, @PriceListId, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530'), (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), 3, 1)
END


DELETE FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_BASE')
DELETE FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_EXT')
DELETE FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_BASE'
DELETE FROM COMM_BaseConfigurations WHERE MainProductCode = 'FIBER_EXT'

DELETE FROM COMM_CatalogRules WHERE CatalogRuleTypeID = 1 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_BASE')
DELETE FROM COMM_CatalogRules WHERE CatalogRuleTypeID = 1 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_EXT')

DELETE FROM COMM_ProductFeatures WHERE ProductFeatureCode = 'AVAILABILITY_AREA' AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO')


COMMIT
