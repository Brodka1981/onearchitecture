USE ArubaCommSys

SET XACT_ABORT ON
GO

BEGIN TRAN

-- Products data
DECLARE @ConnectivityFiberIpv4AddressProductCode VARCHAR(50) = 'FIBER_ADDON_STATICIPV4'
DECLARE @ConnectivityFiberIpv4AddressProductName VARCHAR(128) = 'Indirizzo IPv4 statico'
DECLARE @ConnectivityFiberIpv4AddressProductDisplayName VARCHAR(128) = 'Indirizzo IPv4 statico'
DECLARE @ConnectivityFiberIpv4AddressProductPrice DECIMAL(18,2) = 2.46
DECLARE @ConnectivityFiberIpv4AddressProductTechnorailId INT = 5435

-- Variables
DECLARE @CompanyId INT = (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA')
DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @VatRateId INT = 1
DECLARE @PeriodTypeID INT = (SELECT PeriodTypeID FROM COMM_PeriodTypes WHERE [Description] = 'mese/i')
DECLARE @ConnectivityPriceListId INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_21A')
DECLARE @ConnectivityFiberAddonsCategoryId INT = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER_ADDONS')
DECLARE @ConnectivityFiberMainCategoryId INT = (SELECT ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER')
DECLARE @ConnectivityFiberIpv4AddressProductId INT


-- Products

-- Ipv4 address
SELECT @ConnectivityFiberIpv4AddressProductId = ProductId FROM COMM_Products WHERE ProductCode = @ConnectivityFiberIpv4AddressProductCode
IF @ConnectivityFiberIpv4AddressProductId IS NULL
BEGIN	

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ConnectivityFiberIpv4AddressProductCode,
            @ConnectivityFiberIpv4AddressProductName,
            @VatRateId,
            @CompanyId,
            @ConnectivityFiberAddonsCategoryId,
            @ConnectivityFiberIpv4AddressProductDisplayName)

	SET @ConnectivityFiberIpv4AddressProductId = SCOPE_IDENTITY()
END 
-- ELSE
-- BEGIN

--       UPDATE [dbo].[COMM_Products]
--       SET [Name] = @ConnectivityFiberIpv4AddressProductName,
--           [DisplayName] = @ConnectivityFiberIpv4AddressProductDisplayName
--       WHERE [ProductId] = @ConnectivityFiberIpv4AddressProductId

-- END


--PriceListElements

--Fiber IPv4 address
--Fiber IPv4 address pricingType 2
DECLARE @ConnectivityFiberIpv4AddressPriceListElementId INT = (SELECT PriceListElementID FROM COMM_PriceListElements WHERE PriceListId = @ConnectivityPriceListId AND ProductID = @ConnectivityFiberIpv4AddressProductId AND PricingTypeID = 2)
IF @ConnectivityFiberIpv4AddressPriceListElementId IS NULL
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberIpv4AddressProductPrice,12,1,@PeriodTypeID,2,@ConnectivityFiberIpv4AddressProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END 
-- ELSE
-- BEGIN

-- 	UPDATE [dbo].[COMM_PriceListElements]
-- 	   SET Price = @ConnectivityFiberIpv4AddressProductPrice
-- 	 WHERE PriceListElementID = @ConnectivityFiberIpv4AddressPriceListElementId

-- END

--Fiber IPv4 address pricingType 3 for current price list
DECLARE @ConnectivityFiberIpv4AddressRenewPriceListElementId INT = (SELECT PriceListElementID FROM COMM_PriceListElements WHERE PriceListId = @ConnectivityPriceListId AND ProductID = @ConnectivityFiberIpv4AddressProductId AND PricingTypeID = 3)
IF @ConnectivityFiberIpv4AddressRenewPriceListElementId IS NULL
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberIpv4AddressProductPrice,12,1,@PeriodTypeID,3,@ConnectivityFiberIpv4AddressProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END 
-- ELSE
-- BEGIN

-- 	UPDATE [dbo].[COMM_PriceListElements]
-- 	   SET Price = @ConnectivityFiberIpv4AddressProductPrice
-- 	 WHERE PriceListElementID = @ConnectivityFiberIpv4AddressRenewPriceListElementId

-- END


--Fiber IPv4 address pricingType 3 for legacy 2020 price list
DECLARE @ConnectivityPriceListId_2 INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_20A')
DECLARE @ConnectivityFiberIpv4AddressRenewPriceListElementId_2 INT = (SELECT PriceListElementID FROM COMM_PriceListElements WHERE PriceListId = @ConnectivityPriceListId_2 AND ProductID = @ConnectivityFiberIpv4AddressProductId AND PricingTypeID = 3)
IF @ConnectivityFiberIpv4AddressRenewPriceListElementId_2 IS NULL
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberIpv4AddressProductPrice,12,1,@PeriodTypeID,3,@ConnectivityFiberIpv4AddressProductId,1,@ConnectivityPriceListId_2,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END 

--Fiber IPv4 address pricingType 3 for legacy 2019 price list
DECLARE @ConnectivityPriceListId_3 INT = (SELECT PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'CONNECTIVITY_19A')
DECLARE @ConnectivityFiberIpv4AddressRenewPriceListElementId_3 INT = (SELECT PriceListElementID FROM COMM_PriceListElements WHERE PriceListId = @ConnectivityPriceListId_3 AND ProductID = @ConnectivityFiberIpv4AddressProductId AND PricingTypeID = 3)
IF @ConnectivityFiberIpv4AddressRenewPriceListElementId_3 IS NULL
BEGIN	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberIpv4AddressProductPrice,12,1,@PeriodTypeID,3,@ConnectivityFiberIpv4AddressProductId,1,@ConnectivityPriceListId_3,
            GETUTCDATE(),'system',NULL,NULL,NULL,NULL,NULL)	
