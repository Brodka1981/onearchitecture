SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPriceModifierRulesByBrandCode')
    DROP PROCEDURE dbo.[GetPriceModifierRulesByBrandCode]
GO

CREATE PROCEDURE [dbo].[GetPriceModifierRulesByBrandCode]
    @BrandCode varchar(64)
AS
BEGIN
	SELECT
		R.[PriceModifierRuleID],
		b.BrandCode,
		S.SubjectCode AS CustomerCode,
		PL.[PriceListCode],
		P1.[ProductCode],
		PC1.[ProductCategoryCode] AS CategoryCode,
		P2.[ProductCode] AS ParentProductCode,
		PC2.[ProductCategoryCode] AS ParentCategoryCode,
		R.[ProvisioningParameterName],
		R.[ProvisioningParameterValueExpression],
		R.[PricingTypeID],
		R.[DiscountRate],
		R.[Price],
		R.[CustomModifier]
	FROM
		[dbo].[COMM_PriceModifierRules] R
		INNER JOIN dbo.COMM_Brands b on R.[BrandID]=b.BrandId 
		LEFT JOIN [dbo].[CUST_Subjects] S ON s.SubjectId=R.CustomerID 		
		LEFT JOIN [dbo].[COMM_Products] P1 ON P1.ProductID = R.ProductID
		LEFT JOIN [dbo].[COMM_Products] P2 ON P2.ProductID = R.ParentProductID
		LEFT JOIN [dbo].[COMM_ProductCategories] PC1 ON PC1.ProductCategoryID = R.CategoryID
		LEFT JOIN [dbo].[COMM_ProductCategories] PC2 ON PC2.ProductCategoryID = R.ParentCategoryID
		LEFT JOIN [dbo].[COMM_PriceLists] PL ON PL.PriceListID = R.PriceListID
	WHERE b.BrandCode = @BrandCode
END

GO
COMMIT
GO
