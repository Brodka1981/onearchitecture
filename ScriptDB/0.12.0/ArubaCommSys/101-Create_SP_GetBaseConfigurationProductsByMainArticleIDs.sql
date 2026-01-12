USE [ArubaCommSys]

SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetBaseConfigurationProductsByMainArticleIDs')
    DROP PROCEDURE dbo.[GetBaseConfigurationProductsByMainArticleIDs]
GO

CREATE PROCEDURE [dbo].[GetBaseConfigurationProductsByMainArticleIDs]
	@BrandCode VARCHAR(64),
	@MainArticleIDs VARCHAR(MAX)
AS
BEGIN

	--declare @MainArticleIDs VARCHAR(MAX) = 1915 	declare @BrandCode VARCHAR(64)= 'aruba'
	
	SET @MainArticleIDs = ',' + @MainArticleIDs + ','

	SELECT
		BC.MainProductCode,
        BC_P.ProductID AS MainProductID,
		PTSM.TechnorailID AS IDArticolo,
		CASE WHEN PTSM.TechnorailID IS NULL THEN P.ProductCode END ProductCode,
		LTRIM(RTRIM(P.Name)) AS Name,
		BCP.Quantity,
		CASE WHEN PC.ProductCategoryCode IN ('HWNV', 'CPUNV', 'RAMNV', 'RAIDNV', 'POWNV', 'HDDNV') THEN 1 ELSE 0 END AS IsBaseConfig

	FROM COMM_BaseConfigurations BC
    INNER JOIN COMM_Products BC_P ON BC.MainProductCode = BC_P.ProductCode
	INNER JOIN COMM_Brands B ON B.BrandId = BC.BrandID
	INNER JOIN COMM_BaseConfigurationsProducts BCP ON BC.BaseConfigurationID = BCP.BaseConfigurationID
	INNER JOIN COMM_Products P ON BCP.ProductID = P.ProductID
	INNER JOIN COMM_ProductCategories PC ON P.ProductCategoryID = PC.ProductCategoryID
	LEFT JOIN COMM_ProductTechnorailSingleMappings PTSM ON P.ProductID = PTSM.ProductID AND PTSM.MappingTypeID = 1
		
	WHERE 
		B.BrandCode = @BrandCode
		AND BC.MainProductCode IN (
			SELECT P2.ProductCode
			FROM COMM_Products P2
			INNER JOIN COMM_ProductTechnorailSingleMappings PTSM2 ON P2.ProductID = PTSM2.ProductID AND PTSM2.MappingTypeID IN (1, 3, 4)
			WHERE CHARINDEX(',' + CAST(PTSM2.TechnorailID AS VARCHAR(MAX)) + ',', @MainArticleIDs) > 0
		)
END

GO
COMMIT
GO