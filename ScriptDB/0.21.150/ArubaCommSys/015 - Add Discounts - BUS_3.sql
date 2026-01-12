USE [ArubaCommSys]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

declare @BrandCode varchar(50) = 'ARUBA'
declare @PriceListCode varchar(50) = 'MSO365_2015'
declare @DiscountCode varchar(50) = 'MSO365-BUS_FIRSTMONTH_DISC_3'
declare @DiscountDescription varchar(250) = 'First Month for first order Get Discount'
declare @ProductCode varchar(50) = 'MSO365-BUS'
declare @ProductCategoryCode varchar(50) = null
declare @PricingTypeID int = 2
declare @ProvisioningParameterName varchar(50) = null
declare @ProvisioningParameterValueExpression varchar(50) = null
declare @Context varchar(50) = 'FIRSTMONTH_DISC'
declare @FromQuantity int = 11
declare @ToQuantity int = NULL
declare @FromDuration int = null
declare @ToDuration int = null
declare @BehaviourType int = 1

declare @Discount [decimal](18, 2) = 7.79
declare @DiscountRate [decimal](18, 2) = null
declare @ProductCodeDiscount varchar(50) = null
declare @ApplyDuration int = 1
declare @ApplyQuantity int = null
declare @OrderIndex int = null
declare @ValidityBeginUtc datetime = '2017-03-01 00:00:00.000'
declare @ValidityEndUtc datetime = '2017-04-14 23:59:59.997'


--decodica codici
declare @BrandId int
select @BrandId = BrandId from COMM_Brands where BrandCode = @BrandCode

declare @ProductId int
select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode

declare @ProductCategoryId int
select @ProductCategoryId = ProductcategoryId from COMM_ProductCategories where ProductCategoryCode = @ProductCategoryCode

declare @ProductDiscountId int
select @ProductDiscountId = ProductId from COMM_Products where ProductCode = @ProductCodeDiscount

declare @PriceListId int
select @PriceListId = PriceListId from COMM_PriceLists where PriceListCode = @PriceListCode



declare @DiscountId int
select @DiscountId = DiscountId from COMM_Discounts where DiscountCode = @DiscountCode

if @DiscountId is null
begin
	INSERT INTO [dbo].[COMM_Discounts]
           ([DiscountCode]
           ,[DiscountDescription]
           ,[BrandID]
		   ,[PriceListID]
           ,[ProductID]
           ,[CategoryID]
           ,[PricingTypeID]
           ,[ProvisioningParameterName]
           ,[ProvisioningParameterValueExpression]
           ,[Context]
           ,[FromQuantity]
           ,[ToQuantity]
           ,[FromDuration]
           ,[ToDuration]
           ,[Discount]
           ,[DiscountRate]
           ,[BehaviourType]
           ,[ProductIdDiscount]
           ,[ApplyDuration]
           ,[ApplyQuantity]
           ,[OrderIndex]
           ,[ValidityBeginUtc]
           ,[ValidityEndUtc])
     VALUES
           (@DiscountCode
           ,@DiscountDescription
           ,@BrandID
		   ,@PriceListId
           ,@ProductID
           ,@ProductCategoryId
           ,@PricingTypeID
           ,@ProvisioningParameterName
           ,@ProvisioningParameterValueExpression
           ,@Context
           ,@FromQuantity
           ,@ToQuantity
           ,@FromDuration
           ,@ToDuration
           ,@Discount
           ,@DiscountRate
           ,@BehaviourType
           ,@ProductDiscountId
           ,@ApplyDuration
           ,@ApplyQuantity
           ,@OrderIndex
           ,@ValidityBeginUtc
           ,@ValidityEndUtc)
end
else
begin
	
	UPDATE [dbo].[COMM_Discounts]
       SET DiscountDescription = @DiscountDescription,
           BrandID = @BrandID,
		   PriceListID = @PriceListId,
           ProductID = @ProductID,
           CategoryId = @ProductCategoryId,
           PricingTypeID = @PricingTypeID,
           ProvisioningParameterName = @ProvisioningParameterName,
           ProvisioningParameterValueExpression = @ProvisioningParameterValueExpression,
           Context = @Context,
           FromQuantity = @FromQuantity,
           ToQuantity = @ToQuantity,
           FromDuration = @FromDuration,
           ToDuration = @ToDuration,
           Discount = @Discount,
           DiscountRate = @DiscountRate,
           BehaviourType = @BehaviourType,
           ProductIdDiscount = @ProductDiscountId,
           ApplyDuration = @ApplyDuration,
           ApplyQuantity = @ApplyQuantity,
           OrderIndex = @OrderIndex,
           ValidityBeginUtc = @ValidityBeginUtc,
           ValidityEndUtc = @ValidityEndUtc
	 where DiscountiD=@DiscountId
		   


end