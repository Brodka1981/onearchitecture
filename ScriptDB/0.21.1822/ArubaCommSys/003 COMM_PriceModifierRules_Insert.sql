use ArubaCommSys
Insert Into ArubaCommSys.dbo.COMM_PriceModifierRules
SELECT  
	BrandID
  , CustomerID
  , (select PriceListId from COMM_PriceLists where PriceListCode = 'MSO365_2024')as  PriceListId
  , ProductID
  , CategoryID
  , ParentProductID
  , ParentCategoryID
  , ProvisioningParameterName
  , ProvisioningParameterValueExpression
  , PricingTypeID
  , DiscountRate
  , CASE 
        WHEN Price = 4.69 and FromQuantity =5 THEN 7.04 
        WHEN Price = 4.19 and FromQuantity =11 THEN 6.29 
        WHEN Price = 9.99 and FromQuantity =5 THEN 12.37 
        WHEN Price = 8.79 and FromQuantity =11 THEN 10.88
        WHEN Price = 11.49 and FromQuantity =5 THEN 14.36
        WHEN Price = 10.49 and FromQuantity =11 THEN 13.11
    END AS Price
  , CustomModifier
  , FromQuantity
FROM 
	ArubaCommSys.dbo.COMM_PriceModifierRules cpm
where	PriceListID = (select PriceListId from COMM_PriceLists where PriceListCode = 'MSO365_2015')
and NOT EXISTS (
    SELECT 	1  from    COMM_PriceModifierRules cpm2
    join 	ArubaCommSys.dbo.COMM_PriceListElements cpl on cpl.PriceListID = cpm2.PriceListID
    join 	COMM_PriceLists cp on cp.PriceListID = cpl.PriceListID
    WHERE 	cp.PriceListCode = 'MSO365_2024'
)