  use ArubaCommSys

  declare @PriceListCode varchar(50) = 'DCSERVICE_22D'
  declare @BrandCode varchar(50) = 'ARUBA'
  declare @PricingTypeId int = 2
  declare @ProductCode varchar(50)
  declare @CustomModifier nvarchar(256)
  declare @PriceListId int 
  declare @BrandId int  
  declare @ProductId int  
  select @PriceListId = PriceListId from COMM_PriceLists where PriceListCode = @PriceListCode
  select @BrandId = BrandId from COMM_Brands where BrandCode = @BrandCode
  
  
  --Windows Server 2016 64bit
  set @ProductCode = 'VDSOSW1_22D'
  set @CustomModifier = 'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.MinCoreWinServerLicenseModifier'
  select @ProductId = ProductId from COMM_Products where productCode=@ProductCode
  if not exists(select 1 from COMM_PriceModifierRules where ProductID = @ProductId and CustomModifier = @CustomModifier)
  begin

	insert into COMM_PriceModifierRules(BrandId,PriceListID,ProductID,PricingTypeID,Price,CustomModifier)
	values (@BrandId,@PriceListId,@ProductId,@PricingTypeId,0,@CustomModifier)

  end

  --Windows Server 2019 64bit
  set @ProductCode = 'VDSOSW2_22D' 
  set @CustomModifier = 'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.MinCoreWinServerLicenseModifier'
  select @ProductId = ProductId from COMM_Products where productCode=@ProductCode
  if not exists(select 1 from COMM_PriceModifierRules where ProductID = @ProductId and CustomModifier = @CustomModifier)
  begin

	insert into COMM_PriceModifierRules(BrandId,PriceListID,ProductID,PricingTypeID,Price,CustomModifier)
	values (@BrandId,@PriceListId,@ProductId,@PricingTypeId,0,@CustomModifier)

  end



  --SQL Server 2016 Web 
  set @ProductCode = 'VDSDB1_22D' 
  set @CustomModifier = 'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.MinCoreSqlServerModifier'
  select @ProductId = ProductId from COMM_Products where productCode=@ProductCode
  if not exists(select 1 from COMM_PriceModifierRules where ProductID = @ProductId and CustomModifier = @CustomModifier)
  begin

	insert into COMM_PriceModifierRules(BrandId,PriceListID,ProductID,PricingTypeID,Price,CustomModifier)
	values (@BrandId,@PriceListId,@ProductId,@PricingTypeId,0,@CustomModifier)

  end

  --SQL Server 2016 Standard
  set @ProductCode = 'VDSDB2_22D' 
  set @CustomModifier = 'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.MinCoreSqlServerModifier'
  select @ProductId = ProductId from COMM_Products where productCode=@ProductCode
  if not exists(select 1 from COMM_PriceModifierRules where ProductID = @ProductId and CustomModifier = @CustomModifier)
  begin

	insert into COMM_PriceModifierRules(BrandId,PriceListID,ProductID,PricingTypeID,Price,CustomModifier)
	values (@BrandId,@PriceListId,@ProductId,@PricingTypeId,0,@CustomModifier)

  end