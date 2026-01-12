use ArubaCommSys
GO

DECLARE @ProdTbl TABLE
(
	ProdId int, 
	ProdCode nvarchar(10)
);

INSERT INTO @ProdTbl(ProdId, ProdCode)
SELECT ProductID, ProductCode from COMM_Products where ProductCode in
('FW1_C25', 'FW2_C25', 'FW3_C25', 'FW4_C25'
, 'FW5_C25', 'FW6_C25', 'FW7_C25', 'SW1_C25'
, 'SW2_C25', 'SW3_C25', 'SW4_C25', 'SW5_C25'
, 'SW6_C25')

declare @BrandId int
declare @PriceListID int
declare @DiscountProductId int
declare @ProductId int
declare @ProductCode nvarchar(10)

select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'
select @PriceListID = PriceListId from COMM_PriceLists where PriceListCode = 'CLOUDDCS_CONSIP25'
select @DiscountProductId = ProductId from COMM_Products where productCode='COMDSC_C25'

declare @DiscountCode varchar(50) 

DECLARE prod_cur CURSOR FOR
Select ProdId, ProdCode from @ProdTbl

OPEN prod_cur
FETCH NEXT from prod_cur
INTO @ProductId, @ProductCode

WHILE @@FETCH_STATUS = 0
BEGIN

	set @DiscountCode = 'CLOUDDCS_CONSIP_'+@ProductCode+'_1Y'
	if not exists(select 1 from COMM_Discounts where discountCode=@DiscountCode)
	begin
		INSERT INTO [dbo].[COMM_Discounts]
					([DiscountCode],[DiscountDescription],[BrandID],[PriceListID],[ProductID],[PricingTypeID],[FromDuration],[ToDuration],[DiscountRate],[BehaviourType],[ProductIdDiscount],[ValidityBeginUtc],[ApplyToOrder])
			 VALUES (@DiscountCode, 'Consip commitment 1 year '+@ProductCode, @BrandID, @PriceListId, @ProductId,2,12,35,0.1,1,@DiscountProductId,GETUTCDATE(),1)
	end     

	set @DiscountCode = 'CLOUDDCS_CONSIP_'+@ProductCode+'_1Y_RENEW'
	if not exists(select 1 from COMM_Discounts where discountCode=@DiscountCode)
	begin
		INSERT INTO [dbo].[COMM_Discounts]
					([DiscountCode],[DiscountDescription],[BrandID],[PriceListID],[ProductID],[PricingTypeID],[FromDuration],[ToDuration],[DiscountRate],[BehaviourType],[ProductIdDiscount],[ValidityBeginUtc],[ApplyToOrder])
			 VALUES (@DiscountCode, 'Consip commitment 1 year renew '+@ProductCode, @BrandID, @PriceListId, @ProductId,3,12,35,0.1,1,@DiscountProductId,GETUTCDATE(),1)
	end

	set @DiscountCode = 'CLOUDDCS_CONSIP_'+@ProductCode+'_3Y'
	if not exists(select 1 from COMM_Discounts where discountCode=@DiscountCode)
	begin
		INSERT INTO [dbo].[COMM_Discounts]
					([DiscountCode],[DiscountDescription],[BrandID],[PriceListID],[ProductID],[PricingTypeID],[FromDuration],[DiscountRate],[BehaviourType],[ProductIdDiscount],[ValidityBeginUtc],[ApplyToOrder])
			 VALUES (@DiscountCode, 'Consip commitment 3 years '+@ProductCode, @BrandID, @PriceListId, @ProductId,2,36,0.19,1,@DiscountProductId,GETUTCDATE(),1)
	end     

	set @DiscountCode = 'CLOUDDCS_CONSIP_'+@ProductCode+'_3Y_RENEW'
	if not exists(select 1 from COMM_Discounts where discountCode=@DiscountCode)
	begin
		INSERT INTO [dbo].[COMM_Discounts]
					([DiscountCode],[DiscountDescription],[BrandID],[PriceListID],[ProductID],[PricingTypeID],[FromDuration],[DiscountRate],[BehaviourType],[ProductIdDiscount],[ValidityBeginUtc],[ApplyToOrder])
			 VALUES (@DiscountCode, 'Consip commitment 3 years renew '+@ProductCode, @BrandID, @PriceListId, @ProductId,3,36,0.19,1,@DiscountProductId,GETUTCDATE(),1)

	end 

	FETCH NEXT from prod_cur
	INTO @ProductId, @ProductCode

END

CLOSE prod_cur
DEALLOCATE prod_cur

GO