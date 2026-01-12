Use ArubaCommSys
begin tran

declare @PriceListIdActual int
declare @PriceListIdOld int
declare @ProductId int
declare @ParentProductId int
select @PriceListIdActual = PriceListId from COMM_PriceLists where PriceListCode='Default2015'
select @PriceListIdOld = PriceListId from COMM_PriceLists where PriceListCode='Default'

--perc 33832 CO4_15A default 33826 PRO5_6_15A must have price=0
select @ProductId = ProductId from COMM_Products where ProductCode='CO4_15A'
select @ParentProductId = ProductId from COMM_Products where ProductCode='PRO5_6_15A'

if NOT exists(select * from [COMM_PriceModifierRules] where [BrandID]=2 and [PriceListID]= @PriceListIdActual and [ProductID]= @ProductId and [ParentProductID]=@ParentProductId and [PricingTypeID]=2)
begin
INSERT INTO [COMM_PriceModifierRules]
           ([BrandID],	[CustomerID],	[PriceListID],	[ProductID],	[CategoryID],	[ParentProductID],	[ParentCategoryID],	[ProvisioningParameterName],[ProvisioningParameterValueExpression],	[PricingTypeID],[DiscountRate],	[Price],[CustomModifier])
VALUES      (2,			NULL,    @PriceListIdActual,	 @ProductId,		NULL,    @ParentProductId,                    NULL,			       NULL,                                  NULL,	              2,          NULL,       0,           NULL )
end


select @ProductId = ProductId from COMM_Products where ProductCode='CO6_15A'
select @ParentProductId = ProductId from COMM_Products where ProductCode='PRO4_7_15A'

if NOT exists(select * from [COMM_PriceModifierRules] where [BrandID]=2 and [PriceListID]= @PriceListIdActual and [ProductID]= @ProductId and [ParentProductID]=@ParentProductId and [PricingTypeID]=2)
begin
INSERT INTO [COMM_PriceModifierRules]
           ([BrandID],	[CustomerID],	[PriceListID],	[ProductID],	[CategoryID],	[ParentProductID],	[ParentCategoryID],	[ProvisioningParameterName],[ProvisioningParameterValueExpression],	[PricingTypeID],[DiscountRate],	[Price],[CustomModifier])
VALUES      (2,			NULL,    @PriceListIdActual,	 @ProductId,		NULL,    @ParentProductId,                    NULL,			       NULL,                                  NULL,	              2,          NULL,       0,           NULL )
end

--Rule that ignore ParentProduct and if found PSKNA2 and TS2 apply price=0
select @ProductId = ProductId from COMM_Products where ProductCode='PSKN2'
select @ParentProductId = ProductId from COMM_Products where ProductCode='TS2'

if NOT exists(select * from [COMM_PriceModifierRules] where [BrandID]=2 and [PriceListID]= @PriceListIdActual and [ProductID]= @ProductId and [ParentProductID]=@ParentProductId and [PricingTypeID]=2 and CustomModifier='Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.ParentNotRootCustomModifier')
begin
INSERT INTO [COMM_PriceModifierRules]
           ([BrandID],	[CustomerID],	[PriceListID],	[ProductID],	[CategoryID],	[ParentProductID],	[ParentCategoryID],	[ProvisioningParameterName],[ProvisioningParameterValueExpression],	[PricingTypeID],[DiscountRate],	[Price],[CustomModifier])
VALUES      (2,			NULL,    @PriceListIdActual,	 @ProductId,  	        NULL,    @ParentProductId,	              NULL,			       NULL,			              NULL, 		      2,          NULL,	      0,'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.ParentNotRootCustomModifier' )
end

--Rule that ignore ParentProduct and if found PSKNA2 and TS2 apply price=0
select @ProductId = ProductId from COMM_Products where ProductCode='PSKN2'
select @ParentProductId = ProductId from COMM_Products where ProductCode='TS2'

if NOT exists(select * from [COMM_PriceModifierRules] where [BrandID]=2 and [PriceListID]= @PriceListIdOld and [ProductID]= @ProductId and [ParentProductID]=@ParentProductId and [PricingTypeID]=2 and CustomModifier='Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.ParentNotRootCustomModifier')
begin
INSERT INTO [COMM_PriceModifierRules]
           ([BrandID],	[CustomerID],	[PriceListID],	[ProductID],	[CategoryID],	[ParentProductID],	[ParentCategoryID],	[ProvisioningParameterName],[ProvisioningParameterValueExpression],	[PricingTypeID],[DiscountRate],	[Price],[CustomModifier])
VALUES      (2,			NULL, @PriceListIdOld,	 @ProductId,  	        NULL,    @ParentProductId,	              NULL,			       NULL,			              NULL, 		      2,          NULL,	      0,'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.ParentNotRootCustomModifier' )
end

commit