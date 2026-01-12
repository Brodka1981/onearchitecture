SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAdditionalProducts')
    DROP PROCEDURE dbo.[GetAdditionalProducts]
GO

CREATE PROCEDURE [dbo].[GetAdditionalProducts]
	@ProductCode NVARCHAR(50)
AS

BEGIN
	DECLARE @ProductID INT
	SELECT @ProductID = ProductID
	FROM dbo.COMM_Products
	WHERE ProductCode = @ProductCode;

	DECLARE @RootProductCategoryID NVARCHAR(50);
	SELECT @RootProductCategoryID = ProductCategoryID
	FROM dbo.COMM_Products
	WHERE ProductID = @ProductID;

	SELECT
		ProductID,
		ProductCode,
		ProductName,
		DisplayName,
		SellerSubjectID CompanyID,
		VatRateID,
		Rate,
		ProductCategoryID,
		ProductCategoryCode,
		ProductCategoryName,
		MinQuantity,
		MaxQuantity
	FROM
		dbo.GetProductsWithRules(@ProductID, @RootProductCategoryID, 2)

END




GO
COMMIT
GO
