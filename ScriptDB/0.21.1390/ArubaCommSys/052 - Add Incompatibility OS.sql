  use ArubaCommSys
  
  declare @BrandCode varchar(50) = 'ARUBA'
  declare @CatalogRuleTypeId int = 3
  declare @ProductACode varchar(50)
  declare @ProductCategoryBCode varchar(50)
     
  declare @BrandId int  
  declare @ProductAId int  
  declare @ProductCategoryBId int    
  select @BrandId = BrandId from COMM_Brands where BrandCode = @BrandCode 

  set @ProductACode = 'VDS101_22D'
  set @ProductCategoryBCode = 'DB-MSSQL'
  select @ProductAId = ProductId from COMM_Products where ProductCode= @ProductACode
  select @ProductCategoryBId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode= @ProductCategoryBCode

  if not exists(select 1 from COMM_CatalogRules where ProductAID = @ProductAId and ProductCategoryBID = @ProductCategoryBId and CatalogRuleTypeID = @CatalogRuleTypeId)
  begin

	insert into COMM_CatalogRules (ProductAID,ProductCategoryBID,CatalogRuleTypeID,BrandId,Locked)
	values (@ProductAId,@ProductCategoryBId,@CatalogRuleTypeId,@BrandId,0)

  end


  set @ProductACode = 'VDS101_22D'
  set @ProductCategoryBCode = 'OS-Win'
  select @ProductAId = ProductId from COMM_Products where ProductCode= @ProductACode
  select @ProductCategoryBId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode= @ProductCategoryBCode

  if not exists(select 1 from COMM_CatalogRules where ProductAID = @ProductAId and ProductCategoryBID = @ProductCategoryBId and CatalogRuleTypeID = @CatalogRuleTypeId)
  begin

	insert into COMM_CatalogRules (ProductAID,ProductCategoryBID,CatalogRuleTypeID,BrandId,Locked)
	values (@ProductAId,@ProductCategoryBId,@CatalogRuleTypeId,@BrandId,0)

  end

  set @ProductCategoryBCode = 'OS-CentOs'
  select @ProductAId = ProductId from COMM_Products where ProductCode= @ProductACode
  select @ProductCategoryBId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode= @ProductCategoryBCode

  if not exists(select 1 from COMM_CatalogRules where ProductAID = @ProductAId and ProductCategoryBID = @ProductCategoryBId and CatalogRuleTypeID = @CatalogRuleTypeId)
  begin

	insert into COMM_CatalogRules (ProductAID,ProductCategoryBID,CatalogRuleTypeID,BrandId,Locked)
	values (@ProductAId,@ProductCategoryBId,@CatalogRuleTypeId,@BrandId,0)

  end

  
  

