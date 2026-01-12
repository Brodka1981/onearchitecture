/*
Script per rendere incompatibili le "nuove bande errate" con gli housing: 
'BF20', 'BF21', 'BF22', 'BC20', 'BC21', 'BC22', 'BC23', 'BC24'
*/

--recupero del BrandId del Brand "Aruba" 
declare @BrandId INT = 0
select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'

--recupero del ProductID del prodotto "Housing" 
declare @ProductIdHousing INT = 0
select @ProductIdHousing = ProductId from Comm_Products where ProductCode = 'HOUSING'

INSERT INTO [dbo].[COMM_CatalogRules]
([ProductAID],[CatalogRuleTypeID],[BrandID],[ProductBID],[Locked])
	select ProductID [ProductAID], 3 [CatalogRuleTypeID], @BrandId [BrandID], @ProductIdHousing [ProductBID], 0 [Locked] 
	from COMM_Products 
	where productcode in ('BF20','BF21','BF22','BC20','BC21','BC22','BC23','BC24')
	and not exists (select 1 from COMM_CatalogRules where ProductAID = COMM_Products.ProductId and ProductBID = @ProductIdHousing and CatalogRuleTypeID = 3)