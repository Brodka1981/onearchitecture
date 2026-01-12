SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPriceListElementsBy_PriceListCode_ProductCode_PricingType')
    DROP PROCEDURE dbo.[GetPriceListElementsBy_PriceListCode_ProductCode_PricingType]
GO

CREATE PROCEDURE [dbo].[GetPriceListElementsBy_PriceListCode_ProductCode_PricingType]
	@PriceListCode NVARCHAR(50),
	@ProductCode NVARCHAR(50),
	@PricingTypeID int
AS
BEGIN
	DECLARE @ProductID INT
	DECLARE @PriceListID INT
	
	SELECT @PriceListID = PriceListID
		FROM dbo.COMM_PriceLists (nolock)
		WHERE PriceListCode = @PriceListCode;
	SELECT @ProductID = ProductID
		FROM dbo.COMM_Products (nolock)
		WHERE ProductCode = @ProductCode;
	
	SELECT 
		PriceListElementID,
		Price,
		DurationPeriods,
		MaxDurationPeriods,
		PeriodTypeID,
		PricingTypeID,
		ProductID,
		StatusID,
		PriceListID
	FROM dbo.COMM_PriceListElements (nolock)
	WHERE PriceListID = @PriceListID
	AND ProductID = @ProductID
	AND PricingTypeID = @PricingTypeID	
	AND ( (ValidityEndUtc is null) OR (ValidityEndUtc is not null AND ValidityEndUtc >= GETUTCDATE()) )

END




GO
COMMIT
GO
