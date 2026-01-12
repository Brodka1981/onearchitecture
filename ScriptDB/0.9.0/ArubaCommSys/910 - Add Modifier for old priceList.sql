use ArubaCommSys

if not exists(   select 1
		  from COMM_PriceModifierRules 
		 where PriceListID = (select PriceListID from COMM_PriceLists where Name='Default') 
		   and ProductID in ( select ProductID 
					from COMM_Products 
					where ProductCode in ('FW1_15A','FW2_15A','FW3_15A','FW4_15A','FW5_15A','FW6_15A') ))

	INSERT INTO [COMM_PriceModifierRules]
		   ([BrandID],	[CustomerID],	[PriceListID],	[ProductID],	[CategoryID],	[ParentProductID],	[ParentCategoryID],	[ProvisioningParameterName],[ProvisioningParameterValueExpression],	[PricingTypeID],[DiscountRate],	[Price],[CustomModifier]) 
	select [BrandID],	[CustomerID],	
	       (select PriceListID from COMM_PriceLists where Name='Default') [PriceListID],	
	       [ProductID],	[CategoryID],	[ParentProductID],	[ParentCategoryID],	[ProvisioningParameterName],[ProvisioningParameterValueExpression],	[PricingTypeID],[DiscountRate],	[Price],[CustomModifier] 
	  from COMM_PriceModifierRules 
	 where PriceListID = (select PriceListID from COMM_PriceLists where Name='Default2015') 
	   and ProductID in ( select ProductID 
				from COMM_Products 
				where ProductCode in ('FW1_15A','FW2_15A','FW3_15A','FW4_15A','FW5_15A','FW6_15A') )