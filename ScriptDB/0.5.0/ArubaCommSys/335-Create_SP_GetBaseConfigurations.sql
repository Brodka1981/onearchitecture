SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetBaseConfigurations')
    DROP PROCEDURE dbo.[GetBaseConfigurations]
GO

CREATE PROCEDURE [dbo].[GetBaseConfigurations]
	@BrandCode varchar(64),
	@CategoryID INT = NULL
AS
BEGIN
	SELECT
		BC.MainProductCode,
		BC.[BaseConfigurationID],
		PC.[ProductCategoryCode],
		BC.[Name],
		BC.[DisplayName]
	FROM
		[dbo].[COMM_BaseConfigurations] AS BC
		JOIN [dbo].[COMM_ProductCategories] AS PC ON PC.[ProductCategoryID] = BC.[CategoryID]
		INNER JOIN COMM_Brands b on b.BrandId=BC.[BrandID]
	WHERE
		b.BrandCode = @BrandCode
		AND (@CategoryID IS NULL OR BC.[CategoryID] = @CategoryID OR BC.[CategoryID] IN(SELECT ProductCategoryID FROM dbo.GetAllSubcategoriesForProduct(@CategoryID)))
END




GO
COMMIT
GO
