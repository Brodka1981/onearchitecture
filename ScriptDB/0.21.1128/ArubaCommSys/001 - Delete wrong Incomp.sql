use ArubaCommSys

delete COMM_CatalogRules 
 where CatalogRuleID in (
		select COMM_CatalogRules.CatalogRuleID 
		  from COMM_CatalogRules 
		  inner join COMM_ProductCategories on COMM_ProductCategories.ProductCategoryID = COMM_CatalogRules.ProductCategoryBID
		  inner join COMM_Products on COMM_Products.ProductID = COMM_CatalogRules.ProductAID
		 where COMM_ProductCategories.ProductCategoryCode = 'OFFERTE'
		   and COMM_CatalogRules.CatalogRuleTypeID = 3
		   and COMM_Products.ProductCode in ('BF20','BC20','BC21','BC22') )
       