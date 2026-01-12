SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProductsOfCompany')
    DROP PROCEDURE dbo.[GetProductsOfCompany]
GO

CREATE PROCEDURE [dbo].[GetProductsOfCompany]	
	@CompanyID INT = NULL	
AS
BEGIN	

	SELECT
		P.ProductID,
		UPPER(P.ProductCode) AS ProductCode,
		P.Name AS ProductName,
		P.SellerSubjectID CompanyID,
		V.VatRateID,
		V.Rate,
		C.ProductCategoryID,
		UPPER(C.ProductCategoryCode) AS ProductCategoryCode,
		C.Name AS ProductCategoryName		
	FROM
		dbo.COMM_Products AS P
		LEFT JOIN dbo.COMM_ProductCategories AS C ON P.ProductCategoryID = C.ProductCategoryID
		LEFT JOIN dbo.COMM_VatRate AS V ON P.VatRateID = V.VatRateID				
	WHERE (@CompanyID IS NULL OR P.SellerSubjectID = @CompanyID)
END




GO
COMMIT
GO
