USE ArubaCommSys

SET XACT_ABORT ON
GO

BEGIN TRANSACTION



DECLARE @CompanyId INT = (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA')
DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @VatRateId INT = 1
DECLARE @PeriodTypeID INT = (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i')
DECLARE @PriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_22A')
DECLARE @AddonCategoryId INT = (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_ADDONS')



IF NOT EXISTS(SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500')
BEGIN

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           ('FIBER_ADDON_UPLOAD500',
            'Upload fino a 500Mbps',
            @VatRateId,
            @CompanyId,
            @AddonCategoryId,
            'Upload fino a 500Mbps')
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'))
BEGIN
      INSERT INTO COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID, IDVarianteArticolo_Technorail)
      VALUES (1, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'), 5643, NULL)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500') AND ProductFeatureCode = 'AVAILABILITY_AREA')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'), 'AVAILABILITY_AREA', 'Area where service is available', 'AB', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500') AND ProductFeatureCode = 'FIBER_PROVIDER')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'), 'FIBER_PROVIDER', 'Provider for which product is available', 'OF', 10)
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500') AND ProductFeatureCode = 'FIBER_PRODUCT_TYPE')
BEGIN
      INSERT INTO COMM_ProductFeatures (ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'), 'FIBER_PRODUCT_TYPE', 'Type of fiber product', 'FIBER_UPLOADEXT', 10)
END



IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500') AND PricingTypeID = 2)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (1.64,12,1,@PeriodTypeID,2,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END

IF NOT EXISTS (SELECT 1 FROM COMM_PriceListElements WHERE PriceListId = @PriceListId AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500') AND PricingTypeID = 3)
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (1.64,12,1,@PeriodTypeID,3,(SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'),1,@PriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END



IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE BrandID = @BrandId AND CatalogRuleTypeID = 2 AND ProductAID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500') AND ProductCategoryBID = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'))
BEGIN
	INSERT INTO COMM_CatalogRules(BrandID, CatalogRuleTypeID, ProductAID, ProductCategoryBID, MinQuantity, MaxQuantity)
	VALUES(@BrandId, 2, (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'), (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'), 0, 1)
END



COMMIT
