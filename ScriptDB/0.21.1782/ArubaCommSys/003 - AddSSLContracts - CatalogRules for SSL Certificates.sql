Use ArubaCommSys
GO

DECLARE @ProductCategory int
DECLARE @BrandID int

select @ProductCategory = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'SERVER'
select @BrandID = BrandId from COMM_Brands where BrandCode = 'Aruba'

insert into COMM_CatalogRules(ProductAID, ProductBID, CatalogRuleTypeID, BrandID, ProductCategoryBID, MinQuantity, MaxQuantity, Locked)
select P.ProductID, null, 2, @BrandID, @ProductCategory, 0, 1, 0 
from COMM_Products P 
where P.ProductCode like 'SSL%' 
	and not exists (select 1 from COMM_CatalogRules where ProductAID = P.ProductID and ProductCategoryBID = @ProductCategory and CatalogRuleTypeID = 2)

select @ProductCategory = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'OFFERTE'

insert into COMM_CatalogRules(ProductAID, ProductBID, CatalogRuleTypeID, BrandID, ProductCategoryBID, MinQuantity, MaxQuantity, Locked)
select P.ProductID, null, 2, @BrandID, @ProductCategory, 0, null, 0 
from COMM_Products P 
where P.ProductCode like 'SSL%' 
	and not exists (select 1 from COMM_CatalogRules where ProductAID = P.ProductID and ProductCategoryBID = @ProductCategory and CatalogRuleTypeID = 2)

GO