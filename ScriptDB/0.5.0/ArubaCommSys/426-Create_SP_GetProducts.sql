SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProducts')
    DROP PROCEDURE dbo.[GetProducts]
GO

CREATE PROCEDURE [dbo].[GetProducts]
	@BrandID INT = NULL,
	@CompanyID INT = NULL,
	@CategoryCode NVARCHAR(50) = NULL
AS
BEGIN
	DECLARE @CategoryID INT
	SELECT @CategoryID = ProductCategoryID
	FROM dbo.COMM_ProductCategories
	WHERE ProductCategoryCode = @CategoryCode;

	SELECT
		P.ProductID,
		P.ProductCode,
		P.Name AS ProductName,
		P.DisplayName,
		P.SellerSubjectID CompanyID,
		V.VatRateID,
		V.Rate,
		C.ProductCategoryID,
		C.ProductCategoryCode,
		C.Name AS ProductCategoryName,
		R.MinQuantity,
		R.MaxQuantity
	FROM
		dbo.COMM_Products AS P
		LEFT JOIN dbo.COMM_ProductCategories AS C ON P.ProductCategoryID = C.ProductCategoryID
		LEFT JOIN dbo.COMM_VatRate AS V ON P.VatRateID = V.VatRateID
		INNER JOIN dbo.COMM_CatalogRules AS R ON R.CatalogRuleTypeID = 1 AND (P.ProductID = R.ProductAID OR P.ProductCategoryID = R.ProductCategoryAID)
	WHERE
		(@CategoryID IS NULL OR P.ProductCategoryID = @CategoryID OR P.ProductCategoryID IN (SELECT ProductCategoryID FROM [dbo].[GetAllSubcategoriesForProduct](@CategoryID)))
		AND (@BrandID IS NULL OR R.BrandID = @BrandID)
		AND (@CompanyID IS NULL OR P.SellerSubjectID = @CompanyID)
END




GO
COMMIT
GO
