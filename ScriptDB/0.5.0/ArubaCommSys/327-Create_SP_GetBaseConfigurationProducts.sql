SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetBaseConfigurationProducts')
    DROP PROCEDURE dbo.[GetBaseConfigurationProducts]
GO

CREATE PROCEDURE [dbo].[GetBaseConfigurationProducts]
	@BrandCode varchar(64),
	@CategoryID INT = NULL
AS
BEGIN
	SELECT
		BCP.[BaseConfigurationID],
		P.[ProductCode],
		BCP.[Quantity]
	FROM
		[dbo].[COMM_BaseConfigurationsProducts] AS BCP
		JOIN [dbo].[COMM_Products] AS P ON P.[ProductID] = BCP.[ProductID]
		JOIN [dbo].[COMM_BaseConfigurations] AS BC ON BC.[BaseConfigurationID] = BCP.[BaseConfigurationID]
		INNER JOIN COMM_Brands b on b.BrandId=BC.[BrandID]
	WHERE
		b.BrandCode = @BrandCode
		AND (@CategoryID IS NULL OR BC.[CategoryID] = @CategoryID OR BC.[CategoryID] IN(SELECT ProductCategoryID FROM dbo.GetAllSubcategoriesForProduct(@CategoryID)))
END




GO
COMMIT
GO
