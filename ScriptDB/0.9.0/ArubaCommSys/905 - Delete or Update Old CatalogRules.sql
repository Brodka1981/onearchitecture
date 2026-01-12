use ArubaCommSys
GO
delete COMM_CatalogRules 
where ProductBID = (select ProductID from COMM_Products where ProductCode='OS3')
  and ProductCategoryAID = (select ProductCategoryID from COMM_ProductCategories where ProductCategoryCode='PSK')
  and CatalogRuleTypeID = 3
GO