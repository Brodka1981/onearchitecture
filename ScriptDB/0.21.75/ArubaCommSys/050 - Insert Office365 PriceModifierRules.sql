USE [ArubaCommSys]
GO

declare @BrandId int
declare @PriceListId int
declare @ProductId int
declare @FromQuantity int
declare @PricingTypeId int 
declare @Price decimal(18,2)
select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'
select @PriceListId = PriceListID from COMM_PriceLists where PriceListCode='MSO365_2015'

---------Office 365 - Business Essentials-------------
--from 5

select @ProductId = ProductId from COMM_Products where productCode='MSO365-ESS'
set @FromQuantity = 5
set @Price = 4.69
set @PricingTypeId = 2
if not exists (select 1 from COMM_PriceModifierRules where ProductID = @ProductId and FromQuantity=@FromQuantity and PricingTypeId=@PricingTypeId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[CustomerID],[PriceListID],[ProductID],[CategoryID],[ParentProductID]
           ,[ParentCategoryID],[ProvisioningParameterName],[ProvisioningParameterValueExpression]
           ,[PricingTypeID],[DiscountRate],[Price],[CustomModifier],[FromQuantity])
     VALUES
           (@BrandId,null, @PriceListId,@ProductId,null,null,null,null,null,@PricingTypeId,
           null,@Price,null,@FromQuantity)
end

set @FromQuantity = 5
set @Price = 4.69
set @PricingTypeId = 3
if not exists (select 1 from COMM_PriceModifierRules where ProductID = @ProductId and FromQuantity=@FromQuantity and PricingTypeId=@PricingTypeId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[CustomerID],[PriceListID],[ProductID],[CategoryID],[ParentProductID]
           ,[ParentCategoryID],[ProvisioningParameterName],[ProvisioningParameterValueExpression]
           ,[PricingTypeID],[DiscountRate],[Price],[CustomModifier],[FromQuantity])
     VALUES
           (@BrandId,null, @PriceListId,@ProductId,null,null,null,null,null,@PricingTypeId,
           null,@Price,null,@FromQuantity)
end

--from 11
set @FromQuantity = 11
set @Price = 4.19
set @PricingTypeId = 2
if not exists (select 1 from COMM_PriceModifierRules where ProductID = @ProductId and FromQuantity=@FromQuantity and PricingTypeId=@PricingTypeId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[CustomerID],[PriceListID],[ProductID],[CategoryID],[ParentProductID]
           ,[ParentCategoryID],[ProvisioningParameterName],[ProvisioningParameterValueExpression]
           ,[PricingTypeID],[DiscountRate],[Price],[CustomModifier],[FromQuantity])
     VALUES
           (@BrandId,null, @PriceListId,@ProductId,null,null,null,null,null,@PricingTypeId,
           null,@Price,null,@FromQuantity)
end
set @FromQuantity = 11
set @Price = 4.19
set @PricingTypeId = 3
if not exists (select 1 from COMM_PriceModifierRules where ProductID = @ProductId and FromQuantity=@FromQuantity and PricingTypeId=@PricingTypeId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[CustomerID],[PriceListID],[ProductID],[CategoryID],[ParentProductID]
           ,[ParentCategoryID],[ProvisioningParameterName],[ProvisioningParameterValueExpression]
           ,[PricingTypeID],[DiscountRate],[Price],[CustomModifier],[FromQuantity])
     VALUES
           (@BrandId,null, @PriceListId,@ProductId,null,null,null,null,null,@PricingTypeId,
           null,@Price,null,@FromQuantity)
end


---------Office 365 - Business-------------
--from 5
select @ProductId = ProductId from COMM_Products where productCode='MSO365-BUS'
set @FromQuantity = 5
set @Price = 9.99
set @PricingTypeId = 2
if not exists (select 1 from COMM_PriceModifierRules where ProductID = @ProductId and FromQuantity=@FromQuantity and PricingTypeId=@PricingTypeId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[CustomerID],[PriceListID],[ProductID],[CategoryID],[ParentProductID]
           ,[ParentCategoryID],[ProvisioningParameterName],[ProvisioningParameterValueExpression]
           ,[PricingTypeID],[DiscountRate],[Price],[CustomModifier],[FromQuantity])
     VALUES
           (@BrandId,null, @PriceListId,@ProductId,null,null,null,null,null,@PricingTypeId,
           null,@Price,null,@FromQuantity)
end

set @FromQuantity = 5
set @Price = 9.99
set @PricingTypeId = 3
if not exists (select 1 from COMM_PriceModifierRules where ProductID = @ProductId and FromQuantity=@FromQuantity and PricingTypeId=@PricingTypeId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[CustomerID],[PriceListID],[ProductID],[CategoryID],[ParentProductID]
           ,[ParentCategoryID],[ProvisioningParameterName],[ProvisioningParameterValueExpression]
           ,[PricingTypeID],[DiscountRate],[Price],[CustomModifier],[FromQuantity])
     VALUES
           (@BrandId,null, @PriceListId,@ProductId,null,null,null,null,null,@PricingTypeId,
           null,@Price,null,@FromQuantity)
