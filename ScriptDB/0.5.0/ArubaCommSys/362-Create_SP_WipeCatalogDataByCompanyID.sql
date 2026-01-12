SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'WipeCatalogDataByCompanyID')
    DROP PROCEDURE dbo.[WipeCatalogDataByCompanyID]
GO

CREATE PROCEDURE [dbo].[WipeCatalogDataByCompanyID]
	@CompanyID INT
AS
BEGIN

	SET XACT_ABORT ON
	BEGIN TRANSACTION

	DELETE PMR
	FROM [dbo].[COMM_PriceModifierRules] PMR
	JOIN [dbo].[COMM_Brands] B ON B.[BrandID] = PMR.[BrandID]
	WHERE B.OwnerSubjectID = @CompanyID

	DELETE OEP
	FROM [dbo].[COMM_OrderElementPrices] OEP
	JOIN [dbo].[COMM_PriceListElements] PLE ON OEP.[PriceListElementID] = PLE.[PriceListElementID]
	JOIN [dbo].[COMM_PriceLists] PL ON PL.[PriceListID] = PLE.[PriceListID]
	WHERE PL.[CompanyID] = @CompanyID
	
	DELETE PLE
	FROM [dbo].[COMM_PriceListElements] PLE
	JOIN [dbo].[COMM_PriceLists] PL ON PL.[PriceListID] = PLE.[PriceListID]
	WHERE PL.[CompanyID] = @CompanyID

	DELETE PF
	FROM [dbo].[COMM_ProductFeatures] PF
	JOIN [dbo].[COMM_Products] P ON P.[ProductID] = PF.[ProductID]
	WHERE P.SellerSubjectID = @CompanyID

	DELETE PF
	FROM [dbo].[COMM_ProductFeatures] PF
	JOIN [dbo].[COMM_ProductVariant] PV ON PV.[ProductVariantID] = PF.[ProductVariantID]
	JOIN [dbo].[COMM_Products] P ON P.[ProductID] = PV.[ProductID]
	WHERE P.SellerSubjectID = @CompanyID

	DELETE PV
	FROM [dbo].[COMM_ProductVariant] PV
	JOIN [dbo].[COMM_Products] P ON P.[ProductID] = PV.[ProductID]
	WHERE P.SellerSubjectID = @CompanyID

	DELETE CR
	FROM [dbo].[COMM_CatalogRules] CR
	JOIN [dbo].[COMM_Brands] B ON B.[BrandID] = CR.[BrandID]
	WHERE B.OwnerSubjectID = @CompanyID

	DELETE BCP
	FROM [dbo].[COMM_BaseConfigurationsProducts] BCP
	JOIN [dbo].[COMM_BaseConfigurations] BC ON BC.[BaseConfigurationID] = BCP.[BaseConfigurationID]
	JOIN [dbo].[COMM_Brands] B ON B.[BrandID] = BC.[BrandID]
	WHERE B.OwnerSubjectID = @CompanyID

	DELETE BC
	FROM [dbo].[COMM_BaseConfigurations] BC
	JOIN [dbo].[COMM_Brands] B ON B.[BrandID] = BC.[BrandID]
	WHERE B.OwnerSubjectID = @CompanyID

	DELETE TSM
	FROM [dbo].[COMM_ProductTechnorailSingleMappings] TSM
	JOIN [dbo].[COMM_Products] AS P ON TSM.[ProductID] = P.[ProductID]
	WHERE P.SellerSubjectID = @CompanyID

	DELETE TBM
	FROM [dbo].[COMM_ProductTechnorailBundleMappings] TBM
	JOIN [dbo].[COMM_Products] AS P ON TBM.[ServerTypeProductID] = P.[ProductID]
	WHERE P.SellerSubjectID = @CompanyID

	DELETE TCM
	FROM [dbo].[COMM_ProductTechnorailCorrelationMappings] TCM
	JOIN [dbo].[COMM_Products] AS P ON TCM.[ServerTypeProductID] = P.[ProductID]
	WHERE P.SellerSubjectID = @CompanyID

	DELETE PC
	FROM [dbo].[LEGL_ProductContracts] PC
	JOIN [dbo].[COMM_Products] AS P ON PC.[ProductID] = P.[ProductID]
	WHERE P.SellerSubjectID = @CompanyID

	DELETE PC
	FROM [dbo].[LEGL_ProductContracts] PC
	JOIN [dbo].[COMM_ProductCategories] AS P ON PC.[ProductCategoryID] = P.[ProductCategoryID]
	WHERE P.SellerSubjectID = @CompanyID

	DELETE P
	FROM [dbo].[COMM_Products] P
	WHERE P.SellerSubjectID = @CompanyID

	DELETE PC
	FROM [dbo].[COMM_ProductCategories] PC
	WHERE PC.SellerSubjectID = @CompanyID

	COMMIT

END
GO
COMMIT
GO
