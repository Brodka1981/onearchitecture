USE ArubaCommSys

DECLARE @PriceListNew INT;
DECLARE @PriceListOld INT;
SELECT @PriceListOld = PriceListID FROM [dbo].[COMM_PriceLists] WHERE PriceListCode = 'Default2015_B'
SELECT @PriceListNew = PriceListID FROM [dbo].[COMM_PriceLists] WHERE PriceListCode = 'Default2015_C'

insert into COMM_PriceModifierRules (
      [BrandID]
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
      ,[CustomModifier] ) 
select 
      [BrandID]
      ,[CustomerID]
      ,@PriceListNew [PriceListID]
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
  from COMM_PriceModifierRules a
 where PriceListID = @PriceListOld
   and not exists (select * 
                     from COMM_PriceModifierRules 
                    where ProductID = a.ProductID                      
                      and PriceListID = @PriceListNew)