use [ArubaCommSys]
BEGIN TRAN

	if not exists(
			select ProductId from COMM_ProductBrandOrderIndex where BrandId=2 and ProductId in (
				select ProductId from comm_products where productcode ='BASIC1_4_16A' union
				select ProductId from comm_products where productcode ='BASIC2_4_16A'
				)
	) 
	begin

		insert into COMM_ProductBrandOrderIndex(ProductId,BrandId,[Index])
		select ProductId,2,1 from comm_products where productcode ='BASIC1_4_16A' union
		select ProductId,2,2 from comm_products where productcode ='BASIC2_4_16A' 
		
	end	

COMMIT TRAN