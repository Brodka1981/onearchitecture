use [ArubaCommSys]
BEGIN TRAN

	if not exists(
			select ProductId from COMM_ProductBrandOrderIndex where BrandId=2 and ProductId in (
				select ProductId from comm_products where productcode ='BASIC1_3_15B' union
				select ProductId from comm_products where productcode ='BASIC2_3_15B' union
				select ProductId from comm_products where productcode ='STD2_5_15A' union
				select ProductId from comm_products where productcode ='STD3_5_15A' union
				select ProductId from comm_products where productcode ='PRO1_7_15C' union
				select ProductId from comm_products where productcode ='PRO3_7_15A' union
				select ProductId from comm_products where productcode ='PRO4_7_15A' union
				select ProductId from comm_products where productcode ='PRO_STORAGE2_7_15C' union
				select ProductId from comm_products where productcode ='PRO_STORAGE3_7_15C' union
				select ProductId from comm_products where productcode ='HOUSING'
				)
	) 
	begin

		insert into COMM_ProductBrandOrderIndex(ProductId,BrandId,[Index])
		select ProductId,2,1 from comm_products where productcode ='BASIC1_3_15B' union
		select ProductId,2,2 from comm_products where productcode ='BASIC2_3_15B' union
		select ProductId,2,3 from comm_products where productcode ='STD2_5_15A' union
		select ProductId,2,4 from comm_products where productcode ='STD3_5_15A' union
		select ProductId,2,5 from comm_products where productcode ='PRO1_7_15C' union
		select ProductId,2,6 from comm_products where productcode ='PRO3_7_15A' union
		select ProductId,2,7 from comm_products where productcode ='PRO4_7_15A' union
		select ProductId,2,8 from comm_products where productcode ='PRO_STORAGE2_7_15C' union
		select ProductId,2,9 from comm_products where productcode ='PRO_STORAGE3_7_15C' union
		select ProductId,2,10 from comm_products where productcode ='HOUSING'
		
	end	

COMMIT TRAN