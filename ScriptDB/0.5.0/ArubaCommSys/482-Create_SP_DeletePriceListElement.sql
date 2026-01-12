SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DeletePriceListElement')
    DROP PROCEDURE dbo.[DeletePriceListElement]
GO

CREATE PROCEDURE [dbo].[DeletePriceListElement]
	@PriceListElementID int,
	@ProductCode varchar(50), 
	@PriceListCode varchar(64), 
	@BrandCode varchar(64), 
	@ModifiedBy varchar(64)
	
AS
BEGIN
	SET NOCOUNT ON
	declare @brandID int, @priceListID int, @productID int;
	select @brandID = BrandId from  [dbo].COMM_Brands where [dbo].COMM_Brands.BrandCode = @BrandCode;
	select @priceListID = [PriceListID] from  [dbo].[COMM_PriceLists] where [PriceListCode] = @PriceListCode and [BrandID]= @brandID;
	select @productID = [ProductID] from [dbo].[COMM_Products] where [ProductCode] = @ProductCode;

	UPDATE [dbo].[COMM_PriceListElements] SET
		   [ModifiedBy] = @ModifiedBy,
		   [ModifyOnUtc] = GETUTCDATE(),
		   [ValidityEndUtc] = GETUTCDATE()
	WHERE [PriceListElementID] = @PriceListElementID

END
	
GO
COMMIT
GO
