SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertPriceListElement')
    DROP PROCEDURE dbo.[InsertPriceListElement]
GO
CREATE PROCEDURE [dbo].[InsertPriceListElement]
	@Price decimal(18,2), 
	@DurationPeriods int, 
	@MaxDurationPeriods int, 
	@PeriodTypeID int, 
	@PricingTypeID int, 
	@ProductCode varchar(50), 
	@StatusID int, 
	@PriceListCode varchar(50), 
	@BrandCode varchar(64), 
	@CreatedBy varchar(64),
	@ValidityBegin datetime = null, 
	@ValidityEnd datetime = null
	
AS
BEGIN
	SET NOCOUNT ON
	
	set @ValidityBegin = getutcdate()
	set @ValidityEnd = null
	   
	declare @priceListID int, @BrandId int, @productID int;
	select @BrandId = BrandId from COMM_Brands where BrandCode = @BrandCode
	select @priceListID = [PriceListID] from  [dbo].[COMM_PriceLists] where [PriceListCode] = @PriceListCode and  BrandID  = @BrandId;
	select @productID = [ProductID] from [dbo].[COMM_Products] where [ProductCode] = @ProductCode;

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price], 
		   [DurationPeriods], 
		   [MaxDurationPeriods],
		   [PeriodTypeID], 
		   [PricingTypeID], 
		   [ProductID], 
		   [StatusID], 
		   [PriceListID], 
		   [CreatedBy],
		   [CreatedOnUtc],
		   [ValidityBeginUtc],
		   [ValidityEndUtc])
     VALUES
           (
		   @Price, 
			@DurationPeriods, 
			@MaxDurationPeriods,
			@PeriodTypeID, 
			@PricingTypeID, 
			@productID, 
			@StatusID, 
			@priceListID, 
			@CreatedBy,
			GETUTCDATE(),
			@ValidityBegin,
			@ValidityEnd
			)

END




GO
COMMIT
GO
