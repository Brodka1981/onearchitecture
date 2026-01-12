use ArubaCommSys

declare @BrandCode varchar(50) = 'Aruba'
declare @PriceListCode varchar(50) = 'Default2017_A'
declare @ProductCodePadre varchar(50) = 'PRO4_7_15A'
declare @ProductCodeFiglio varchar(50) = 'MR4_15A'
declare @Price decimal(18,2) = 20
declare @PriceTypeId int = 2

declare @PriceListId int
select @PriceListId=PriceListID from COMM_PriceLists where PriceListCode=@PriceListCode

declare @ProductIdPadre int
select @ProductIdPadre=ProductId from COMM_Products where ProductCode = @ProductCodePadre

declare @ProductIdFiglio int
select @ProductIdFiglio=ProductId from COMM_Products where ProductCode = @ProductCodeFiglio

declare @BrandId int
select @BrandId = BrandId from COMM_Brands where BrandCode=@BrandCode

if not exists(select 1 from COMM_PriceModifierRules where [PriceListID]=@PriceListId and [ParentProductID]=@ProductIdPadre and [ProductID]= @ProductIdFiglio)
begin
	
	
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID]
           ,[CustomerID]
           ,[PriceListID]
           ,[ProductID]
           ,[CategoryID]
           ,[ParentProductID]
           ,[ParentCategoryID]
           ,[ProvisioningParameterName]
           ,[ProvisioningParameterValueExpression]
           ,[PricingTypeID]
           ,[DiscountRate]
           ,[Price]
           ,[CustomModifier]
           ,[FromQuantity])
     VALUES
           (@BrandId
           ,null
           ,@PriceListId
           ,@ProductIdFiglio
           ,null
           ,@ProductIdPadre
           ,null
           ,null
           ,null
           ,@PriceTypeId
           ,null
           ,@Price
           ,null
           ,null)

end
