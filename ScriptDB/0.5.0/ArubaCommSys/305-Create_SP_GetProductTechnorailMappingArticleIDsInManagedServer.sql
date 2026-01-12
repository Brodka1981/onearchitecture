SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProductTechnorailMappingArticleIDsInManagedServer')
    DROP PROCEDURE dbo.[GetProductTechnorailMappingArticleIDsInManagedServer]
GO

CREATE PROCEDURE [dbo].[GetProductTechnorailMappingArticleIDsInManagedServer]
	@ProductCodes VARCHAR(MAX)
AS
BEGIN
	SET @ProductCodes = ',' + @ProductCodes + ','

	SELECT p.ProductCode, TechnorailID 
	FROM [dbo].[COMM_ProductTechnorailSingleMappings] AS m
	JOIN [dbo].[COMM_Products] AS p ON m.ProductID = p.ProductID
	WHERE [MappingTypeID] = 4 AND CHARINDEX(',' + p.ProductCode + ',', @ProductCodes) > 0
END



GO
COMMIT
GO
