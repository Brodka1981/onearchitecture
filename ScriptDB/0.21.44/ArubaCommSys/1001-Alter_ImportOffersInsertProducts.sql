USE [ArubaCommSys]
GO



IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ImportOffersInsertProducts')
	DROP PROCEDURE [dbo].[ImportOffersInsertProducts]
GO

CREATE PROCEDURE [dbo].[ImportOffersInsertProducts]
	@ServerId INT,
	@StatusId INT,
	@ProductNameServer VARCHAR(100),
	@ProductNameHw VARCHAR(100),
	@ProductNameRam VARCHAR(100),
	@ProductNameCpu VARCHAR(100),
	@ProductNameHdd VARCHAR(100),
	@ProductNameRaid VARCHAR(100),
	@ProductNamePow VARCHAR(100),
	@PriceActivation DECIMAL(18,2),
	@PriceMonthly DECIMAL(18,2),
	@CoreCount INT,
	@SocketCount INT,
	@ValidityDateEnd DATETIME,
	@OrderIndex INT
AS
BEGIN
	
	DECLARE @ArubaBrandId INT
	DECLARE @ArubaPriceListId INT
	SELECT @ArubaBrandId = BrandId FROM dbo.COMM_Brands WHERE BrandCode = 'Aruba' AND OwnerSubjectID = 1	

	--Take last PriceList
	select top 1 @ArubaPriceListId = PriceListID
	  from COMM_PriceLists
	 where ProductCategoryID = (select ProductCategoryID
								  from COMM_ProductCategories
								 where ProductCategoryCode = 'DED-SRV' )
     order by ValidityBeginUtc desc

	DECLARE @OfferteCategoryId INT
	SELECT @OfferteCategoryId = ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'OFFERTE' AND SellerSubjectID = 1
	
	DECLARE @BaseConfigurationId INT

	DECLARE @ServerProductId INT
	SELECT @ServerProductId = ProductID FROM COMM_Products WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-SRV') AND SellerSubjectID = 1
	IF @ServerProductId IS NULL
	BEGIN
		-- Import products
		INSERT INTO dbo.COMM_Products (ProductCode, Name, VatRateID, SellerSubjectID, ProductCategoryID, DisplayName)
		VALUES (('OF-' + CAST(@ServerId AS VARCHAR) + '-SRV'), @ProductNameHw, 1, 1, @OfferteCategoryId, SUBSTRING(@ProductNameHw, 1, 64))
		SET @ServerProductId = SCOPE_IDENTITY()

		DECLARE @HwProductId INT
		INSERT INTO dbo.COMM_Products (ProductCode, Name, VatRateID, SellerSubjectID, ProductCategoryID, DisplayName)
		VALUES (('OF-' + CAST(@ServerId AS VARCHAR) + '-HW'), @ProductNameHw, 1, 1, (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'HWNV' AND SellerSubjectID = 1), SUBSTRING(@ProductNameHw, 1, 64))
		SET @HwProductId = SCOPE_IDENTITY()

		DECLARE @RamProductId INT
		INSERT INTO dbo.COMM_Products (ProductCode, Name, VatRateID, SellerSubjectID, ProductCategoryID, DisplayName)
		VALUES (('OF-' + CAST(@ServerId AS VARCHAR) + '-RAM'), @ProductNameRam, 1, 1, (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'RAMNV' AND SellerSubjectID = 1), SUBSTRING(@ProductNameRam, 1, 64))
		SET @RamProductId = SCOPE_IDENTITY()

		DECLARE @CpuProductId INT
		INSERT INTO dbo.COMM_Products (ProductCode, Name, VatRateID, SellerSubjectID, ProductCategoryID, DisplayName)
		VALUES (('OF-' + CAST(@ServerId AS VARCHAR) + '-CPU'), @ProductNameCpu, 1, 1, (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'CPUNV' AND SellerSubjectID = 1), SUBSTRING(@ProductNameCpu, 1, 64))
		SET @CpuProductId = SCOPE_IDENTITY()

		DECLARE @HddProductId INT
		INSERT INTO dbo.COMM_Products (ProductCode, Name, VatRateID, SellerSubjectID, ProductCategoryID, DisplayName)
		VALUES (('OF-' + CAST(@ServerId AS VARCHAR) + '-HDD'), @ProductNameHdd, 1, 1, (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'HDDNV' AND SellerSubjectID = 1), SUBSTRING(@ProductNameHdd, 1, 64))
		SET @HddProductId = SCOPE_IDENTITY()

		DECLARE @RaidProductId INT
		INSERT INTO dbo.COMM_Products (ProductCode, Name, VatRateID, SellerSubjectID, ProductCategoryID, DisplayName)
		VALUES (('OF-' + CAST(@ServerId AS VARCHAR) + '-RAID'), @ProductNameRaid, 1, 1, (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'RAIDNV' AND SellerSubjectID = 1), SUBSTRING(@ProductNameRaid, 1, 64))
		SET @RaidProductId = SCOPE_IDENTITY()

		DECLARE @PowProductId INT
		INSERT INTO dbo.COMM_Products (ProductCode, Name, VatRateID, SellerSubjectID, ProductCategoryID, DisplayName)
		VALUES (('OF-' + CAST(@ServerId AS VARCHAR) + '-POW'), @ProductNamePow, 1, 1, (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'POWNV' AND SellerSubjectID = 1), SUBSTRING(@ProductNamePow, 1, 64))
		SET @PowProductId = SCOPE_IDENTITY()

		-- Import base configurations		
		INSERT INTO dbo.COMM_BaseConfigurations (BrandID, CategoryID, Name, DisplayName, MainProductCode)
		VALUES (@ArubaBrandId, @OfferteCategoryId, @ProductNameServer, @ProductNameServer, ('OF-' + CAST(@ServerId AS VARCHAR) + '-SRV'))
		SET @BaseConfigurationId = SCOPE_IDENTITY()

		INSERT INTO dbo.COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
		VALUES (@BaseConfigurationId, @HwProductId, 1)

		INSERT INTO dbo.COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
		VALUES (@BaseConfigurationId, @RamProductId, 1)

		INSERT INTO dbo.COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
		VALUES (@BaseConfigurationId, @CpuProductId, (SELECT dbo.GetQuantityFromProductName(@ProductNameCpu)))

		INSERT INTO dbo.COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
		VALUES (@BaseConfigurationId, @HddProductId, (SELECT dbo.GetQuantityFromProductName(@ProductNameHdd)))

		INSERT INTO dbo.COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
		VALUES (@BaseConfigurationId, @RaidProductId, 1)

		INSERT INTO dbo.COMM_BaseConfigurationsProducts (BaseConfigurationID, ProductID, Quantity)
		VALUES (@BaseConfigurationId, @PowProductId, 1)
		
	END
	ELSE
	BEGIN
		-- Update server product
		UPDATE dbo.COMM_Products
		SET Name = @ProductNameHw, DisplayName = SUBSTRING(@ProductNameHw, 1, 64)
		WHERE ProductID = @ServerProductId		

		UPDATE dbo.COMM_Products
		SET Name = @ProductNameHw, DisplayName = SUBSTRING(@ProductNameHw, 1, 64)
		WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-HW') AND SellerSubjectID = 1

		UPDATE dbo.COMM_Products
		SET Name = @ProductNameRam, DisplayName = SUBSTRING(@ProductNameRam, 1, 64)
		WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-RAM') AND SellerSubjectID = 1

		UPDATE dbo.COMM_Products
		SET Name = @ProductNameCpu, DisplayName = SUBSTRING(@ProductNameCpu, 1, 64)
		WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-CPU') AND SellerSubjectID = 1

		UPDATE dbo.COMM_Products
		SET Name = @ProductNameHdd, DisplayName = SUBSTRING(@ProductNameHdd, 1, 64)
		WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-HDD') AND SellerSubjectID = 1

		UPDATE dbo.COMM_Products
		SET Name = @ProductNameRaid, DisplayName = SUBSTRING(@ProductNameRaid, 1, 64)
		WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-RAID') AND SellerSubjectID = 1

		UPDATE dbo.COMM_Products
		SET Name = @ProductNamePow, DisplayName = SUBSTRING(@ProductNamePow, 1, 64)
		WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-POW') AND SellerSubjectID = 1

		--Update base configuration		
		select @BaseConfigurationId = BaseConfigurationId
		  from COMM_BaseConfigurations
		 where MainProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-SRV')
		   and BrandId = @ArubaBrandId

		SELECT @CpuProductId = ProductID FROM COMM_Products WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-CPU') AND SellerSubjectID = 1
		update COMM_BaseConfigurationsProducts 
		   set Quantity = (SELECT dbo.GetQuantityFromProductName(@ProductNameCpu))
		 where BaseConfigurationID = @BaseConfigurationId
		   and ProductID = @CpuProductId

		SELECT @HddProductId = ProductID FROM COMM_Products WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-HDD') AND SellerSubjectID = 1
		update COMM_BaseConfigurationsProducts 
		   set Quantity = (SELECT dbo.GetQuantityFromProductName(@ProductNameHdd))
		 where BaseConfigurationID = @BaseConfigurationId
		   and ProductID = @HddProductId

	END
	
	--Set order index of products
	if exists (SELECT * FROM COMM_ProductBrandOrderIndex where BrandID=@ArubaBrandId and ProductID=@ServerProductId )
	begin
		update COMM_ProductBrandOrderIndex
		   set [Index] = @OrderIndex
		 where [BrandID] = @ArubaBrandId 
		   and [ProductID] = @ServerProductId
	end			
	else
	begin
		INSERT INTO COMM_ProductBrandOrderIndex ([BrandID], [ProductID], [Index])
		VALUES (@ArubaBrandId, @ServerProductId, @OrderIndex)				
	end;

	-- Set offer in PriceList
	IF @StatusId = 2
	BEGIN
		if exists (select * from COMM_PriceListElements WHERE PriceListID = @ArubaPriceListId AND ProductID = @ServerProductId AND PricingTypeID = 1)			
		begin
			UPDATE dbo.COMM_PriceListElements
			SET Price = @PriceActivation, ValidityEndUtc = @ValidityDateEnd, ModifyOnUtc = GETUTCDATE(), ModifiedBy = 'import offers'
			WHERE PriceListID = @ArubaPriceListId AND ProductID = @ServerProductId AND PricingTypeID = 1
		end			
		else
		begin
			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, @PriceActivation, 12, 1, 15, 1, @ServerProductId, 1, GETUTCDATE(), @ValidityDateEnd, 'import offers', GETUTCDATE())				
		end;

		if exists (select * from COMM_PriceListElements WHERE PriceListID = @ArubaPriceListId AND ProductID = @ServerProductId AND PricingTypeID = 2)			
		begin
			UPDATE dbo.COMM_PriceListElements
			SET Price = @PriceMonthly, ValidityEndUtc = @ValidityDateEnd, ModifyOnUtc = GETUTCDATE(), ModifiedBy = 'import offers'
			WHERE PriceListID = @ArubaPriceListId AND ProductID = @ServerProductId AND PricingTypeID = 2
		end
		else
		begin
			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, @PriceMonthly, 12, 1, 15, 2, @ServerProductId, 1, GETUTCDATE(), @ValidityDateEnd, 'import offers', GETUTCDATE())
		end;
		
		if exists (select * from COMM_PriceListElements WHERE PriceListID = @ArubaPriceListId AND ProductID = @ServerProductId AND PricingTypeID = 3)			
		begin
			UPDATE dbo.COMM_PriceListElements
			SET Price = @PriceMonthly, ValidityEndUtc = '2100-12-31', ModifyOnUtc = GETUTCDATE(), ModifiedBy = 'import offers'
			WHERE PriceListID = @ArubaPriceListId AND ProductID = @ServerProductId AND PricingTypeID = 3
		end
		else
		begin
			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, @PriceMonthly, 12, 1, 15, 3, @ServerProductId, 1, GETUTCDATE(), '2100-12-31', 'import offers', GETUTCDATE())
		end;

		if exists (select * from COMM_PriceListElements WHERE PriceListID = @ArubaPriceListId AND ProductID IN (SELECT ProductID FROM dbo.COMM_Products WHERE SellerSubjectID = 1 AND ProductCode IN (('OF-' + CAST(@ServerId AS VARCHAR) + '-HW'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-RAM'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-CPU'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-HDD'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-RAID'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-POW'))) AND PricingTypeID = 1)			
		begin
			UPDATE dbo.COMM_PriceListElements
			SET Price = 0, ValidityEndUtc = @ValidityDateEnd, ModifyOnUtc = GETUTCDATE(), ModifiedBy = 'import offers'
			WHERE PriceListID = @ArubaPriceListId AND ProductID IN (SELECT ProductID FROM dbo.COMM_Products WHERE SellerSubjectID = 1 AND ProductCode IN (('OF-' + CAST(@ServerId AS VARCHAR) + '-HW'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-RAM'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-CPU'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-HDD'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-RAID'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-POW'))) AND PricingTypeID = 1
		end			
		else
		begin
			SELECT @HwProductId = ProductID FROM COMM_Products WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-HW') AND SellerSubjectID = 1
			SELECT @RamProductId = ProductID FROM COMM_Products WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-RAM') AND SellerSubjectID = 1
			SELECT @CpuProductId = ProductID FROM COMM_Products WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-CPU') AND SellerSubjectID = 1
			SELECT @HddProductId = ProductID FROM COMM_Products WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-HDD') AND SellerSubjectID = 1
			SELECT @RaidProductId = ProductID FROM COMM_Products WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-RAID') AND SellerSubjectID = 1
			SELECT @PowProductId = ProductID FROM COMM_Products WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-POW') AND SellerSubjectID = 1

			-- Import price list elements for accessories
			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, 0, 12, 1, 15, 1, @HwProductId, 1, GETUTCDATE(), @ValidityDateEnd, 'import offers', GETUTCDATE())

			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, 0, 12, 1, 15, 1, @RamProductId, 1, GETUTCDATE(), @ValidityDateEnd, 'import offers', GETUTCDATE())

			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, 0, 12, 1, 15, 1, @CpuProductId, 1, GETUTCDATE(), @ValidityDateEnd, 'import offers', GETUTCDATE())

			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, 0, 12, 1, 15, 1, @HddProductId, 1, GETUTCDATE(), @ValidityDateEnd, 'import offers', GETUTCDATE())

			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, 0, 12, 1, 15, 1, @RaidProductId, 1, GETUTCDATE(), @ValidityDateEnd, 'import offers', GETUTCDATE())

			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, 0, 12, 1, 15, 1, @PowProductId, 1, GETUTCDATE(), @ValidityDateEnd, 'import offers', GETUTCDATE())
		end;
							
	END
	IF @StatusId = 3
	BEGIN
		if exists(select * from COMM_PriceListElements WHERE PriceListID = @ArubaPriceListId AND ProductID = @ServerProductId AND PricingTypeID = 1)
		begin
			UPDATE dbo.COMM_PriceListElements
			SET Price = @PriceActivation, ValidityEndUtc = DATEADD(d,-1,GETUTCDATE()), ModifyOnUtc = GETUTCDATE(), ModifiedBy = 'import offers'
			WHERE PriceListID = @ArubaPriceListId AND ProductID = @ServerProductId AND PricingTypeID = 1
		end
		else
		begin
			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, @PriceActivation, 12, 1, 15, 1, @ServerProductId, 1, DATEADD(d,-2,GETUTCDATE()), DATEADD(d,-1,GETUTCDATE()), 'import offers', GETUTCDATE())
		end;				
		
		if exists(select * from COMM_PriceListElements WHERE PriceListID = @ArubaPriceListId AND ProductID = @ServerProductId AND PricingTypeID = 2)
		begin
			UPDATE dbo.COMM_PriceListElements
			SET Price = @PriceMonthly, ValidityEndUtc = DATEADD(d,-1,GETUTCDATE()), ModifyOnUtc = GETUTCDATE(), ModifiedBy = 'import offers'
			WHERE PriceListID = @ArubaPriceListId AND ProductID = @ServerProductId AND PricingTypeID = 2
		end
		else
		begin
			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, @PriceMonthly, 12, 1, 15, 2, @ServerProductId, 1, DATEADD(d,-2,GETUTCDATE()), DATEADD(d,-1,GETUTCDATE()), 'import offers', GETUTCDATE())
		end;
		
		if exists(select * from COMM_PriceListElements WHERE PriceListID = @ArubaPriceListId AND ProductID = @ServerProductId AND PricingTypeID = 3)
		begin
			UPDATE dbo.COMM_PriceListElements
			SET Price = @PriceMonthly, ValidityEndUtc = '2100-12-31', ModifyOnUtc = GETUTCDATE(), ModifiedBy = 'import offers'
			WHERE PriceListID = @ArubaPriceListId AND ProductID = @ServerProductId AND PricingTypeID = 3
		end
		else
		begin
			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, @PriceMonthly, 12, 1, 15, 3, @ServerProductId, 1, DATEADD(d,-2,GETUTCDATE()), '2100-12-31', 'import offers', GETUTCDATE())
		end;

		if exists(select * from COMM_PriceListElements WHERE PriceListID = @ArubaPriceListId AND ProductID IN (SELECT ProductID FROM dbo.COMM_Products WHERE SellerSubjectID = 1 AND ProductCode IN (('OF-' + CAST(@ServerId AS VARCHAR) + '-HW'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-RAM'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-CPU'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-HDD'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-RAID'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-POW'))) AND PricingTypeID = 1)
		begin
			UPDATE dbo.COMM_PriceListElements
			SET Price = 0, ValidityEndUtc = DATEADD(d,-1,GETUTCDATE()), ModifyOnUtc = GETUTCDATE(), ModifiedBy = 'import offers'
			WHERE PriceListID = @ArubaPriceListId AND ProductID IN (SELECT ProductID FROM dbo.COMM_Products WHERE SellerSubjectID = 1 AND ProductCode IN (('OF-' + CAST(@ServerId AS VARCHAR) + '-HW'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-RAM'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-CPU'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-HDD'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-RAID'), ('OF-' + CAST(@ServerId AS VARCHAR) + '-POW'))) AND PricingTypeID = 1
		end
		else
		begin
			SELECT @HwProductId = ProductID FROM COMM_Products WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-HW') AND SellerSubjectID = 1
			SELECT @RamProductId = ProductID FROM COMM_Products WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-RAM') AND SellerSubjectID = 1
			SELECT @CpuProductId = ProductID FROM COMM_Products WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-CPU') AND SellerSubjectID = 1
			SELECT @HddProductId = ProductID FROM COMM_Products WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-HDD') AND SellerSubjectID = 1
			SELECT @RaidProductId = ProductID FROM COMM_Products WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-RAID') AND SellerSubjectID = 1
			SELECT @PowProductId = ProductID FROM COMM_Products WHERE ProductCode = ('OF-' + CAST(@ServerId AS VARCHAR) + '-POW') AND SellerSubjectID = 1

			-- Import price list elements for accessories
			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, 0, 12, 1, 15, 1, @HwProductId, 1, DATEADD(d,-2,GETUTCDATE()), DATEADD(d,-1,GETUTCDATE()), 'import offers', GETUTCDATE())

			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, 0, 12, 1, 15, 1, @RamProductId, 1, DATEADD(d,-2,GETUTCDATE()), DATEADD(d,-1,GETUTCDATE()), 'import offers', GETUTCDATE())

			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, 0, 12, 1, 15, 1, @CpuProductId, 1, DATEADD(d,-2,GETUTCDATE()), DATEADD(d,-1,GETUTCDATE()), 'import offers', GETUTCDATE())

			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, 0, 12, 1, 15, 1, @HddProductId, 1, DATEADD(d,-2,GETUTCDATE()), DATEADD(d,-1,GETUTCDATE()), 'import offers', GETUTCDATE())

			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, 0, 12, 1, 15, 1, @RaidProductId, 1, DATEADD(d,-2,GETUTCDATE()), DATEADD(d,-1,GETUTCDATE()), 'import offers', GETUTCDATE())

			INSERT INTO dbo.COMM_PriceListElements (PriceListID, Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, ValidityBeginUtc, ValidityEndUtc, CreatedBy, CreatedOnUtc)
			VALUES (@ArubaPriceListId, 0, 12, 1, 15, 1, @PowProductId, 1, DATEADD(d,-2,GETUTCDATE()), DATEADD(d,-1,GETUTCDATE()), 'import offers', GETUTCDATE())					
		end;
						
	END
	

	-- Import root catalog rule
	IF (@ServerProductId IS NOT NULL AND NOT EXISTS(SELECT * FROM dbo.COMM_CatalogRules WHERE ProductAID = @ServerProductId AND CatalogRuleTypeID = 1 AND BrandID = @ArubaBrandId))
		INSERT INTO dbo.COMM_CatalogRules (ProductAID, CatalogRuleTypeID, BrandID)
		VALUES (@ServerProductId, 1, @ArubaBrandId)

	-- Import single mapping
	IF (@ServerProductId IS NOT NULL AND NOT EXISTS(SELECT * FROM dbo.COMM_ProductTechnorailSingleMappings WHERE MappingTypeID = 2 AND ProductID = @ServerProductId))
		INSERT INTO dbo.COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID)
		VALUES (2, @ServerProductId, 6)

	-- Import product features
	IF (@ServerProductId IS NOT NULL AND NOT EXISTS(SELECT * FROM dbo.COMM_ProductFeatures WHERE ProductID = @ServerProductId AND ProductFeatureCode = 'NUM_CORE'))
	BEGIN
		INSERT INTO dbo.COMM_ProductFeatures (ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
		VALUES (@ServerProductId, 'NUM_CORE', 'NUMERO CORE (Per calcolo licenze)', @CoreCount, 10)
	END
	ELSE
	BEGIN
		UPDATE dbo.COMM_ProductFeatures
		SET Value = @CoreCount
		WHERE ProductID = @ServerProductId
		AND ProductFeatureCode = 'NUM_CORE'			
	END


	IF (@ServerProductId IS NOT NULL AND NOT EXISTS(SELECT * FROM dbo.COMM_ProductFeatures WHERE ProductID = @ServerProductId AND ProductFeatureCode = 'NUM_SOCKET'))
	BEGIN
		INSERT INTO dbo.COMM_ProductFeatures (ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
		VALUES (@ServerProductId, 'NUM_SOCKET', 'NUMERO SOCKET (Per calcolo licenze)', @SocketCount, 10)
	END 
	ELSE
	BEGIN
		UPDATE dbo.COMM_ProductFeatures
		SET Value = @SocketCount
		WHERE ProductID = @ServerProductId
		AND ProductFeatureCode = 'NUM_SOCKET'			
	END

	IF (@ServerProductId IS NOT NULL AND NOT EXISTS(SELECT * FROM dbo.COMM_ProductFeatures WHERE ProductID = @ServerProductId AND ProductFeatureCode = 'NUM_CPU'))
	BEGIN
		INSERT INTO dbo.COMM_ProductFeatures (ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
		VALUES (@ServerProductId, 'NUM_CPU', 'NUMERO CPU (Per calcolo licenze)', @SocketCount, 10)
	END 
	ELSE
	BEGIN
		UPDATE dbo.COMM_ProductFeatures
		SET Value = @SocketCount
		WHERE ProductID = @ServerProductId
		AND ProductFeatureCode = 'NUM_CPU'			
	END

END



