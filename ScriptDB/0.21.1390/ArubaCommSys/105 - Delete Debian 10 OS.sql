  use ArubaCommSys
  
  begin transaction 
  
  declare @ProductCode varchar(50) = 'VDSOS4_22D'
  declare @ProductId int = NULL

  select @ProductId = ProductId from COMM_Products where ProductCode= @ProductCode

  if @ProductId is not null
  begin
  
	  if exists(select 1 from COMM_CatalogRules where ProductAID = @ProductId)
	  begin
		delete from COMM_CatalogRules where ProductAId = @ProductId
	  end

	  if exists(select 1 from COMM_ProductTechnorailSingleMappings where ProductId = @ProductId)
	  begin
		delete from COMM_ProductTechnorailSingleMappings where ProductId = @ProductId
	  end

	  if exists(select 1 from COMM_PriceListElements where Productid = @ProductId)
	  begin
		delete from COMM_PriceListElements where Productid = @ProductId
	  end

	  delete from COMM_Products where ProductId = @ProductId
  end

  commit