USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

BEGIN TRANSACTION

DECLARE @SPID_ID int
DECLARE @SPID_L3_ID int
DECLARE @SPID_L3_ASSOCIATION_ID int
DECLARE @SPID_IDENTITY_INDIVIDUAL_ID int
DECLARE @SPID_IDENTITY_INDIVIDUAL_RULE_ID int
DECLARE @SPID_IDENTITY_LEGAL int
DECLARE @SPID_IDENTITY_LEGAL_RULE_ID int
DECLARE @SPID_L3_ASSOCIATION_PRICELISTELEMENT_ID int
DECLARE @SPID_PRICE_LIST_ID int

SELECT @SPID_ID = ProductCategoryID
FROM [dbo].[COMM_ProductCategories]
WHERE ProductCategoryCode = 'SPID'
	
SELECT @SPID_L3_ID = ProductCategoryID
FROM [dbo].[COMM_ProductCategories]
WHERE [ProductCategoryCode] = 'SPID_L3'

IF @SPID_L3_ID IS NULL
BEGIN
	INSERT INTO [dbo].[COMM_ProductCategories]
	   ([ProductCategoryCode]
	   ,[Name]
	   ,[ParentCategoryID]
	   ,[SellerSubjectID])
	VALUES
	   ('SPID_L3'
	   ,'Spid L3'
	   ,@SPID_ID
	   ,1)

	SELECT @SPID_L3_ID = @@IDENTITY
END	

SELECT @SPID_L3_ASSOCIATION_ID = ProductId
FROM [dbo].[COMM_Products]
WHERE [ProductCode] = 'SPID_L3_ASSOCIATION'

IF @SPID_L3_ASSOCIATION_ID IS NULL
BEGIN
	INSERT INTO [dbo].[COMM_Products]
	   ([ProductCode]
	   ,[Name]
	   ,[VatRateID]
	   ,[SellerSubjectID]
	   ,[ProductCategoryID]
	   ,[DisplayName])
	VALUES
	   ('SPID_L3_ASSOCIATION'
	   ,'Spid L3 association'
	   ,1
	   ,1
	   ,@SPID_L3_ID
	   ,'Spid L3 association')

	SELECT @SPID_L3_ASSOCIATION_ID = @@IDENTITY
END
	

SELECT @SPID_IDENTITY_INDIVIDUAL_ID = ProductID
FROM [ArubaCommSys].[dbo].[COMM_Products]
WHERE ProductCode = 'SPID_IDENTITY_INDIVIDUAL'

SELECT @SPID_IDENTITY_LEGAL = ProductID
FROM [ArubaCommSys].[dbo].[COMM_Products]
WHERE ProductCode = 'SPID_IDENTITY_LEGAL'

SELECT @SPID_IDENTITY_INDIVIDUAL_RULE_ID = CatalogRuleID
FROM [dbo].[COMM_CatalogRules]
WHERE [ProductAID] = @SPID_IDENTITY_INDIVIDUAL_ID
AND [ProductBID] = @SPID_L3_ASSOCIATION_ID
AND [CatalogRuleTypeID] = 2

IF @SPID_IDENTITY_INDIVIDUAL_RULE_ID IS NULL
BEGIN
	INSERT INTO [dbo].[COMM_CatalogRules]
		   ([ProductAID]
		   ,[ProductBID]
		   ,[CatalogRuleTypeID]
		   ,[BrandID]
		   ,[ProductCategoryAID]
		   ,[ProductCategoryBID]
		   ,[MinQuantity]
		   ,[MaxQuantity]
		   ,[ApplicabilityVerifier]
		   ,[Locked])
	 VALUES
		   (@SPID_IDENTITY_INDIVIDUAL_ID
		   ,@SPID_L3_ASSOCIATION_ID
		   ,2
		   ,2
		   ,NULL
		   ,NULL
		   ,0
		   ,10
		   ,NULL
		   ,0)
END

SELECT @SPID_IDENTITY_LEGAL_RULE_ID = CatalogRuleID
FROM [dbo].[COMM_CatalogRules]
WHERE [ProductAID] = @SPID_IDENTITY_LEGAL
AND [ProductBID] = @SPID_L3_ASSOCIATION_ID
AND [CatalogRuleTypeID] = 2

IF @SPID_IDENTITY_LEGAL_RULE_ID IS NULL
BEGIN
	INSERT INTO [dbo].[COMM_CatalogRules]
		   ([ProductAID]
		   ,[ProductBID]
		   ,[CatalogRuleTypeID]
		   ,[BrandID]
		   ,[ProductCategoryAID]
		   ,[ProductCategoryBID]
		   ,[MinQuantity]
		   ,[MaxQuantity]
		   ,[ApplicabilityVerifier]
		   ,[Locked])
	 VALUES
		   (@SPID_IDENTITY_LEGAL
		   ,@SPID_L3_ASSOCIATION_ID
		   ,2
		   ,2
		   ,NULL
		   ,NULL
		   ,0
		   ,10
		   ,NULL
		   ,0)
END

--Insert the price list element. If it exists than update

SELECT @SPID_L3_ASSOCIATION_PRICELISTELEMENT_ID = PriceListElementID
FROM [dbo].[COMM_PriceListElements]
WHERE ProductID = @SPID_L3_ASSOCIATION_ID

SELECT @SPID_PRICE_LIST_ID = PriceListID
FROM [dbo].[COMM_PriceLists]
WHERE PriceListCode = 'SPID-2017'
 
IF @SPID_L3_ASSOCIATION_PRICELISTELEMENT_ID IS NULL
BEGIN
	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price]
           ,[MaxDurationPeriods]
           ,[DurationPeriods]
           ,[PeriodTypeID]
           ,[PricingTypeID]
           ,[ProductID]
           ,[StatusID]
           ,[PriceListID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ModifierCallback]
           ,[ValidityBeginUtc]
           ,[ValidityEndUtc])
     VALUES
           (10
           ,1
		   ,1
           ,10
           ,2
           ,@SPID_L3_ASSOCIATION_ID
           ,1
           ,@SPID_PRICE_LIST_ID
           ,GETDATE()
           ,'import'
           ,NULL
           ,NULL
           ,NULL
           ,NULL
           ,NULL)
END
ELSE
BEGIN
	UPDATE [dbo].[COMM_PriceListElements]
	SET [Price] = 10
		  ,[ModifyOnUtc] = GETDATE()
		  ,[ModifiedBy] = 'import'
	WHERE ProductID = @SPID_L3_ASSOCIATION_ID
	AND [PriceListID] = @SPID_PRICE_LIST_ID
	AND [PricingTypeID] = 2
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[COMM_ProductTechnorailSingleMappings] WHERE ProductId = @SPID_L3_ASSOCIATION_ID AND [TechnorailID] = 4242)
BEGIN
	INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           ([MappingTypeID]
           ,[ProductID]
           ,[TechnorailID]
           ,[IDVarianteArticolo_Technorail])
     VALUES
           (1
           ,@SPID_L3_ASSOCIATION_ID
           ,4242
           ,NULL)
END 

COMMIT
GO


