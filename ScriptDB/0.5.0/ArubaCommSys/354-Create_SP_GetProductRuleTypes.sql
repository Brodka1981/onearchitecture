SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProductRuleTypes')
    DROP PROCEDURE dbo.[GetProductRuleTypes]
GO

CREATE PROCEDURE [dbo].[GetProductRuleTypes]
	@ProductCode NVARCHAR(50)
AS
BEGIN
	DECLARE @ProductID INT
	SELECT @ProductID = ProductID
	FROM dbo.COMM_Products
	WHERE ProductCode = @ProductCode;

	SELECT DISTINCT CatalogRuleTypeID
	FROM dbo.COMM_CatalogRules
	WHERE ProductAID = @ProductID OR ProductBID = @ProductID
END



GO
COMMIT
GO
