USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET XACT_ABORT ON

BEGIN TRAN


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'IF' AND name = 'GetAllSubcategoriesForProduct')
    DROP FUNCTION [dbo].[GetAllSubcategoriesForProduct]
GO

CREATE FUNCTION [dbo].[GetAllSubcategoriesForProduct]
(
	@CategoryID NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN 
(
	WITH CTE
	AS
	(
		SELECT ProductCategoryID
		FROM [dbo].[COMM_ProductCategories]
		WHERE ParentCategoryID = @CategoryID
		UNION ALL
		SELECT PC.ProductCategoryID
		FROM CTE
			JOIN [dbo].[COMM_ProductCategories] PC ON CTE.ProductCategoryID = PC.ParentCategoryID
	)
	SELECT ProductCategoryID FROM CTE
)
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'IF' AND name = 'GetAllSupcategoriesForProduct')
    DROP FUNCTION [dbo].[GetAllSupcategoriesForProduct]
GO

CREATE FUNCTION [dbo].[GetAllSupcategoriesForProduct]
(
	@CategoryID NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN 
(
	WITH CTE
	AS
	(
		SELECT ParentCategoryID AS CategoryID
		FROM [dbo].[COMM_ProductCategories]
		WHERE ProductCategoryID = @CategoryID
		UNION ALL
		SELECT PC.ParentCategoryID AS CategoryID
		FROM CTE
			JOIN [dbo].[COMM_ProductCategories] PC ON CTE.CategoryID = PC.ProductCategoryID AND PC.ParentCategoryID IS NOT NULL
	)
	SELECT CategoryID FROM CTE WHERE CategoryID IS NOT NULL
)
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'IF' AND name = 'GetAllSupCategoriesTreeFromProductList')
    DROP FUNCTION [dbo].[GetAllSupCategoriesTreeFromProductList]
GO

CREATE FUNCTION [dbo].[GetAllSupCategoriesTreeFromProductList]
(
	@ProductCodes NVARCHAR(100)
)
RETURNS TABLE
AS
RETURN 
(
	WITH CategoryTree (ProductCategoryID,ProductCategoryCode, ParentCategoryID, Level, Name) as 
	(
	   SELECT COMM_ProductCategories.ProductCategoryID,COMM_ProductCategories.ProductCategoryCode, COMM_ProductCategories.ParentCategoryID, 0 as level, COMM_ProductCategories.name
	   FROM COMM_ProductCategories
	        inner join COMM_Products on COMM_ProductCategories.ProductCategoryID=COMM_Products.ProductCategoryID
	   WHERE COMM_Products.ProductCode in (select ID from fnSplitter(@ProductCodes,','))

	   UNION ALL

	   SELECT c2.ProductCategoryID,c2.ProductCategoryCode, c2.ParentCategoryID, CategoryTree.level + 1, c2.name
	   FROM COMM_ProductCategories c2 INNER JOIN 
			CategoryTree 
			--ON c2.ParentCategoryID = CategoryTree.ProductCategoryID	    
			ON CategoryTree.ParentCategoryID = c2.ProductCategoryID	    
	)
	SELECT ProductCategoryID FROM CategoryTree

)
GO
    
COMMIT
GO
