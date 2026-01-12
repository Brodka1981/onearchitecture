SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProductCategoriesChildren')
    DROP PROCEDURE dbo.[GetProductCategoriesChildren]
GO

CREATE PROCEDURE [dbo].[GetProductCategoriesChildren]
	@CategoryCode NVARCHAR(50)
AS
BEGIN
	DECLARE @CategoryID INT
	SELECT @CategoryID = ProductCategoryID
	FROM dbo.COMM_ProductCategories
	WHERE ProductCategoryCode = @CategoryCode;

	SELECT
		ProductCategoryID,
		ProductCategoryCode,
		Name,
		COMM_ProductCategories.SellerSubjectID CompanyID
	FROM dbo.COMM_ProductCategories
	WHERE ParentCategoryID = @CategoryID
END




GO
COMMIT
GO
