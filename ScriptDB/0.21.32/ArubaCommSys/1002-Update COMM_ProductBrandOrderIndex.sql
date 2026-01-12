use [ArubaCommSys]
BEGIN TRAN

	if not exists(
			select ProductId from COMM_ProductBrandOrderIndex where BrandId=2 and ProductId in (
				select ProductId from comm_products where productcode ='STD1_5_16B' 
				)
	) 
	begin

		insert into COMM_ProductBrandOrderIndex(ProductId,BrandId,[Index])
		select ProductId,2,1 from comm_products where productcode ='STD1_5_16B' 
		
	end	

COMMIT TRAN