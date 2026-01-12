SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCategoriesTreeOfProduct')
    DROP PROCEDURE dbo.[GetCategoriesTreeOfProduct]
GO

CREATE PROCEDURE [dbo].[GetCategoriesTreeOfProduct]
    @CompanyID   int,
	@ProductCode NVARCHAR(50)
AS
BEGIN
	
	declare @ProductCategoryCode NVARCHAR(50)
	
	select @ProductCategoryCode=MAX(c.ProductCategoryCode)
	  from COMM_Products p
		   inner join COMM_ProductCategories c on p.ProductCategoryID = c.ProductCategoryID
	 where p.ProductCode = @ProductCode
	 
	exec GetCategoriesTree @ProductCategoryCode

END




GO
COMMIT
GO
