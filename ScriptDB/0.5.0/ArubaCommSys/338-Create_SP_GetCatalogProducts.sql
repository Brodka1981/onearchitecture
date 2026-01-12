SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCatalogProducts')
    DROP PROCEDURE dbo.[GetCatalogProducts]
GO

CREATE PROCEDURE [dbo].[GetCatalogProducts]
	@CategoryCode NVARCHAR(50) = NULL,
	@CompanyCode NVARCHAR(64) = NULL
	
AS
BEGIN
	DECLARE @CategoryID INT
	SELECT @CategoryID = ProductCategoryID
	FROM dbo.COMM_ProductCategories
	WHERE ProductCategoryCode = @CategoryCode;

	declare @CompanyID as int
	select @CompanyID=max(SubjectID)
	  from CUST_Subjects 
	 where SubjectCode=@CompanyCode
	   and SubjectTypeId in (1,2)
	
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
		C.Name AS ProductCategoryName
	FROM
		dbo.COMM_Products AS P
		LEFT JOIN dbo.COMM_ProductCategories AS C ON P.ProductCategoryID = C.ProductCategoryID
		LEFT JOIN dbo.COMM_VatRate AS V ON P.VatRateID = V.VatRateID
	WHERE
		(@CategoryID IS NULL OR P.ProductCategoryID = @CategoryID)
		And (@CompanyID is null or p.SellerSubjectID = @CompanyID)
END




GO
COMMIT
GO
