USE [ArubaCommSys]
GO

SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ImportOffersInsertAddon')
    DROP PROCEDURE dbo.[ImportOffersInsertAddon]
GO

CREATE PROCEDURE [dbo].[ImportOffersInsertAddon]
	@ArticleId INT
AS
BEGIN
	DECLARE @ArubaBrandId INT
	SELECT @ArubaBrandId = BrandId FROM dbo.COMM_Brands WHERE BrandCode = 'Aruba' AND OwnerSubjectID = 1

	DECLARE @OfferteCategoryId INT
	SELECT @OfferteCategoryId = ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'OFFERTE' AND SellerSubjectID = 1
	
	CREATE TABLE #ProductIds(ProductId INT);
	INSERT INTO #ProductIds SELECT DISTINCT ProductID FROM dbo.COMM_ProductTechnorailSingleMappings WHERE TechnorailID = @ArticleId
	IF (SELECT COUNT(*) FROM #ProductIds) > 0
	BEGIN
		IF NOT EXISTS(SELECT * FROM dbo.COMM_Products WHERE ProductID IN (SELECT ProductId FROM #ProductIds) AND ProductCategoryID IN (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode IN ('BF', 'BC', 'IP', 'BK', 'BKA') AND SellerSubjectID = 1))
		BEGIN
			INSERT INTO dbo.COMM_CatalogRules (ProductAID, ProductCategoryBID, CatalogRuleTypeID, BrandID)
			SELECT ProductId, @OfferteCategoryId, 2, @ArubaBrandId
			FROM #ProductIds
			WHERE NOT EXISTS(SELECT * FROM dbo.COMM_CatalogRules WHERE ProductAID = ProductId AND ProductCategoryBID = @OfferteCategoryId AND CatalogRuleTypeID = 2 AND BrandID = @ArubaBrandId)
		END

		DELETE FROM dbo.COMM_CatalogRules
		WHERE ProductAID IN (SELECT ProductId FROM #ProductIds) AND ProductCategoryBID = @OfferteCategoryId AND CatalogRuleTypeID = 3 AND BrandID = @ArubaBrandId
	END
	DROP TABLE #ProductIds
END

GO
COMMIT