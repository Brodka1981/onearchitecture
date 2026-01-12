SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPriceListElementsByProduct')
    DROP PROCEDURE dbo.[GetPriceListElementsByProduct]
GO

CREATE PROCEDURE [dbo].[GetPriceListElementsByProduct]
	@ProductCode NVARCHAR(50)
AS
BEGIN
	DECLARE @ProductID INT
	SELECT @ProductID = ProductID
	FROM dbo.COMM_Products
	WHERE ProductCode = @ProductCode;

	SELECT
		PriceListElementID,
		Price,
		DurationPeriods,
		PeriodTypeID,
		PricingTypeID,
		ProductID,
		StatusID,
		PriceListID
	FROM dbo.COMM_PriceListElements
	WHERE ProductID = @ProductID
END




GO
COMMIT
GO
