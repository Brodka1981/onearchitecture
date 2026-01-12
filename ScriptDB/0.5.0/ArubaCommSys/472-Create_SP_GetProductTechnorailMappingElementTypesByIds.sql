SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProductTechnorailMappingElementTypesByIds')
    DROP PROCEDURE dbo.[GetProductTechnorailMappingElementTypesByIds]
GO

CREATE PROCEDURE [dbo].[GetProductTechnorailMappingElementTypesByIds]
	@ProductIds VARCHAR(MAX)
AS
BEGIN
	SET @ProductIds = ',' + @ProductIds + ','

	SELECT p.ProductID, p.ProductCode, TechnorailID 
	FROM [dbo].[COMM_ProductTechnorailSingleMappings] AS m
		JOIN [dbo].[COMM_Products] AS p ON m.ProductID = p.ProductID
	WHERE [MappingTypeID] = 2 AND CHARINDEX(',' + CAST(p.ProductID AS NVARCHAR(10)) + ',', @ProductIds) > 0
END

GO
COMMIT
GO