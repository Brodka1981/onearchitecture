use [ArubaCommSys]
BEGIN TRAN


	Declare @ProductId as integer
	Declare @ParentProductId as integer
	Declare @PriceListIdActual as integer
	Declare @Price as integer
	select @PriceListIdActual = PriceListId from COMM_PriceLists where PriceListCode='Default2015_C'
	
	------------------------------------------------------------------------------------------------------------
	
	---- CP31_15A a 75 per i nuovi server
	select @ProductId=ProductId from COMM_Products where productCode='CP31_15A'
	set @Price=75

	if (@ProductId>0  and @PriceListIdActual>0)
	begin 
		--PRO1_7_15C
		select @ParentProductId=ProductId from COMM_Products where productCode='PRO1_7_15C'
		if @ParentProductId>0 
		begin 
			if NOT exists(select * from [COMM_PriceModifierRules] where [BrandID]=2 and [PriceListID]= @PriceListIdActual and [ProductID]= @ProductId and [ParentProductID]=@ParentProductId and [PricingTypeID]=2)
			begin
			INSERT INTO [COMM_PriceModifierRules]
					   ([BrandID],	[CustomerID],	[PriceListID],	[ProductID],	[CategoryID],	[ParentProductID],	[ParentCategoryID],	[ProvisioningParameterName],[ProvisioningParameterValueExpression],	[PricingTypeID],[DiscountRate],	[Price],[CustomModifier])
			VALUES      (2,			NULL,    @PriceListIdActual,	 @ProductId,		NULL,    @ParentProductId,                    NULL,			       NULL,                                  NULL,	              2,          NULL,       @Price,           NULL )
			end
		end

		--PRO_STORAGE2_7_15C
		select @ParentProductId=ProductId from COMM_Products where productCode='PRO_STORAGE2_7_15C'
		if @ParentProductId>0 
		begin 
			if NOT exists(select * from [COMM_PriceModifierRules] where [BrandID]=2 and [PriceListID]= @PriceListIdActual and [ProductID]= @ProductId and [ParentProductID]=@ParentProductId and [PricingTypeID]=2)
			begin
			INSERT INTO [COMM_PriceModifierRules]
					   ([BrandID],	[CustomerID],	[PriceListID],	[ProductID],	[CategoryID],	[ParentProductID],	[ParentCategoryID],	[ProvisioningParameterName],[ProvisioningParameterValueExpression],	[PricingTypeID],[DiscountRate],	[Price],[CustomModifier])
			VALUES      (2,			NULL,    @PriceListIdActual,	 @ProductId,		NULL,    @ParentProductId,                    NULL,			       NULL,                                  NULL,	              2,          NULL,       @Price,           NULL )
			end
		end

		--PRO_STORAGE3_7_15C
		select @ParentProductId=ProductId from COMM_Products where productCode='PRO_STORAGE3_7_15C'
		if @ParentProductId>0 
		begin 
			if NOT exists(select * from [COMM_PriceModifierRules] where [BrandID]=2 and [PriceListID]= @PriceListIdActual and [ProductID]= @ProductId and [ParentProductID]=@ParentProductId and [PricingTypeID]=2)
			begin
			INSERT INTO [COMM_PriceModifierRules]
					   ([BrandID],	[CustomerID],	[PriceListID],	[ProductID],	[CategoryID],	[ParentProductID],	[ParentCategoryID],	[ProvisioningParameterName],[ProvisioningParameterValueExpression],	[PricingTypeID],[DiscountRate],	[Price],[CustomModifier])
			VALUES      (2,			NULL,    @PriceListIdActual,	 @ProductId,		NULL,    @ParentProductId,                    NULL,			       NULL,                                  NULL,	              2,          NULL,       @Price,           NULL )
			end
		end

	end


	------------------------------------------------------------------------------------------------------------

	----CO6_15A a 0 per gli storage
	select @ProductId=ProductId from COMM_Products where productCode='CO6_15A'
	set @Price=0

	if (@ProductId>0  and @PriceListIdActual>0)
	begin 
		--PRO_STORAGE2_7_15C
		select @ParentProductId=ProductId from COMM_Products where productCode='PRO_STORAGE2_7_15C'
		if @ParentProductId>0 
		begin 
			if NOT exists(select * from [COMM_PriceModifierRules] where [BrandID]=2 and [PriceListID]= @PriceListIdActual and [ProductID]= @ProductId and [ParentProductID]=@ParentProductId and [PricingTypeID]=2)
			begin
			INSERT INTO [COMM_PriceModifierRules]
					   ([BrandID],	[CustomerID],	[PriceListID],	[ProductID],	[CategoryID],	[ParentProductID],	[ParentCategoryID],	[ProvisioningParameterName],[ProvisioningParameterValueExpression],	[PricingTypeID],[DiscountRate],	[Price],[CustomModifier])
			VALUES      (2,			NULL,    @PriceListIdActual,	 @ProductId,		NULL,    @ParentProductId,                    NULL,			       NULL,                                  NULL,	              2,          NULL,       @Price,           NULL )
			end
		end

		--PRO_STORAGE3_7_15C
		select @ParentProductId=ProductId from COMM_Products where productCode='PRO_STORAGE3_7_15C'
		if @ParentProductId>0 
		begin 
			if NOT exists(select * from [COMM_PriceModifierRules] where [BrandID]=2 and [PriceListID]= @PriceListIdActual and [ProductID]= @ProductId and [ParentProductID]=@ParentProductId and [PricingTypeID]=2)
			begin
			INSERT INTO [COMM_PriceModifierRules]
					   ([BrandID],	[CustomerID],	[PriceListID],	[ProductID],	[CategoryID],	[ParentProductID],	[ParentCategoryID],	[ProvisioningParameterName],[ProvisioningParameterValueExpression],	[PricingTypeID],[DiscountRate],	[Price],[CustomModifier])
			VALUES      (2,			NULL,    @PriceListIdActual,	 @ProductId,		NULL,    @ParentProductId,                    NULL,			       NULL,                                  NULL,	              2,          NULL,       @Price,           NULL )
			end
		end
		
	end




	------------------------------------------------------------------------------------------------------------
	--Metto a 144 il prezzo di MR8_15A per tutti 1.7 2.7  e 3.7 , invece di 135
	
	select @ProductId=ProductId from COMM_Products where productCode='MR8_15A'
	set @Price=144

	if (@ProductId>0  and @PriceListIdActual>0)
	begin 
		--PRO1_7_15C
		select @ParentProductId=ProductId from COMM_Products where productCode='PRO1_7_15C'
		if @ParentProductId>0 
		begin 
			if NOT exists(select * from [COMM_PriceModifierRules] where [BrandID]=2 and [PriceListID]= @PriceListIdActual and [ProductID]= @ProductId and [ParentProductID]=@ParentProductId and [PricingTypeID]=2)
			begin
			INSERT INTO [COMM_PriceModifierRules]
					   ([BrandID],	[CustomerID],	[PriceListID],	[ProductID],	[CategoryID],	[ParentProductID],	[ParentCategoryID],	[ProvisioningParameterName],[ProvisioningParameterValueExpression],	[PricingTypeID],[DiscountRate],	[Price],[CustomModifier])
			VALUES      (2,			NULL,    @PriceListIdActual,	 @ProductId,		NULL,    @ParentProductId,                    NULL,			       NULL,                                  NULL,	              2,          NULL,       @Price,           NULL )
			end
		end

		--PRO_STORAGE2_7_15C
		select @ParentProductId=ProductId from COMM_Products where productCode='PRO_STORAGE2_7_15C'
		if @ParentProductId>0 
		begin 
			if NOT exists(select * from [COMM_PriceModifierRules] where [BrandID]=2 and [PriceListID]= @PriceListIdActual and [ProductID]= @ProductId and [ParentProductID]=@ParentProductId and [PricingTypeID]=2)
			begin
			INSERT INTO [COMM_PriceModifierRules]
					   ([BrandID],	[CustomerID],	[PriceListID],	[ProductID],	[CategoryID],	[ParentProductID],	[ParentCategoryID],	[ProvisioningParameterName],[ProvisioningParameterValueExpression],	[PricingTypeID],[DiscountRate],	[Price],[CustomModifier])
			VALUES      (2,			NULL,    @PriceListIdActual,	 @ProductId,		NULL,    @ParentProductId,                    NULL,			       NULL,                                  NULL,	              2,          NULL,       @Price,           NULL )
			end
		end

		--PRO_STORAGE3_7_15C
		select @ParentProductId=ProductId from COMM_Products where productCode='PRO_STORAGE3_7_15C'
		if @ParentProductId>0 
		begin 
			if NOT exists(select * from [COMM_PriceModifierRules] where [BrandID]=2 and [PriceListID]= @PriceListIdActual and [ProductID]= @ProductId and [ParentProductID]=@ParentProductId and [PricingTypeID]=2)
			begin
			INSERT INTO [COMM_PriceModifierRules]
					   ([BrandID],	[CustomerID],	[PriceListID],	[ProductID],	[CategoryID],	[ParentProductID],	[ParentCategoryID],	[ProvisioningParameterName],[ProvisioningParameterValueExpression],	[PricingTypeID],[DiscountRate],	[Price],[CustomModifier])
			VALUES      (2,			NULL,    @PriceListIdActual,	 @ProductId,		NULL,    @ParentProductId,                    NULL,			       NULL,                                  NULL,	              2,          NULL,       @Price,           NULL )
			end
		end

	end


	--------------------------------------------------------------------------------------------------------------
	--Metto a 221 il prezzo di MR10_15A per tutti  2.7  e 3.7 pro, invece di 212
	select @ProductId=ProductId from COMM_Products where productCode='MR10_15A'
	set @Price=221

	if (@ProductId>0  and @PriceListIdActual>0)
	begin 
		--PRO_STORAGE2_7_15C
		select @ParentProductId=ProductId from COMM_Products where productCode='PRO_STORAGE2_7_15C'
		if @ParentProductId>0 
		begin 
			if NOT exists(select * from [COMM_PriceModifierRules] where [BrandID]=2 and [PriceListID]= @PriceListIdActual and [ProductID]= @ProductId and [ParentProductID]=@ParentProductId and [PricingTypeID]=2)
			begin
			INSERT INTO [COMM_PriceModifierRules]
					   ([BrandID],	[CustomerID],	[PriceListID],	[ProductID],	[CategoryID],	[ParentProductID],	[ParentCategoryID],	[ProvisioningParameterName],[ProvisioningParameterValueExpression],	[PricingTypeID],[DiscountRate],	[Price],[CustomModifier])
			VALUES      (2,			NULL,    @PriceListIdActual,	 @ProductId,		NULL,    @ParentProductId,                    NULL,			       NULL,                                  NULL,	              2,          NULL,       @Price,           NULL )
			end
		end

		--PRO_STORAGE3_7_15C
		select @ParentProductId=ProductId from COMM_Products where productCode='PRO_STORAGE3_7_15C'
		if @ParentProductId>0 
		begin 
			if NOT exists(select * from [COMM_PriceModifierRules] where [BrandID]=2 and [PriceListID]= @PriceListIdActual and [ProductID]= @ProductId and [ParentProductID]=@ParentProductId and [PricingTypeID]=2)
			begin
			INSERT INTO [COMM_PriceModifierRules]
					   ([BrandID],	[CustomerID],	[PriceListID],	[ProductID],	[CategoryID],	[ParentProductID],	[ParentCategoryID],	[ProvisioningParameterName],[ProvisioningParameterValueExpression],	[PricingTypeID],[DiscountRate],	[Price],[CustomModifier])
			VALUES      (2,			NULL,    @PriceListIdActual,	 @ProductId,		NULL,    @ParentProductId,                    NULL,			       NULL,                                  NULL,	              2,          NULL,       @Price,           NULL )
			end
		end
		
	end



COMMIT TRAN