end

--from 11

set @FromQuantity = 11
set @Price = 8.79
set @PricingTypeId = 2
if not exists (select 1 from COMM_PriceModifierRules where ProductID = @ProductId and FromQuantity=@FromQuantity and PricingTypeId=@PricingTypeId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[CustomerID],[PriceListID],[ProductID],[CategoryID],[ParentProductID]
           ,[ParentCategoryID],[ProvisioningParameterName],[ProvisioningParameterValueExpression]
           ,[PricingTypeID],[DiscountRate],[Price],[CustomModifier],[FromQuantity])
     VALUES
           (@BrandId,null, @PriceListId,@ProductId,null,null,null,null,null,@PricingTypeId,
           null,@Price,null,@FromQuantity)
end

set @FromQuantity = 11
set @Price = 8.79
set @PricingTypeId = 3
if not exists (select 1 from COMM_PriceModifierRules where ProductID = @ProductId and FromQuantity=@FromQuantity and PricingTypeId=@PricingTypeId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[CustomerID],[PriceListID],[ProductID],[CategoryID],[ParentProductID]
           ,[ParentCategoryID],[ProvisioningParameterName],[ProvisioningParameterValueExpression]
           ,[PricingTypeID],[DiscountRate],[Price],[CustomModifier],[FromQuantity])
     VALUES
           (@BrandId,null, @PriceListId,@ProductId,null,null,null,null,null,@PricingTypeId,
           null,@Price,null,@FromQuantity)
end

---------Office 365 - Business Premium-------------
--from 5
select @ProductId = ProductId from COMM_Products where productCode='MSO365-PRE'
set @FromQuantity = 5
set @Price = 11.49
set @PricingTypeId = 2
if not exists (select 1 from COMM_PriceModifierRules where ProductID = @ProductId and FromQuantity=@FromQuantity and PricingTypeId=@PricingTypeId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[CustomerID],[PriceListID],[ProductID],[CategoryID],[ParentProductID]
           ,[ParentCategoryID],[ProvisioningParameterName],[ProvisioningParameterValueExpression]
           ,[PricingTypeID],[DiscountRate],[Price],[CustomModifier],[FromQuantity])
     VALUES
           (@BrandId,null, @PriceListId,@ProductId,null,null,null,null,null,@PricingTypeId,
           null,@Price,null,@FromQuantity)
end

set @FromQuantity = 5
set @Price = 11.49
set @PricingTypeId = 3
if not exists (select 1 from COMM_PriceModifierRules where ProductID = @ProductId and FromQuantity=@FromQuantity and PricingTypeId=@PricingTypeId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[CustomerID],[PriceListID],[ProductID],[CategoryID],[ParentProductID]
           ,[ParentCategoryID],[ProvisioningParameterName],[ProvisioningParameterValueExpression]
           ,[PricingTypeID],[DiscountRate],[Price],[CustomModifier],[FromQuantity])
     VALUES
           (@BrandId,null, @PriceListId,@ProductId,null,null,null,null,null,@PricingTypeId,
           null,@Price,null,@FromQuantity)
end

--from 11

set @FromQuantity = 11
set @Price = 10.49
set @PricingTypeId = 2
if not exists (select 1 from COMM_PriceModifierRules where ProductID = @ProductId and FromQuantity=@FromQuantity and PricingTypeId=@PricingTypeId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[CustomerID],[PriceListID],[ProductID],[CategoryID],[ParentProductID]
           ,[ParentCategoryID],[ProvisioningParameterName],[ProvisioningParameterValueExpression]
           ,[PricingTypeID],[DiscountRate],[Price],[CustomModifier],[FromQuantity])
     VALUES
           (@BrandId,null, @PriceListId,@ProductId,null,null,null,null,null,@PricingTypeId,
           null,@Price,null,@FromQuantity)
end

set @FromQuantity = 11
set @Price = 10.49
set @PricingTypeId = 3
if not exists (select 1 from COMM_PriceModifierRules where ProductID = @ProductId and FromQuantity=@FromQuantity and PricingTypeId=@PricingTypeId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[CustomerID],[PriceListID],[ProductID],[CategoryID],[ParentProductID]
           ,[ParentCategoryID],[ProvisioningParameterName],[ProvisioningParameterValueExpression]
           ,[PricingTypeID],[DiscountRate],[Price],[CustomModifier],[FromQuantity])
     VALUES
           (@BrandId,null, @PriceListId,@ProductId,null,null,null,null,null,@PricingTypeId,
           null,@Price,null,@FromQuantity)
end