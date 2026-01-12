use ArubaCommSys

--Parameters
declare @ProductCode varchar(50) = 'PRO_STORAGE2_8_19A'

--Don't touch
declare @DiscountProductCode varchar(50) = 'SD1MONFREE'
declare @PriceListCode varchar(50) = 'DCSERVICE_19A'
declare @ProductCategoryCode varchar(50) = 'DED-SRV'
declare @DiscountCodePrefix varchar(50) = '1MONTHFREE'
declare @DiscountCode varchar(50) = @DiscountCodePrefix + '_' + @ProductCode
declare @DiscountDes varchar(50) = 'Offerta Dc Service 1 mese gratis ' + @ProductCode
declare @ValidityBegin datetime = GETUTCDATE()
declare @ValidityEnd datetime = null

declare @ProductId int
declare @DiscountProductId int
declare @BrandId int
declare @ProductCategoryId int
declare @PriceListId int

if not exists (select 1 from COMM_Discounts where DiscountCode = @DiscountCode)
begin
	
	select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'
	select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
	select @DiscountProductId = ProductId from COMM_Products where ProductCode = @DiscountProductCode
	select @ProductCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ProductCategoryCode
	select @PriceListId = PriceListId from COMM_PriceLists where PriceListCode = @PriceListCode and ProductCategoryId = @ProductCategoryId

	if @PriceListId is not null and @ProductId is not null and @ProductCategoryId is not null 
	begin
		
		if not exists (select 1 from COMM_Discounts where DiscountCode = @DiscountCode+'-FIRST')
		begin

			--First Purchase
			INSERT INTO [dbo].[COMM_Discounts]
					   ([DiscountCode],[DiscountDescription],[BrandID],[PriceListID],[ProductID],[CategoryID],[PricingTypeID]
					   ,[ProvisioningParameterName],[ProvisioningParameterValueExpression],[Context],[FromQuantity],[ToQuantity]
					   ,[FromDuration],[ToDuration],[Discount],[DiscountRate],[BehaviourType],[ProductIdDiscount]
					   ,[ApplyDuration],[ApplyQuantity],[OrderIndex],[ValidityBeginUtc],[ValidityEndUtc],[AddDuration],[ApplyToOrder])
				 VALUES
					   (@DiscountCode+'-FIRST',@DiscountDes,@BrandId,@PriceListId,@ProductId,null,
						2, --PricingTypeId
						null,null,
						null,-- context
						null,null,
						12,null,null,null,1, @DiscountProductId,null,null,null,@ValidityBegin,@ValidityEnd,1,1)
		end

		if not exists (select 1 from COMM_Discounts where DiscountCode = @DiscountCode+'-RENEW')
		begin
			--Renew
			INSERT INTO [dbo].[COMM_Discounts]
					   ([DiscountCode],[DiscountDescription],[BrandID],[PriceListID],[ProductID],[CategoryID],[PricingTypeID]
					   ,[ProvisioningParameterName],[ProvisioningParameterValueExpression],[Context],[FromQuantity],[ToQuantity]
					   ,[FromDuration],[ToDuration],[Discount],[DiscountRate],[BehaviourType],[ProductIdDiscount]
					   ,[ApplyDuration],[ApplyQuantity],[OrderIndex],[ValidityBeginUtc],[ValidityEndUtc],[AddDuration],[ApplyToOrder])
				 VALUES
					   (@DiscountCode+'-RENEW',@DiscountDes,@BrandId,@PriceListId,@ProductId,null,
						3, --PricingTypeId
						null,null,
						'1MONTHOFFERACTIVE',-- context
						null,null,
						12,null,null,null,1, @DiscountProductId,null,null,null,@ValidityBegin,@ValidityEnd,1,1)
		end
	end
end
	




