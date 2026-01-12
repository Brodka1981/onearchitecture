use ArubaCommSys

declare @ProductCategoryCode nvarchar(50) = 'CLDBK-SD' 

declare @ProductCategoryId int 
declare @MasterSDProductCategoryId int
declare @BrandId int

select @ProductCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @ProductCategoryCode 
select @MasterSDProductCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'DED-SRV'
SELECT @BrandId = BrandId FROM COMM_Brands where BrandCode = 'Aruba'

--Catalog Rules
if exists (select 1 from COMM_CatalogRules where ProductCategoryAID = @ProductCategoryId and ProductCategoryBID = @MasterSDProductCategoryId and CatalogRuleTypeID = 2)
begin

	update COMM_CatalogRules 
	   set Locked = 0
	 where ProductCategoryAID = @ProductCategoryId 
	   and ProductCategoryBID = @MasterSDProductCategoryId 
	   and CatalogRuleTypeID = 2

end