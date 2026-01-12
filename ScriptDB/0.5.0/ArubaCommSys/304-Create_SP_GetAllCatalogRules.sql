SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAllCatalogRules')
    DROP PROCEDURE dbo.[GetAllCatalogRules]
GO

CREATE PROCEDURE [dbo].[GetAllCatalogRules]
	@BrandCode varchar(64)
AS
BEGIN
	SELECT
		R.CatalogRuleID,
		R.CatalogRuleTypeID,
		T.Name AS CatalogRuleTypeName,
		T.Description AS CatalogRuleTypeDescription,
		R.ProductAID,
		R.ProductBID,
		R.ProductCategoryAID,
		R.ProductCategoryBID,
		UPPER(b.BrandCode) AS BrandCode,
		R.MinQuantity,
		R.MaxQuantity,
        R.ApplicabilityVerifier,
		R.Locked
	FROM
		dbo.COMM_CatalogRules AS R
		INNER JOIN dbo.COMM_CatalogRuleTypes AS T ON R.CatalogRuleTypeID = T.CatalogRuleTypeID
		INNER JOIN dbo.COMM_Brands b on b.BrandId=R.BrandID
	WHERE UPPER(b.BrandCode) = UPPER(@BrandCode)
END

GO
COMMIT
GO