SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProductTechnorailMappingProductIDsInManagedServer')
    DROP PROCEDURE dbo.[GetProductTechnorailMappingProductIDsInManagedServer]
GO

CREATE PROCEDURE [dbo].[GetProductTechnorailMappingProductIDsInManagedServer]
	@ArticleIDs VARCHAR(MAX)
AS
BEGIN
	SET @ArticleIDs = ',' + @ArticleIDs + ','

	SELECT M.ProductID, P.ProductCode, M.TechnorailID, PC.ProductCategoryCode
	FROM [dbo].[COMM_ProductTechnorailSingleMappings] AS M
		INNER JOIN [dbo].[COMM_Products] AS P ON M.ProductID = P.ProductID
		INNER JOIN [dbo].[COMM_ProductCategories] AS PC ON P.ProductCategoryID = PC.ProductCategoryID
	WHERE M.MappingTypeID = 4 
		AND CHARINDEX(',' + CAST(M.TechnorailID AS VARCHAR(10)) + ',', @ArticleIDs) > 0
		AND P.ProductCode NOT LIKE 'IP[_]%' 
		AND P.ProductCode NOT LIKE 'BK[_]%'
	UNION
	SELECT TOP 1 M.ProductID, P.ProductCode, M.TechnorailID, PC.ProductCategoryCode
	FROM [dbo].[COMM_ProductTechnorailSingleMappings] AS M
		INNER JOIN [dbo].[COMM_Products] AS P ON M.ProductID = P.ProductID
		INNER JOIN [dbo].[COMM_ProductCategories] AS PC ON P.ProductCategoryID = PC.ProductCategoryID
	WHERE M.MappingTypeID = 4 
		AND CHARINDEX(',' + CAST(M.TechnorailID AS VARCHAR(10)) + ',', @ArticleIDs) > 0
		AND P.ProductCode LIKE 'IP[_]%'
	UNION
	SELECT TOP 1 M.ProductID, P.ProductCode, M.TechnorailID, PC.ProductCategoryCode
	FROM [dbo].[COMM_ProductTechnorailSingleMappings] AS M
		INNER JOIN [dbo].[COMM_Products] AS P ON M.ProductID = P.ProductID
		INNER JOIN [dbo].[COMM_ProductCategories] AS PC ON P.ProductCategoryID = PC.ProductCategoryID
	WHERE M.MappingTypeID = 4 
		AND CHARINDEX(',' + CAST(M.TechnorailID AS VARCHAR(10)) + ',', @ArticleIDs) > 0
		AND P.ProductCode LIKE 'BK[_]%'
END

GO
COMMIT
GO