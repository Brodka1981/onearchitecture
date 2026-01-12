SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAllCatalogProducts')
    DROP PROCEDURE dbo.[GetAllCatalogProducts]
GO

CREATE PROCEDURE [dbo].[GetAllCatalogProducts]
AS
BEGIN
	
	
SELECT

       P.[ProductID]
      ,UPPER(P.[ProductCode]) AS ProductCode
      ,P.[Name] AS ProductName
      ,P.[VatRateID]
      ,P.SellerSubjectID [CompanyID]
      ,P.[ProductCategoryID]
      ,P.[DisplayName]
	  ,P.[CatalogRuleID]
      ,P.[ProductAID]
      ,P.[ProductBID]
      ,P.[CatalogRuleTypeID]
      ,P.[BrandID]
      ,P.[ProductCategoryAID]
      ,P.[ProductCategoryBID]
      ,P.[MinQuantity]
      ,P.[MaxQuantity]
	  ,V.[VatRateID]
      ,V.[Rate]
	  ,C.[ProductCategoryID]
      ,UPPER(C.[ProductCategoryCode]) AS ProductCategoryCode
      ,C.[Name] AS ProductCategoryName
      ,C.[ParentCategoryID]
      ,C.SellerSubjectID [CompanyID]

	FROM
		(SELECT
			P.*,
			R.*
		FROM
			dbo.COMM_Products AS P
			LEFT JOIN dbo.COMM_CatalogRules AS R ON (R.ProductCategoryAID IN (SELECT CategoryID FROM [dbo].[GetAllSupcategoriesForProduct](P.ProductCategoryID)))
		UNION
		SELECT
			P.*,
			R.*
		FROM
			dbo.COMM_Products AS P
			LEFT JOIN dbo.COMM_CatalogRules AS R ON (P.ProductID = R.ProductAID OR P.ProductCategoryID = R.ProductCategoryAID)) AS P
		LEFT JOIN dbo.COMM_ProductCategories AS C ON P.ProductCategoryID = C.ProductCategoryID
		INNER JOIN dbo.COMM_VatRate AS V ON P.VatRateID = V.VatRateID

END


GO
COMMIT
GO
