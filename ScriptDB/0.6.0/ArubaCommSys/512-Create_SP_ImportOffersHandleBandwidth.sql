USE [ArubaCommSys]
GO

SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ImportOffersHandleBandwidth')
    DROP PROCEDURE dbo.[ImportOffersHandleBandwidth]
GO

CREATE PROCEDURE [dbo].[ImportOffersHandleBandwidth]
AS
BEGIN
	DECLARE @ArubaBrandId INT
	SELECT @ArubaBrandId = BrandId FROM dbo.COMM_Brands WHERE BrandCode = 'Aruba' AND OwnerSubjectID = 1

	DECLARE @OfferteCategoryId INT
	SELECT @OfferteCategoryId = ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'OFFERTE' AND SellerSubjectID = 1

	DECLARE @BandeCategoryId INT
	SELECT @BandeCategoryId = ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'BANDE' AND SellerSubjectID = 1

	DECLARE @IpCategoryId INT
	SELECT @IpCategoryId = ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'IP' AND SellerSubjectID = 1

	DECLARE @BkCategoryId INT
	SELECT @BkCategoryId = ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'BK' AND SellerSubjectID = 1

	DECLARE @BkaCategoryId INT
	SELECT @BkaCategoryId = ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'BKA' AND SellerSubjectID = 1

	-- Bande is addon to Offerte
	IF NOT EXISTS(SELECT * FROM dbo.COMM_CatalogRules WHERE ProductCategoryAID = @BandeCategoryId AND ProductCategoryBID = @OfferteCategoryId AND CatalogRuleTypeID = 2)
	BEGIN
		INSERT INTO dbo.COMM_CatalogRules (CatalogRuleTypeID, ProductCategoryAID, ProductCategoryBID, MinQuantity, MaxQuantity, BrandID)
		VALUES (2, @BandeCategoryId, @OfferteCategoryId, 1, 1, @ArubaBrandId)
	END

	-- IP is addon to Offerte
	IF NOT EXISTS(SELECT * FROM dbo.COMM_CatalogRules WHERE ProductCategoryAID = @IpCategoryId AND ProductCategoryBID = @OfferteCategoryId AND CatalogRuleTypeID = 2)
	BEGIN
		INSERT INTO dbo.COMM_CatalogRules (CatalogRuleTypeID, ProductCategoryAID, ProductCategoryBID, MinQuantity, MaxQuantity, BrandID)
		VALUES (2, @IpCategoryId, @OfferteCategoryId, 0, 50, @ArubaBrandId)
	END

	-- BK is addon to Offerte
	IF NOT EXISTS(SELECT * FROM dbo.COMM_CatalogRules WHERE ProductCategoryAID = @BkCategoryId AND ProductCategoryBID = @OfferteCategoryId AND CatalogRuleTypeID = 2)
	BEGIN
		INSERT INTO dbo.COMM_CatalogRules (CatalogRuleTypeID, ProductCategoryAID, ProductCategoryBID, MinQuantity, MaxQuantity, BrandID)
		VALUES (2, @BkCategoryId, @OfferteCategoryId, 0, 1, @ArubaBrandId)
	END

	-- BKA is addon to Offerte
	IF NOT EXISTS(SELECT * FROM dbo.COMM_CatalogRules WHERE ProductCategoryAID = @BkaCategoryId AND ProductCategoryBID = @OfferteCategoryId AND CatalogRuleTypeID = 2)
	BEGIN
		INSERT INTO dbo.COMM_CatalogRules (CatalogRuleTypeID, ProductCategoryAID, ProductCategoryBID, MinQuantity, MaxQuantity, BrandID)
		VALUES (2, @BkaCategoryId, @OfferteCategoryId, 0, 9, @ArubaBrandId)
	END

	-- Bandwidths
	INSERT INTO dbo.COMM_CatalogRules (ProductAID, CatalogRuleTypeID, BrandID, ProductCategoryBID)
	SELECT ProductID, 3, @ArubaBrandId, @OfferteCategoryId
	FROM dbo.COMM_Products 
	WHERE ProductID NOT IN (SELECT ProductID FROM dbo.COMM_PriceListElements WHERE CreatedBy = 'import offers')
		AND (ProductCategoryID = @BandeCategoryId 
		OR ProductCategoryID IN (SELECT ProductCategoryID FROM dbo.GetAllSubcategoriesForProduct(@BandeCategoryId)))
		AND NOT EXISTS(SELECT * FROM dbo.COMM_CatalogRules WHERE ProductAID = ProductID AND ProductCategoryBID = @OfferteCategoryId AND CatalogRuleTypeID = 3 AND BrandID = @ArubaBrandId)

	-- CPU|RAM|HDD incompatibility with Offerte
	INSERT INTO dbo.COMM_CatalogRules (ProductAID, CatalogRuleTypeID, BrandID, ProductCategoryBID)
	SELECT ProductID, 3, @ArubaBrandId, @OfferteCategoryId 
	FROM dbo.COMM_Products 
	WHERE ProductCode IN ('CP1','CP2','CP3','CP4','CP5','CP6','CP7','CP8','CP9','CP10','CP11','DIB1','DIB2','DIB3','DIB4','DIB5','DIB6','DIB7','DIB8','DIB9','DIB10','DIB11','DIB12','MR2','MR3','MR4','MR5','MR6','MR7','MR8','MR9','MR10','MRU1','MRU2','MRU3','MRU4','MRU5','MRU6')
		AND NOT EXISTS(SELECT * FROM dbo.COMM_CatalogRules WHERE ProductAID = ProductID AND CatalogRuleTypeID = 3 AND BrandID = @ArubaBrandId AND ProductCategoryBID = @OfferteCategoryId)
END

GO
COMMIT