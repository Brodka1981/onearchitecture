  use ArubaCommSys
  
  declare @BrandCode varchar(50) = 'ARUBA'
  declare @CatalogRuleTypeId int = 3
  declare @ProductCategoryACode varchar(50)
  declare @ProductCategoryBCode varchar(50)
     
  declare @BrandId int  
  declare @ProductCategoryAId int  
  declare @ProductCategoryBId int    
  select @BrandId = BrandId from COMM_Brands where BrandCode = @BrandCode 

  set @ProductCategoryACode = 'PSK'
  set @ProductCategoryBCode = 'VDS-OPENSTACK'
  select @ProductCategoryAId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode= @ProductCategoryACode
  select @ProductCategoryBId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode= @ProductCategoryBCode

  if not exists(select 1 from COMM_CatalogRules where ProductCategoryAID = @ProductCategoryAId and ProductCategoryBID = @ProductCategoryBId and CatalogRuleTypeID = @CatalogRuleTypeId)
  begin

	insert into COMM_CatalogRules (ProductCategoryAID,ProductCategoryBID,CatalogRuleTypeID,BrandId,Locked)
	values (@ProductCategoryAId,@ProductCategoryBId,@CatalogRuleTypeId,@BrandId,0)

  end

  set @ProductCategoryACode = 'PSKM'
  set @ProductCategoryBCode = 'VDS-OPENSTACK'
  select @ProductCategoryAId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode= @ProductCategoryACode
  select @ProductCategoryBId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode= @ProductCategoryBCode

  if not exists(select 1 from COMM_CatalogRules where ProductCategoryAID = @ProductCategoryAId and ProductCategoryBID = @ProductCategoryBId and CatalogRuleTypeID = @CatalogRuleTypeId)
  begin

	insert into COMM_CatalogRules (ProductCategoryAID,ProductCategoryBID,CatalogRuleTypeID,BrandId,Locked)
	values (@ProductCategoryAId,@ProductCategoryBId,@CatalogRuleTypeId,@BrandId,0)

  end