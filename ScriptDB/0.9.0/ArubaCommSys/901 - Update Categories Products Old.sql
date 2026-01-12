use ArubaCommSys
 
update [dbo].[COMM_Products] 
   set ProductCategoryID = (select max(ProductCategoryID) 
			      from COMM_ProductCategories
			     where ProductCategoryCode = 'POW-HOU')
 where ProductCode like 'HO3' 
 
update [dbo].[COMM_Products] 
   set ProductCategoryID = (select max(ProductCategoryID) 
			      from COMM_ProductCategories
			     where ProductCategoryCode = 'UNIT-HOU')
 where ProductCode like 'HO2'

update dbo.COMM_CatalogRules 
   set MinQuantity = 0,
       MaxQuantity = 5
where ProductCategoryAID = (select ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'PSKLP')
  and ProductCategoryBID = (select ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'SERVER')

