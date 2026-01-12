USE [ArubaCommSys]
GO
declare @BrandId int
select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'
declare @DefaultPriceListId int
select @DefaultPriceListId = PriceListId from COMM_PriceLists where PriceListCode = 'Default'
declare @DBQ1ProductId int
select @DBQ1ProductId=ProductId from COMM_Products where ProductCode = 'DBQ1'


if not exists(select 1 from COMM_PriceModifierRules where PriceListID = @DefaultPriceListId and ProductID = @DBQ1ProductId)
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
			   ,@DefaultPriceListId
			   ,@DBQ1ProductId
			   ,null
			   ,null
			   ,null
			   ,null
			   ,null
			   ,2
			   ,null
			   ,0
			   ,'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.MinCoreSqlServerModifier'
			   ,null)
end
GO


