SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdatePriceListElement')
    DROP PROCEDURE dbo.[UpdatePriceListElement]
GO

CREATE PROCEDURE [dbo].[UpdatePriceListElement]
	@PriceListElementID int,
	@Price decimal(18,2), 
	@DurationPeriods int, 
	@MaxDurationPeriods int,
	@PeriodTypeID int, 
	@PricingTypeID int, 
	@ProductCode varchar(50), 
	@StatusID int, 
	@PriceListCode varchar(64), 
	@BrandCode varchar(64), 
	@ModifiedBy varchar(64),
	@ValidityBegin datetime = null, 
	@ValidityEnd datetime = null
	
AS
BEGIN
	SET NOCOUNT ON
	declare @brandID int, @priceListID int, @productID int;
	select @brandID = BrandId from  [dbo].COMM_Brands where [dbo].COMM_Brands.BrandCode = @BrandCode;
	select @priceListID = [PriceListID] from  [dbo].[COMM_PriceLists] where [PriceListCode] = @PriceListCode and [BrandID]= @brandID;
	select @productID = [ProductID] from [dbo].[COMM_Products] where [ProductCode] = @ProductCode;

	UPDATE [dbo].[COMM_PriceListElements] SET
           --[Price] = @Price, 
		   --[MaxDurationPeriods] = @MaxDurationPeriods,
		   --[DurationPeriods] = @DurationPeriods, 
		   --[PeriodTypeID] = @PeriodTypeID, 
		   --[PricingTypeID] = @PricingTypeID, 
		   --[ProductID] = @productID, 
		   --[StatusID] = @StatusID, 
		   --[PriceListID] = @priceListID, 
		   --[ModifiedBy] = @ModifiedBy,
		   --[ModifyOnUtc] = GETUTCDATE(),
		   --[ValidityBeginUtc] = @ValidityBegin,
		   [ValidityEndUtc] = GETUTCDATE()
	WHERE [PriceListElementID] = @PriceListElementID

END


set @ValidityBegin = GETUTCDATE()
set @ValidityEnd = null

EXEC InsertPriceListElement @Price, @DurationPeriods, @MaxDurationPeriods, @PeriodTypeID, @PricingTypeID, @ProductCode, 
	@StatusID, @PriceListCode, @BrandCode, @ModifiedBy, @ValidityBegin, @ValidityEnd
	
	
GO
COMMIT
GO
