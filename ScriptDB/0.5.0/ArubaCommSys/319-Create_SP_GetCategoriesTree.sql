SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCategoriesTree')
    DROP PROCEDURE dbo.[GetCategoriesTree]
GO

CREATE PROCEDURE [dbo].[GetCategoriesTree]
	@CategoryCode NVARCHAR(50)
AS
BEGIN
	WITH CategoryTree (ProductCategoryID,ProductCategoryCode, ParentCategoryID, Level, Name) as 
	(
	   SELECT ProductCategoryID,ProductCategoryCode, ParentCategoryID, 0 as level, name
	   FROM COMM_ProductCategories
	   WHERE ProductCategoryCode=@CategoryCode

	   UNION ALL

	   SELECT c2.ProductCategoryID,c2.ProductCategoryCode, c2.ParentCategoryID, CategoryTree.level + 1, c2.name
	   FROM COMM_ProductCategories c2 INNER JOIN 
			CategoryTree ON CategoryTree.ParentCategoryID = c2.ProductCategoryID	    
	)
	SELECT ProductCategoryID,ProductCategoryCode,Level, Name FROM CategoryTree


END




GO
COMMIT
GO
