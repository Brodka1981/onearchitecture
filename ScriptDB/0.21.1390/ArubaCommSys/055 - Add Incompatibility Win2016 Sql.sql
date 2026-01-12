  use ArubaCommSys
  
  declare @BrandCode varchar(50) = 'ARUBA'
  declare @CatalogRuleTypeId int = 3
  declare @ProductACode varchar(50)
  declare @ProductBCode varchar(50)
     
  declare @BrandId int  
  declare @ProductAId int  
  declare @ProductBId int    
  select @BrandId = BrandId from COMM_Brands where BrandCode = @BrandCode 

  set @ProductACode = 'VDSOSW1_22D'
  set @ProductBCode = 'VDSDB1_22D'
  select @ProductAId = ProductId from COMM_Products where ProductCode= @ProductACode
  select @ProductBId = ProductID from COMM_Products where ProductCode= @ProductBCode

  if not exists(select 1 from COMM_CatalogRules where ProductAID = @ProductAId and ProductBID = @ProductBId and CatalogRuleTypeID = @CatalogRuleTypeId)
  begin

	insert into COMM_CatalogRules (ProductAID,ProductBID,CatalogRuleTypeID,BrandId,Locked)
	values (@ProductAId,@ProductBId,@CatalogRuleTypeId,@BrandId,0)

  end

  set @ProductACode = 'VDSOSW1_22D'
  set @ProductBCode = 'VDSDB2_22D'
  select @ProductAId = ProductId from COMM_Products where ProductCode= @ProductACode
  select @ProductBId = ProductID from COMM_Products where ProductCode= @ProductBCode

  if not exists(select 1 from COMM_CatalogRules where ProductAID = @ProductAId and ProductBID = @ProductBId and CatalogRuleTypeID = @CatalogRuleTypeId)
  begin

	insert into COMM_CatalogRules (ProductAID,ProductBID,CatalogRuleTypeID,BrandId,Locked)
	values (@ProductAId,@ProductBId,@CatalogRuleTypeId,@BrandId,0)

  end