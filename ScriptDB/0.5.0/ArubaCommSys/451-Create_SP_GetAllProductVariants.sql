SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAllProductVariants')
    DROP PROCEDURE dbo.[GetAllProductVariants]
GO

CREATE PROCEDURE [dbo].[GetAllProductVariants]
AS
BEGIN
	SELECT
		[ProductVariantID],
		UPPER([ProductVariantCode]) AS ProductVariantCode,
		[ProductID],
		[Name],
		[DisplayName],
		[ProductCategoryID]
	FROM
		COMM_ProductVariant
END




GO
COMMIT
GO
