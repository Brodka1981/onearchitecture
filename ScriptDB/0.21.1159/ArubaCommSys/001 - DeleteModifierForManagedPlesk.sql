use [ArubaCommSys]

delete from [ArubaCommSys].[dbo].[COMM_PriceModifierRules] where PriceModifierRuleID in 
(SELECT PriceModifierRuleID
FROM [ArubaCommSys].[dbo].[COMM_PriceModifierRules] inner join COMM_Products on COMM_Products.ProductID = COMM_PriceModifierRules.ProductID
where COMM_Products.ProductId in (select ProductID from COMM_Products where name like '%plesk%')
and ParentProductID = (select ProductID from COMM_products where ProductCode='TS2')
and Price=0)