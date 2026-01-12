SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ImportOffersWipePriceListElements')
    DROP PROCEDURE dbo.[ImportOffersWipePriceListElements]
GO

CREATE PROCEDURE [dbo].[ImportOffersWipePriceListElements]
AS
BEGIN
	DECLARE @ArubaBrandId INT
	SELECT @ArubaBrandId = BrandId FROM dbo.COMM_Brands WHERE BrandCode = 'Aruba' AND OwnerSubjectID = 1

	DECLARE @ArubaPriceListId INT
	SELECT @ArubaPriceListId = PriceListID FROM dbo.COMM_PriceLists WHERE BrandID = @ArubaBrandId AND CompanyID = 1 AND PriceListCode = 'Default'

	DECLARE @OfferteCategoryId INT
	SELECT @OfferteCategoryId = ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'OFFERTE' AND SellerSubjectID = 1

	DECLARE @BandeCategoryId INT
	SELECT @BandeCategoryId = ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'BANDE' AND SellerSubjectID = 1

	-- Set price list elements for Offerte servers to invalid
	UPDATE COMM_PriceListElements 
	SET ValidityEndUtc = GETUTCDATE()
	WHERE PriceListID = @ArubaPriceListId
	AND (ProductID IN
	(
		SELECT P.ProductID 
		FROM dbo.COMM_Products P
			INNER JOIN dbo.COMM_ProductCategories C ON P.ProductCategoryID = C.ProductCategoryID 
		WHERE P.ProductCode LIKE 'OF-%' AND C.ProductCategoryCode IN ('OFFERTE', 'HWNV', 'RAMNV', 'CPUNV', 'HDDNV', 'RAIDNV', 'POWNV') AND C.SellerSubjectID = 1
	))

	-- Set all bandwidth products incompatible with Offerte
	INSERT INTO dbo.COMM_CatalogRules (ProductAID, CatalogRuleTypeID, BrandID, ProductCategoryBID)
	SELECT ProductID, 3, @ArubaBrandId, @OfferteCategoryId
	FROM dbo.COMM_Products 
	WHERE (ProductCategoryID = @BandeCategoryId OR ProductCategoryID IN (SELECT ProductCategoryID FROM dbo.GetAllSubcategoriesForProduct(@BandeCategoryId)))
		AND NOT EXISTS(SELECT * FROM dbo.COMM_CatalogRules WHERE ProductAID = ProductID AND ProductCategoryBID = @OfferteCategoryId AND CatalogRuleTypeID = 3 AND BrandID = @ArubaBrandId)
END

GO
COMMIT