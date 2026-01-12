use ArubaCommSys

declare @ProductCodeA varchar(50)
declare @ProductCategoryCodeB varchar(50)
declare @ProductAID int
declare @ProductCategoryBID int
declare @BrandId int
select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'


--Incompatibility with LOC1
set @ProductCodeA = 'LOC1'
set @ProductCategoryCodeB = 'VDS-OPENSTACK'

select @ProductAID = ProductId from COMM_Products where ProductCode = @ProductCodeA
select @ProductCategoryBID = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @ProductCategoryCodeB

if not exists (select 1 from COMM_CatalogRules where ProductAID = @ProductAID and ProductCategoryBID = @ProductCategoryBID and CatalogRuleTypeID = 3)
begin

	INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])
     VALUES
           (@ProductAID,null,3,@BrandId,null,@ProductCategoryBID,null,null,null,0)

end

--Incompatibility with LOC2
set @ProductCodeA = 'LOC2'
set @ProductCategoryCodeB = 'VDS-OPENSTACK'

select @ProductAID = ProductId from COMM_Products where ProductCode = @ProductCodeA
select @ProductCategoryBID = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @ProductCategoryCodeB

if not exists (select 1 from COMM_CatalogRules where ProductAID = @ProductAID and ProductCategoryBID = @ProductCategoryBID and CatalogRuleTypeID = 3)
begin

	INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])
     VALUES
           (@ProductAID,null,3,@BrandId,null,@ProductCategoryBID,null,null,null,0)

end