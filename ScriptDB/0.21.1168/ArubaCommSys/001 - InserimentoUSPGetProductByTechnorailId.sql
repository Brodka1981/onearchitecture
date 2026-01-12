USE [ArubaCommSys]
GO

/****** Object:  StoredProcedure [dbo].[GetProductTechnorailMappingArticleIDs]    Script Date: 09/06/2022 10:19:14 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT type_desc, type
        FROM sys.procedures WITH(NOLOCK)
        WHERE NAME = 'GetProductByTechnorailArticleId'
            AND type = 'P')
DROP PROCEDURE dbo.[GetProductByTechnorailArticleId]
GO
CREATE PROCEDURE [dbo].[GetProductByTechnorailArticleId]
	@ArticleId int
AS
BEGIN
	SELECT p.Name, p.ProductCode, m.ProductId, c.ProductCategoryCode, c.name as CategoryName
	FROM [dbo].[COMM_ProductTechnorailSingleMappings] AS m
	JOIN [dbo].[COMM_Products] AS p ON m.ProductID = p.ProductID
	JOIN [dbo].COMM_ProductCategories AS c ON c.ProductCategoryID = p.ProductCategoryID
	WHERE [MappingTypeID] = 1 and TechnorailID = @ArticleId
END
GO