END 


IF @ConnectivityFiberIpv4AddressProductTechnorailId > 0
BEGIN
	IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE ProductID = @ConnectivityFiberIpv4AddressProductId)
	BEGIN
		INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
			   ([MappingTypeID]
			   ,[ProductID]
			   ,[TechnorailID]
			   ,[IDVarianteArticolo_Technorail])
		 VALUES
			   (1,
				@ConnectivityFiberIpv4AddressProductId,
				@ConnectivityFiberIpv4AddressProductTechnorailId,
				NULL)
	END
	ELSE
	BEGIN
		UPDATE COMM_ProductTechnorailSingleMappings
		   SET TechnorailID = @ConnectivityFiberIpv4AddressProductTechnorailId
		 WHERE ProductID = @ConnectivityFiberIpv4AddressProductId
		   AND MappingTypeID = 1
	END
END


-- CatalogRules

-- set static IPv4 as an addon for both Fibers
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ConnectivityFiberIpv4AddressProductId AND ProductCategoryBID = @ConnectivityFiberMainCategoryId AND CatalogRuleTypeID = 2)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductAID, ProductCategoryBID, CatalogRuleTypeID, BrandID, MinQuantity, MaxQuantity)
	VALUES (@ConnectivityFiberIpv4AddressProductId, @ConnectivityFiberMainCategoryId, 2, 2, 0, 1)
END


-- Fake product feature
DECLARE @FiberAddonTypeProductFeatureCode VARCHAR(50) = 'FIBER_ADDON_TYPE'
DECLARE @FiberAddonTypeProductFeatureName NVARCHAR(128) = 'Custom Fiber addon type'

-- Discount vouchers fake product feature
DECLARE @DiscountVouchersProductId INT = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DISCOUNTVOUCHERS')

DECLARE @FiberAddonTypeDiscountVouchersId INT 
SELECT @FiberAddonTypeDiscountVouchersId = (SELECT ProductFeatureID FROM COMM_ProductFeatures WHERE ProductID = @DiscountVouchersProductId AND ProductFeatureCode = @FiberAddonTypeProductFeatureCode)
IF @FiberAddonTypeDiscountVouchersId IS NULL
BEGIN
      INSERT INTO COMM_ProductFeatures(ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES (@DiscountVouchersProductId, @FiberAddonTypeProductFeatureCode, @FiberAddonTypeProductFeatureName, 'FAKE', 10)
END


COMMIT
