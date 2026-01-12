SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateBrandPriceListByPriceListCode')
    DROP PROCEDURE dbo.[UpdateBrandPriceListByPriceListCode]
GO


CREATE PROCEDURE [dbo].[UpdateBrandPriceListByPriceListCode]
	-- Add the parameters for the stored procedure here
	@BrandCode varchar(64),
	@PriceListCode varchar(50),
	@modifiedBy varchar(64)
AS
BEGIN
	declare @PriceListId int
	declare @BrandId int
	
	SELECT @BrandId = BrandId
	FROM [dbo].[COMM_Brands]
	WHERE BrandCode = @BrandCode

	SELECT @PriceListID = PriceListID
	FROM [dbo].[COMM_PriceLists]
	WHERE PriceListCode = @PriceListCode

	UPDATE [dbo].[COMM_Brands]
	SET PriceListID = @PriceListID, ModifiedBy = @ModifiedBy
	WHERE [BrandId] = @BrandId
END





GO
COMMIT
GO
