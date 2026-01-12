use ArubaCommSys

begin tran

--Categories
declare @ConnectivityMasterCategoryId int
declare @ConnectivityMasterCategoryCode varchar(50) = 'CONNECTIVITY'

declare @ConnectivityFiberCategoryId int
declare @ConnectivityFiberCategoryCode varchar(50) = 'FIBER'

declare @ConnectivityFiberSupportCategoryId int
declare @ConnectivityFiberSupportCategoryCode varchar(50) = 'FIBER_SUPPORT'

declare @ConnectivityFiberRouterCategoryId int
declare @ConnectivityFiberRouterCategoryCode varchar(50) = 'FIBER_ROUTER'

declare @ConnectivityFiberActivationCategoryId int
declare @ConnectivityFiberActivationCategoryCode varchar(50) = 'FIBER_ACTIVATION'

declare @ConnectivityFiberExtraCostsCategoryId int
declare @ConnectivityFiberExtraCostsCategoryCode varchar(50) = 'FIBER_EXTRA_COSTS'

declare @ConnectivityFiberAddonsCategoryId int
declare @ConnectivityFiberAddonsCategoryCode varchar(50) = 'FIBER_ADDONS'
declare @ConnectivityFiberAddonsCategoryName varchar(50) = 'Addons Fibra'


--Products
declare @ConnectivityFiberBaseProductId int
declare @ConnectivityFiberBaseProductCode varchar(50) = 'FIBER_BASE'
declare @ConnectivityFiberBaseProductPrice decimal(18,2) = 13.50

declare @ConnectivityFiberSuperProductId int
declare @ConnectivityFiberSuperProductCode varchar(50) = 'FIBER_SUPER'

declare @ConnectivityFiberBusinessProductId int
declare @ConnectivityFiberBusinessProductCode varchar(50) = 'FIBER_BUSINESS'
declare @ConnectivityFiberBusinessProductName varchar(128) = 'Fibra Business Aruba'
declare @ConnectivityFiberBusinessProductDisplayName varchar(128) = 'Fibra Business Aruba 1000 Mb/s in download e 300 Mb/s in upload'
declare @ConnectivityFiberBusinessProductPrice decimal(18,2) = 16.50
declare @ConnectivityFiberBusinessProductTechnorailId int = 5252
DECLARE @ConnectivityFiberBusinessProductAvailabilityArea NVARCHAR(128) = 'AB;CD'

declare @ConnectivityFiberActivationABProductId int
declare @ConnectivityFiberActivationABProductCode varchar(50) = 'FIBER_ACTIVATION_BASE'
declare @ConnectivityFiberActivationABProductPrice decimal(18,2) = 8.20

declare @ConnectivityFiberBusinessActivationABProductId int
declare @ConnectivityFiberBusinessActivationABProductCode varchar(50) = 'FIBER_ACTIVATION_BASE_BUSINESS'
declare @ConnectivityFiberBusinessActivationABProductName varchar(128) = 'Attivazione (business)'
declare @ConnectivityFiberBusinessActivationABProductDisplayName varchar(128) = 'Attivazione (business)'
declare @ConnectivityFiberBusinessActivationABProductPrice decimal(18,2) = 8.00
declare @ConnectivityFiberBusinessActivationABProductTechnorailId int = 5254

declare @ConnectivityFiberActivationCDProductId int
declare @ConnectivityFiberActivationCDProductCode varchar(50) = 'FIBER_ACTIVATION_WHITEAREA'
declare @ConnectivityFiberActivationCDProductPrice decimal(18,2) = 4.10

declare @ConnectivityFiberBusinessActivationCDProductId int
declare @ConnectivityFiberBusinessActivationCDProductCode varchar(50) = 'FIBER_ACTIVATION_WHITEAREA_BUSINESS'
declare @ConnectivityFiberBusinessActivationCDProductName varchar(128) = 'Attivazione in aree bianche (business)'
declare @ConnectivityFiberBusinessActivationCDProductDisplayName varchar(128) = 'Attivazione in aree bianche (business)'
declare @ConnectivityFiberBusinessActivationCDProductPrice decimal(18,2) = 4.00
declare @ConnectivityFiberBusinessActivationCDProductTechnorailId int = 5253

declare @ConnectivityFiberRouterProductId int
declare @ConnectivityFiberRouterProductCode varchar(50) = 'FIBER_ROUTER_FRITZ_7530'
declare @ConnectivityFiberRouterProductPrice decimal(18,2) = 1.80

declare @ConnectivityFiberBusinessRouterProductId int
declare @ConnectivityFiberBusinessRouterProductCode varchar(50) = 'FIBER_ROUTER_FRITZ_7530_BUSINESS'
declare @ConnectivityFiberBusinessRouterProductName varchar(128) = 'Router FritzBox 7530 (business)'
declare @ConnectivityFiberBusinessRouterProductDisplayName varchar(128) = 'Router FritzBox 7530 (business)'
declare @ConnectivityFiberBusinessRouterProductPrice decimal(18,2) = 2.20
declare @ConnectivityFiberBusinessRouterProductTechnorailId int = 5255

declare @ConnectivityFiberSupportIncludedBaseProductId int
declare @ConnectivityFiberSupportIncludedBaseProductCode varchar(50) = 'FIBER_SUPPORT_INCLUDED_BASE'
declare @ConnectivityFiberSupportIncludedBaseProductName varchar(128) = 'Assistenza H24 (fake product)'
declare @ConnectivityFiberSupportIncludedBaseProductDisplayName varchar(128) = 'Assistenza H24 (fake product)'

declare @ConnectivityFiberSupportIncludedBusinessProductId int
declare @ConnectivityFiberSupportIncludedBusinessProductCode varchar(50) = 'FIBER_SUPPORT_INCLUDED_BUSINESS'
declare @ConnectivityFiberSupportIncludedBusinessProductName varchar(128) = 'Assistenza H24 prioritaria (fake product)'
declare @ConnectivityFiberSupportIncludedBusinessProductDisplayName varchar(128) = 'Assistenza H24 prioritaria (fake product)'

declare @ConnectivityFiberIavInstallProductId int
declare @ConnectivityFiberIavInstallProductCode varchar(50) = 'FIBER_EXTRA_IAVINSTALL'
declare @ConnectivityFiberIavInstallProductName varchar(128) = 'Intervento a vuoto installazione'
declare @ConnectivityFiberIavInstallProductDisplayName varchar(128) = 'Intervento a vuoto installazione'
declare @ConnectivityFiberIavInstallProductPrice decimal(18,2) = 36.88
declare @ConnectivityFiberIavInstallProductTechnorailId int = 5256

declare @ConnectivityFiberIavAssistanceProductId int
declare @ConnectivityFiberIavAssistanceProductCode varchar(50) = 'FIBER_EXTRA_IAVASSISTANCE'
declare @ConnectivityFiberIavAssistanceProductName varchar(128) = 'Intervento a vuoto assistenza'
declare @ConnectivityFiberIavAssistanceProductDisplayName varchar(128) = 'Intervento a vuoto assistenza'
declare @ConnectivityFiberIavAssistanceProductPrice decimal(18,2) = 73.76
declare @ConnectivityFiberIavAssistanceProductTechnorailId int = 5257

declare @ConnectivityFiberBusinessBonusProductId int
declare @ConnectivityFiberBusinessBonusProductCode varchar(50) = 'FIBER_ADDON_BUSINESSBONUS'
declare @ConnectivityFiberBusinessBonusProductName varchar(128) = 'Vantaggi per le aziende (fake product)'
declare @ConnectivityFiberBusinessBonusProductDisplayName varchar(128) = 'Vantaggi per le aziende (fake product)'

declare @ConnectivityFiberCustomInstallationProductId int
declare @ConnectivityFiberCustomInstallationProductCode varchar(50) = 'FIBER_EXTRA_CUSTOMINSTALL'
declare @ConnectivityFiberCustomInstallationProductPrice decimal(18,2) = 57.37


--PriceList
declare @ConnectivityPriceListId int
declare @ConnectivityPriceListCode varchar(50) = 'CONNECTIVITY_21A'
declare @ConnectivityPriceListName varchar(50) = 'CONNECTIVITY PriceList 2021'
declare @ConnectivityPriceListValidityStartDate datetime = GETUTCDATE()

declare @ConnectivityPhase1PriceListId int
declare @ConnectivityPhase1PriceListCode varchar(50) = 'CONNECTIVITY_19A'
declare @ConnectivityPhase2PriceListId int
declare @ConnectivityPhase2PriceListCode varchar(50) = 'CONNECTIVITY_20A'


declare @CompanyId int
declare @VatRateId int = 1
declare @CurrencyId int
declare @BrandId int
declare @PeriodTypeID int
SELECT @CompanyId = SubjectId FROM CUST_Subjects where SubjectCode = 'ARUBA'
SELECT @BrandId = BrandId FROM COMM_Brands where BrandCode = 'ARUBA'
SELECT @CurrencyId = CurrencyID FROM COMM_Currencies where CurrencyCode = 'EUR'
select @PeriodTypeID = PeriodTypeID from COMM_PeriodTypes where Description = 'mese/i'

select @ConnectivityMasterCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ConnectivityMasterCategoryCode
select @ConnectivityFiberCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ConnectivityFiberCategoryCode
select @ConnectivityFiberSupportCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ConnectivityFiberSupportCategoryCode
select @ConnectivityFiberRouterCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ConnectivityFiberRouterCategoryCode
select @ConnectivityFiberActivationCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ConnectivityFiberActivationCategoryCode
select @ConnectivityFiberExtraCostsCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ConnectivityFiberExtraCostsCategoryCode
select @ConnectivityPhase1PriceListId = PriceListID from COMM_PriceLists where PriceListCode = @ConnectivityPhase1PriceListCode
select @ConnectivityPhase2PriceListId = PriceListID from COMM_PriceLists where PriceListCode = @ConnectivityPhase2PriceListCode

select @ConnectivityFiberBaseProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberBaseProductCode
select @ConnectivityFiberSuperProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberSuperProductCode
select @ConnectivityFiberActivationABProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberActivationABProductCode
select @ConnectivityFiberActivationCDProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberActivationCDProductCode
select @ConnectivityFiberRouterProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberRouterProductCode
select @ConnectivityFiberCustomInstallationProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberCustomInstallationProductCode


--Fiber addons category
select @ConnectivityFiberAddonsCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ConnectivityFiberAddonsCategoryCode
if @ConnectivityFiberAddonsCategoryId is null
begin
	
	INSERT INTO [dbo].[COMM_ProductCategories]
           ([ProductCategoryCode]
           ,[Name]
           ,[ParentCategoryID]
           ,[SellerSubjectID])
     VALUES
           (@ConnectivityFiberAddonsCategoryCode,
            @ConnectivityFiberAddonsCategoryName,
            @ConnectivityFiberCategoryId,
            @CompanyId)

	set @ConnectivityFiberAddonsCategoryId = SCOPE_IDENTITY()
end


 -- Create new products
 -- Fibra Business
select @ConnectivityFiberBusinessProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberBusinessProductCode
if @ConnectivityFiberBusinessProductId is null
begin	

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ConnectivityFiberBusinessProductCode,
            @ConnectivityFiberBusinessProductName,
            @VatRateId,
            @CompanyId,
            @ConnectivityFiberCategoryId,
            @ConnectivityFiberBusinessProductDisplayName)

	set @ConnectivityFiberBusinessProductId = SCOPE_IDENTITY()
end 
else
begin

      UPDATE [dbo].[COMM_Products]
      SET [Name] = @ConnectivityFiberBusinessProductName,
          [DisplayName] = @ConnectivityFiberBusinessProductDisplayName
      WHERE [ProductId] = @ConnectivityFiberBusinessProductId

end

if @ConnectivityFiberBusinessProductTechnorailId > 0
begin

	if not exists (SELECT 1 FROM COMM_ProductTechnorailSingleMappings where ProductID = @ConnectivityFiberBusinessProductId)
	begin

		INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
			   ([MappingTypeID]
			   ,[ProductID]
			   ,[TechnorailID]
			   ,[IDVarianteArticolo_Technorail])
		 VALUES
			   (1,
				@ConnectivityFiberBusinessProductId,
				@ConnectivityFiberBusinessProductTechnorailId,
				null)
	end
	else
	begin
	
		update COMM_ProductTechnorailSingleMappings
		   set TechnorailID = @ConnectivityFiberBusinessProductTechnorailId
		 where ProductID = @ConnectivityFiberBusinessProductId
		   and MappingTypeID = 1
	end

end

-- Business activation
select @ConnectivityFiberBusinessActivationABProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberBusinessActivationABProductCode
if @ConnectivityFiberBusinessActivationABProductId is null
begin	

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ConnectivityFiberBusinessActivationABProductCode,
            @ConnectivityFiberBusinessActivationABProductName,
            @VatRateId,
            @CompanyId,
            @ConnectivityFiberActivationCategoryId,
            @ConnectivityFiberBusinessActivationABProductDisplayName)

	set @ConnectivityFiberBusinessActivationABProductId = SCOPE_IDENTITY()
end 
else
begin

      UPDATE [dbo].[COMM_Products]
      SET [Name] = @ConnectivityFiberBusinessActivationABProductName,
          [DisplayName] = @ConnectivityFiberBusinessActivationABProductDisplayName
      WHERE [ProductId] = @ConnectivityFiberBusinessActivationABProductId

end

if @ConnectivityFiberBusinessActivationABProductTechnorailId > 0
begin

	if not exists (SELECT 1 FROM COMM_ProductTechnorailSingleMappings where ProductID = @ConnectivityFiberBusinessActivationABProductId)
	begin

		INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
			   ([MappingTypeID]
			   ,[ProductID]
			   ,[TechnorailID]
			   ,[IDVarianteArticolo_Technorail])
		 VALUES
			   (1,
				@ConnectivityFiberBusinessActivationABProductId,
				@ConnectivityFiberBusinessActivationABProductTechnorailId,
				null)
	end
	else
	begin
	
		update COMM_ProductTechnorailSingleMappings
		   set TechnorailID = @ConnectivityFiberBusinessActivationABProductTechnorailId
		 where ProductID = @ConnectivityFiberBusinessActivationABProductId
		   and MappingTypeID = 1
	end

end

-- Business activation whitearea
select @ConnectivityFiberBusinessActivationCDProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberBusinessActivationCDProductCode
if @ConnectivityFiberBusinessActivationCDProductId is null
begin	

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ConnectivityFiberBusinessActivationCDProductCode,
            @ConnectivityFiberBusinessActivationCDProductName,
            @VatRateId,
            @CompanyId,
            @ConnectivityFiberActivationCategoryId,
            @ConnectivityFiberBusinessActivationCDProductDisplayName)

	set @ConnectivityFiberBusinessActivationCDProductId = SCOPE_IDENTITY()
end 
else
begin

      UPDATE [dbo].[COMM_Products]
      SET [Name] = @ConnectivityFiberBusinessActivationCDProductName,
          [DisplayName] = @ConnectivityFiberBusinessActivationCDProductDisplayName
      WHERE [ProductId] = @ConnectivityFiberBusinessActivationCDProductId

end

if @ConnectivityFiberBusinessActivationCDProductTechnorailId > 0
begin

	if not exists (SELECT 1 FROM COMM_ProductTechnorailSingleMappings where ProductID = @ConnectivityFiberBusinessActivationCDProductId)
	begin

		INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
			   ([MappingTypeID]
			   ,[ProductID]
			   ,[TechnorailID]
			   ,[IDVarianteArticolo_Technorail])
		 VALUES
			   (1,
				@ConnectivityFiberBusinessActivationCDProductId,
				@ConnectivityFiberBusinessActivationCDProductTechnorailId,
				null)
	end
	else
	begin
	
		update COMM_ProductTechnorailSingleMappings
		   set TechnorailID = @ConnectivityFiberBusinessActivationCDProductTechnorailId
		 where ProductID = @ConnectivityFiberBusinessActivationCDProductId
		   and MappingTypeID = 1
	end

end

-- Business router
select @ConnectivityFiberBusinessRouterProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberBusinessRouterProductCode
if @ConnectivityFiberBusinessRouterProductId is null
begin	

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ConnectivityFiberBusinessRouterProductCode,
            @ConnectivityFiberBusinessRouterProductName,
            @VatRateId,
            @CompanyId,
            @ConnectivityFiberRouterCategoryId,
            @ConnectivityFiberBusinessRouterProductDisplayName)

	set @ConnectivityFiberBusinessRouterProductId = SCOPE_IDENTITY()
end 
else
begin

      UPDATE [dbo].[COMM_Products]
      SET [Name] = @ConnectivityFiberBusinessRouterProductName,
          [DisplayName] = @ConnectivityFiberBusinessRouterProductDisplayName
      WHERE [ProductId] = @ConnectivityFiberBusinessRouterProductId

end

if @ConnectivityFiberBusinessRouterProductTechnorailId > 0
begin

	if not exists (SELECT 1 FROM COMM_ProductTechnorailSingleMappings where ProductID = @ConnectivityFiberBusinessRouterProductId)
	begin

		INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
			   ([MappingTypeID]
			   ,[ProductID]
			   ,[TechnorailID]
			   ,[IDVarianteArticolo_Technorail])
		 VALUES
			   (1,
				@ConnectivityFiberBusinessRouterProductId,
				@ConnectivityFiberBusinessRouterProductTechnorailId,
				null)
	end
	else
	begin
	
		update COMM_ProductTechnorailSingleMappings
		   set TechnorailID = @ConnectivityFiberBusinessRouterProductTechnorailId
		 where ProductID = @ConnectivityFiberBusinessRouterProductId
		   and MappingTypeID = 1
	end

end

-- Included base support
select @ConnectivityFiberSupportIncludedBaseProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberSupportIncludedBaseProductCode
if @ConnectivityFiberSupportIncludedBaseProductId is null
begin	

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ConnectivityFiberSupportIncludedBaseProductCode,
            @ConnectivityFiberSupportIncludedBaseProductName,
            @VatRateId,
            @CompanyId,
            @ConnectivityFiberSupportCategoryId,
            @ConnectivityFiberSupportIncludedBaseProductDisplayName)

	set @ConnectivityFiberSupportIncludedBaseProductId = SCOPE_IDENTITY()
end 
else
begin

      UPDATE [dbo].[COMM_Products]
      SET [Name] = @ConnectivityFiberSupportIncludedBaseProductName,
          [DisplayName] = @ConnectivityFiberSupportIncludedBaseProductDisplayName
      WHERE [ProductId] = @ConnectivityFiberSupportIncludedBaseProductId

end

-- Included business support
select @ConnectivityFiberSupportIncludedBusinessProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberSupportIncludedBusinessProductCode
if @ConnectivityFiberSupportIncludedBusinessProductId is null
begin	

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ConnectivityFiberSupportIncludedBusinessProductCode,
            @ConnectivityFiberSupportIncludedBusinessProductName,
            @VatRateId,
            @CompanyId,
            @ConnectivityFiberSupportCategoryId,
            @ConnectivityFiberSupportIncludedBusinessProductDisplayName)

	set @ConnectivityFiberSupportIncludedBusinessProductId = SCOPE_IDENTITY()
end 
else
begin

      UPDATE [dbo].[COMM_Products]
      SET [Name] = @ConnectivityFiberSupportIncludedBusinessProductName,
          [DisplayName] = @ConnectivityFiberSupportIncludedBusinessProductDisplayName
      WHERE [ProductId] = @ConnectivityFiberSupportIncludedBusinessProductId

end

-- IAV installation cost
select @ConnectivityFiberIavInstallProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberIavInstallProductCode
if @ConnectivityFiberIavInstallProductId is null
begin	

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ConnectivityFiberIavInstallProductCode,
            @ConnectivityFiberIavInstallProductName,
            @VatRateId,
            @CompanyId,
            @ConnectivityFiberExtraCostsCategoryId,
            @ConnectivityFiberIavInstallProductDisplayName)

	set @ConnectivityFiberIavInstallProductId = SCOPE_IDENTITY()
end 
else
begin

      UPDATE [dbo].[COMM_Products]
      SET [Name] = @ConnectivityFiberIavInstallProductName,
          [DisplayName] = @ConnectivityFiberIavInstallProductDisplayName
      WHERE [ProductId] = @ConnectivityFiberIavInstallProductId

end

if @ConnectivityFiberIavInstallProductTechnorailId > 0
begin

	if not exists (SELECT 1 FROM COMM_ProductTechnorailSingleMappings where ProductID = @ConnectivityFiberIavInstallProductId)
	begin

		INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
			   ([MappingTypeID]
			   ,[ProductID]
			   ,[TechnorailID]
			   ,[IDVarianteArticolo_Technorail])
		 VALUES
			   (1,
				@ConnectivityFiberIavInstallProductId,
				@ConnectivityFiberIavInstallProductTechnorailId,
				null)
	end
	else
	begin
	
		update COMM_ProductTechnorailSingleMappings
		   set TechnorailID = @ConnectivityFiberIavInstallProductTechnorailId
		 where ProductID = @ConnectivityFiberIavInstallProductId
		   and MappingTypeID = 1
	end

end

-- IAV assistance cost
select @ConnectivityFiberIavAssistanceProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberIavAssistanceProductCode
if @ConnectivityFiberIavAssistanceProductId is null
begin	

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ConnectivityFiberIavAssistanceProductCode,
            @ConnectivityFiberIavAssistanceProductName,
            @VatRateId,
            @CompanyId,
            @ConnectivityFiberExtraCostsCategoryId,
            @ConnectivityFiberIavAssistanceProductDisplayName)

	set @ConnectivityFiberIavAssistanceProductId = SCOPE_IDENTITY()
end 
else
begin

      UPDATE [dbo].[COMM_Products]
      SET [Name] = @ConnectivityFiberIavAssistanceProductName,
          [DisplayName] = @ConnectivityFiberIavAssistanceProductDisplayName
      WHERE [ProductId] = @ConnectivityFiberIavAssistanceProductId

end

if @ConnectivityFiberIavAssistanceProductTechnorailId > 0
begin

	if not exists (SELECT 1 FROM COMM_ProductTechnorailSingleMappings where ProductID = @ConnectivityFiberIavAssistanceProductId)
	begin

		INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
			   ([MappingTypeID]
			   ,[ProductID]
			   ,[TechnorailID]
			   ,[IDVarianteArticolo_Technorail])
		 VALUES
			   (1,
				@ConnectivityFiberIavAssistanceProductId,
				@ConnectivityFiberIavAssistanceProductTechnorailId,
				null)
	end
	else
	begin
	
		update COMM_ProductTechnorailSingleMappings
		   set TechnorailID = @ConnectivityFiberIavAssistanceProductTechnorailId
		 where ProductID = @ConnectivityFiberIavAssistanceProductId
		   and MappingTypeID = 1
	end

end

-- Business bonus
select @ConnectivityFiberBusinessBonusProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberBusinessBonusProductCode
if @ConnectivityFiberBusinessBonusProductId is null
begin	

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ConnectivityFiberBusinessBonusProductCode,
            @ConnectivityFiberBusinessBonusProductName,
            @VatRateId,
            @CompanyId,
            @ConnectivityFiberAddonsCategoryId,
            @ConnectivityFiberBusinessBonusProductDisplayName)

	set @ConnectivityFiberBusinessBonusProductId = SCOPE_IDENTITY()
end 
else
begin

      UPDATE [dbo].[COMM_Products]
      SET [Name] = @ConnectivityFiberBusinessBonusProductName,
          [DisplayName] = @ConnectivityFiberBusinessBonusProductDisplayName
      WHERE [ProductId] = @ConnectivityFiberBusinessBonusProductId

end


--PriceList
select @ConnectivityPriceListId = PriceListID from COMM_PriceLists where PriceListCode = @ConnectivityPriceListCode
if @ConnectivityPriceListId is null
begin	

	INSERT INTO [dbo].[COMM_PriceLists]
           ([PriceListCode]
           ,[Name]
           ,[CurrencyID]
           ,[BrandID]
           ,[CompanyID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ValidityBeginUtc]
           ,[ProductCategoryID])
     VALUES
           (@ConnectivityPriceListCode,
            @ConnectivityPriceListName,
            @CurrencyId,
            @BrandId,
            @CompanyId,
            GETUTCDATE(),
            'system',
            null,
            null,
            @ConnectivityPriceListValidityStartDate,
            @ConnectivityMasterCategoryId)

	set @ConnectivityPriceListId = SCOPE_IDENTITY()
end 


-- Fiber Base first purchase price
declare @ConnectivityFiberBasePriceListElementId int = null
select @ConnectivityFiberBasePriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberBaseProductId and PricingTypeID = 2
if @ConnectivityFiberBasePriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberBaseProductPrice,12,1,@PeriodTypeID,2,@ConnectivityFiberBaseProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberBaseProductPrice
	 where PriceListElementID = @ConnectivityFiberBasePriceListElementId

end

-- Fiber Base renew price
declare @ConnectivityFiberBaseRenewPriceListElementId int = null
select @ConnectivityFiberBaseRenewPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberBaseProductId and PricingTypeID = 3
if @ConnectivityFiberBaseRenewPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberBaseProductPrice,12,1,@PeriodTypeID,3,@ConnectivityFiberBaseProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberBaseProductPrice
	 where PriceListElementID = @ConnectivityFiberBaseRenewPriceListElementId

end

--Fiber Business first purchase price
declare @ConnectivityFiberBusinessPriceListElementId int = null
select @ConnectivityFiberBusinessPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberBusinessProductId and PricingTypeID = 2
if @ConnectivityFiberBusinessPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberBusinessProductPrice,12,1,@PeriodTypeID,2,@ConnectivityFiberBusinessProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberBusinessProductPrice
	 where PriceListElementID = @ConnectivityFiberBusinessPriceListElementId

end

--Fiber Business renew price
declare @ConnectivityFiberBusinessRenewPriceListElementId int = null
select @ConnectivityFiberBusinessRenewPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberBusinessProductId and PricingTypeID = 3
if @ConnectivityFiberBusinessRenewPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberBusinessProductPrice,12,1,@PeriodTypeID,3,@ConnectivityFiberBusinessProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberBusinessProductPrice
	 where PriceListElementID = @ConnectivityFiberBusinessRenewPriceListElementId

end

--Fiber Activation first purchase price
declare @ConnectivityFiberActivationPriceListElementId int = null
select @ConnectivityFiberActivationPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberActivationABProductId and PricingTypeID = 2
if @ConnectivityFiberActivationPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberActivationABProductPrice,12,1,@PeriodTypeID,2,@ConnectivityFiberActivationABProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberActivationABProductPrice
	 where PriceListElementID = @ConnectivityFiberActivationPriceListElementId

end

--Fiber Activation renew price
declare @ConnectivityFiberActivationRenewPriceListElementId int = null
select @ConnectivityFiberActivationRenewPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberActivationABProductId and PricingTypeID = 3
if @ConnectivityFiberActivationRenewPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberActivationABProductPrice,12,1,@PeriodTypeID,3,@ConnectivityFiberActivationABProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberActivationABProductPrice
	 where PriceListElementID = @ConnectivityFiberActivationRenewPriceListElementId

end

--Fiber Activation CD first purchase price
declare @ConnectivityFiberActivationCDPriceListElementId int = null
select @ConnectivityFiberActivationCDPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberActivationCDProductId and PricingTypeID = 2
if @ConnectivityFiberActivationCDPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberActivationCDProductPrice,12,1,@PeriodTypeID,2,@ConnectivityFiberActivationCDProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberActivationCDProductPrice
	 where PriceListElementID = @ConnectivityFiberActivationCDPriceListElementId

end

--Fiber Activation CD renew price
declare @ConnectivityFiberActivationCDRenewPriceListElementId int = null
select @ConnectivityFiberActivationCDRenewPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberActivationCDProductId and PricingTypeID = 3
if @ConnectivityFiberActivationCDRenewPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberActivationCDProductPrice,12,1,@PeriodTypeID,3,@ConnectivityFiberActivationCDProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberActivationCDProductPrice
	 where PriceListElementID = @ConnectivityFiberActivationCDRenewPriceListElementId

end

--Fiber Business Activation first purchase price
declare @ConnectivityFiberBusinessActivationPriceListElementId int = null
select @ConnectivityFiberBusinessActivationPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberBusinessActivationABProductId and PricingTypeID = 2
if @ConnectivityFiberBusinessActivationPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberBusinessActivationABProductPrice,12,1,@PeriodTypeID,2,@ConnectivityFiberBusinessActivationABProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberBusinessActivationABProductPrice
	 where PriceListElementID = @ConnectivityFiberBusinessActivationPriceListElementId

end

--Fiber Business Activation renew price
declare @ConnectivityFiberBusinessActivationRenewPriceListElementId int = null
select @ConnectivityFiberBusinessActivationRenewPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberBusinessActivationABProductId and PricingTypeID = 3
if @ConnectivityFiberBusinessActivationRenewPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberBusinessActivationABProductPrice,12,1,@PeriodTypeID,3,@ConnectivityFiberBusinessActivationABProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberBusinessActivationABProductPrice
	 where PriceListElementID = @ConnectivityFiberBusinessActivationRenewPriceListElementId

end

--Fiber Business Activation CD first purchase price
declare @ConnectivityFiberBusinessActivationCDPriceListElementId int = null
select @ConnectivityFiberBusinessActivationCDPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberBusinessActivationCDProductId and PricingTypeID = 2
if @ConnectivityFiberBusinessActivationCDPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberBusinessActivationCDProductPrice,12,1,@PeriodTypeID,2,@ConnectivityFiberBusinessActivationCDProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberBusinessActivationCDProductPrice
	 where PriceListElementID = @ConnectivityFiberBusinessActivationCDPriceListElementId

end

--Fiber Activation CD renew price
declare @ConnectivityFiberBusinessActivationCDRenewPriceListElementId int = null
select @ConnectivityFiberBusinessActivationCDRenewPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberBusinessActivationCDProductId and PricingTypeID = 3
if @ConnectivityFiberBusinessActivationCDRenewPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberBusinessActivationCDProductPrice,12,1,@PeriodTypeID,3,@ConnectivityFiberBusinessActivationCDProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberBusinessActivationCDProductPrice
	 where PriceListElementID = @ConnectivityFiberBusinessActivationCDRenewPriceListElementId

end

--Fiber router first purchase price
declare @ConnectivityFiberRouterPriceListElementId int = null
select @ConnectivityFiberRouterPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberRouterProductId and PricingTypeID = 2
if @ConnectivityFiberRouterPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberRouterProductPrice,12,1,@PeriodTypeID,2,@ConnectivityFiberRouterProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberRouterProductPrice
	 where PriceListElementID = @ConnectivityFiberRouterPriceListElementId

end

--Fiber router renew price
declare @ConnectivityFiberRouterRenewPriceListElementId int = null
select @ConnectivityFiberRouterRenewPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberRouterProductId and PricingTypeID = 3
if @ConnectivityFiberRouterRenewPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberRouterProductPrice,12,1,@PeriodTypeID,3,@ConnectivityFiberRouterProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberRouterProductPrice
	 where PriceListElementID = @ConnectivityFiberRouterRenewPriceListElementId

end

--Fiber Business router first purchase price
declare @ConnectivityFiberBusinessRouterPriceListElementId int = null
select @ConnectivityFiberBusinessRouterPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberBusinessRouterProductId and PricingTypeID = 2
if @ConnectivityFiberBusinessRouterPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberBusinessRouterProductPrice,12,1,@PeriodTypeID,2,@ConnectivityFiberBusinessRouterProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberBusinessRouterProductPrice
	 where PriceListElementID = @ConnectivityFiberBusinessRouterPriceListElementId

end

--Fiber Business router renew price
declare @ConnectivityFiberBusinessRouterRenewPriceListElementId int = null
select @ConnectivityFiberBusinessRouterRenewPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberBusinessRouterProductId and PricingTypeID = 3
if @ConnectivityFiberBusinessRouterRenewPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberBusinessRouterProductPrice,12,1,@PeriodTypeID,3,@ConnectivityFiberBusinessRouterProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberBusinessRouterProductPrice
	 where PriceListElementID = @ConnectivityFiberBusinessRouterRenewPriceListElementId

end

--Fiber IAV assistance activation price
declare @ConnectivityFiberIavAssistancePriceListElementId int = null
select @ConnectivityFiberIavAssistancePriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberIavAssistanceProductId and PricingTypeID = 1
if @ConnectivityFiberIavAssistancePriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberIavAssistanceProductPrice,12,1,@PeriodTypeID,1,@ConnectivityFiberIavAssistanceProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberIavAssistanceProductPrice
	 where PriceListElementID = @ConnectivityFiberIavAssistancePriceListElementId

end

--Fiber IAV install activation price
declare @ConnectivityFiberIavInstallPriceListElementId int = null
select @ConnectivityFiberIavInstallPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberIavInstallProductId and PricingTypeID = 1
if @ConnectivityFiberIavInstallPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberIavInstallProductPrice,12,1,@PeriodTypeID,1,@ConnectivityFiberIavInstallProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberIavInstallProductPrice
	 where PriceListElementID = @ConnectivityFiberIavInstallPriceListElementId

end

-- Custom installation price
declare @ConnectivityFiberCustomInstallationPriceListElementId int = null
select @ConnectivityFiberCustomInstallationPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberCustomInstallationProductId and PricingTypeID = 1
if @ConnectivityFiberCustomInstallationPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberCustomInstallationProductPrice,12,1,@PeriodTypeID,1,@ConnectivityFiberCustomInstallationProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberCustomInstallationProductPrice
	 where PriceListElementID = @ConnectivityFiberCustomInstallationPriceListElementId

end

-- Included base support fake price
declare @ConnectivityFiberSupportIncludedBasePriceListElementId int = null
select @ConnectivityFiberSupportIncludedBasePriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberSupportIncludedBaseProductId and PricingTypeID = 1
if @ConnectivityFiberSupportIncludedBasePriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (0,12,1,@PeriodTypeID,1,@ConnectivityFiberSupportIncludedBaseProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 

-- Included business support fake price
declare @ConnectivityFiberSupportIncludedBusinessPriceListElementId int = null
select @ConnectivityFiberSupportIncludedBusinessPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberSupportIncludedBusinessProductId and PricingTypeID = 1
if @ConnectivityFiberSupportIncludedBusinessPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (0,12,1,@PeriodTypeID,1,@ConnectivityFiberSupportIncludedBusinessProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 

-- Fibra business company bonus fake price
declare @ConnectivityFiberBusinessBonusPriceListElementId int = null
select @ConnectivityFiberBusinessBonusPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberBusinessBonusProductId and PricingTypeID = 1
if @ConnectivityFiberBusinessBonusPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (0,12,1,@PeriodTypeID,1,@ConnectivityFiberBusinessBonusProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 



-- Availability areas
DECLARE @AvailabilityAreaProductFeatureCode VARCHAR(50) = 'AVAILABILITY_AREA'
DECLARE @AvailabilityAreaProductFeatureName NVARCHAR(128) = 'Area where service is available'

-- Fiber Business availability
DECLARE @AvailabilityAreaProductFeatureFiberBusinessId INT 
SELECT @AvailabilityAreaProductFeatureFiberBusinessId = ProductFeatureID FROM COMM_ProductFeatures WHERE ProductID = @ConnectivityFiberBusinessProductId AND ProductFeatureCode = @AvailabilityAreaProductFeatureCode
IF @AvailabilityAreaProductFeatureFiberBusinessId IS NULL
BEGIN
      INSERT INTO COMM_ProductFeatures(ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES (@ConnectivityFiberBusinessProductId, @AvailabilityAreaProductFeatureCode, @AvailabilityAreaProductFeatureName, @ConnectivityFiberBusinessProductAvailabilityArea, 10)
END
ELSE
BEGIN
      UPDATE COMM_ProductFeatures
      SET [Value] = @ConnectivityFiberBusinessProductAvailabilityArea
      WHERE ProductFeatureID = @AvailabilityAreaProductFeatureFiberBusinessId
END

-- remove availability info from base activation product
DELETE FROM COMM_ProductFeatures WHERE ProductID = @ConnectivityFiberActivationABProductId AND ProductFeatureCode = @AvailabilityAreaProductFeatureCode

-- Fiber Business white area activation availability
DECLARE @AvailabilityAreaProductFeatureFiberBusinessActivationCDId INT 
SELECT @AvailabilityAreaProductFeatureFiberBusinessActivationCDId = ProductFeatureID FROM COMM_ProductFeatures WHERE ProductID = @ConnectivityFiberBusinessActivationCDProductId AND ProductFeatureCode = @AvailabilityAreaProductFeatureCode
IF @AvailabilityAreaProductFeatureFiberBusinessActivationCDId IS NULL
BEGIN
      INSERT INTO COMM_ProductFeatures(ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES (@ConnectivityFiberBusinessActivationCDProductId, @AvailabilityAreaProductFeatureCode, @AvailabilityAreaProductFeatureName, 'CD', 10)
END


-- Fiber Aruba base configuration
declare @BaseConfigurationFiberBaseId int 
select @BaseConfigurationFiberBaseId = BaseConfigurationId from COMM_BaseConfigurations where BrandID = @BrandId and CategoryID = @ConnectivityFiberCategoryId and MainProductCode = @ConnectivityFiberBaseProductCode
if @BaseConfigurationFiberBaseId is not null
begin
	
      IF NOT EXISTS (SELECT 1 FROM [dbo].[COMM_BaseConfigurationsProducts] WHERE BaseConfigurationID = @BaseConfigurationFiberBaseId AND ProductID = @ConnectivityFiberActivationABProductId)
      BEGIN
            INSERT INTO [dbo].[COMM_BaseConfigurationsProducts]
            ([BaseConfigurationID]
            ,[ProductID]
            ,[Quantity])
            VALUES
            (@BaseConfigurationFiberBaseId
            ,@ConnectivityFiberActivationABProductId
            ,1)
      END

      IF NOT EXISTS (SELECT 1 FROM [dbo].[COMM_BaseConfigurationsProducts] WHERE BaseConfigurationID = @BaseConfigurationFiberBaseId AND ProductID = @ConnectivityFiberSupportIncludedBaseProductId)
      BEGIN
            INSERT INTO [dbo].[COMM_BaseConfigurationsProducts]
            ([BaseConfigurationID]
            ,[ProductID]
            ,[Quantity])
            VALUES
            (@BaseConfigurationFiberBaseId
            ,@ConnectivityFiberSupportIncludedBaseProductId
            ,1)
      END

      DELETE FROM [dbo].[COMM_BaseConfigurationsProducts] WHERE BaseConfigurationID = @BaseConfigurationFiberBaseId AND ProductID NOT IN (@ConnectivityFiberBaseProductId, @ConnectivityFiberActivationABProductId, @ConnectivityFiberSupportIncludedBaseProductId)

end


-- Fiber Business base config
declare @BaseConfigurationFiberBusinessId int 
select @BaseConfigurationFiberBusinessId = BaseConfigurationId from COMM_BaseConfigurations where BrandID = @BrandId and CategoryID = @ConnectivityFiberCategoryId and MainProductCode = @ConnectivityFiberBusinessProductCode
if @BaseConfigurationFiberBusinessId is null
begin
	
	INSERT INTO [dbo].[COMM_BaseConfigurations]
           ([BrandID]
           ,[CategoryID]
           ,[Name]
           ,[DisplayName]
           ,[MainProductCode])
     VALUES
           (@BrandId
           ,@ConnectivityFiberCategoryId
           ,'Fibra Business Aruba'
           ,'Fibra Business Aruba'
           ,@ConnectivityFiberBusinessProductCode)

	set @BaseConfigurationFiberBusinessId = SCOPE_IDENTITY()

	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts]
           ([BaseConfigurationID]
           ,[ProductID]
           ,[Quantity])
     VALUES
           (@BaseConfigurationFiberBusinessId
           ,@ConnectivityFiberBusinessProductId
           ,1)

	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts]
           ([BaseConfigurationID]
           ,[ProductID]
           ,[Quantity])
     VALUES
           (@BaseConfigurationFiberBusinessId
           ,@ConnectivityFiberBusinessActivationABProductId
           ,1)

	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts]
           ([BaseConfigurationID]
           ,[ProductID]
           ,[Quantity])
     VALUES
           (@BaseConfigurationFiberBusinessId
           ,@ConnectivityFiberSupportIncludedBusinessProductId
           ,1)

	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts]
           ([BaseConfigurationID]
           ,[ProductID]
           ,[Quantity])
     VALUES
           (@BaseConfigurationFiberBusinessId
           ,@ConnectivityFiberBusinessBonusProductId
           ,1)

end


-- remove Fiber Super base configuration
declare @BaseConfigurationFiberSuperId int 
select @BaseConfigurationFiberSuperId = BaseConfigurationId from COMM_BaseConfigurations where BrandID = @BrandId and CategoryID = @ConnectivityFiberCategoryId and MainProductCode = @ConnectivityFiberSuperProductCode
if @BaseConfigurationFiberSuperId is not null
begin
	
      DELETE FROM [dbo].[COMM_BaseConfigurationsProducts] WHERE BaseConfigurationID = @BaseConfigurationFiberSuperId
      DELETE FROM [dbo].[COMM_BaseConfigurations] WHERE BaseConfigurationID = @BaseConfigurationFiberSuperId

end

-- remove Fiber Super catalog rules
DELETE FROM COMM_CatalogRules WHERE ProductAID = @ConnectivityFiberSuperProductId OR ProductBID = @ConnectivityFiberSuperProductId



-- set Fiber Business as root product
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ConnectivityFiberBusinessProductId AND CatalogRuleTypeID = 1)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductAID, CatalogRuleTypeID, BrandID)
	VALUES (@ConnectivityFiberBusinessProductId, 1, 2)
END

-- set Router Business as incompatible with Fiber Aruba
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ConnectivityFiberBusinessRouterProductId AND ProductBID = @ConnectivityFiberBaseProductId AND CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductAID, ProductBID, CatalogRuleTypeID, BrandID)
	VALUES (@ConnectivityFiberBusinessRouterProductId, @ConnectivityFiberBaseProductId, 3, 2)
END

-- set Router Base as incompatible with Fiber Business
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ConnectivityFiberRouterProductId AND ProductBID = @ConnectivityFiberBusinessProductId AND CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductAID, ProductBID, CatalogRuleTypeID, BrandID)
	VALUES (@ConnectivityFiberRouterProductId, @ConnectivityFiberBusinessProductId, 3, 2)
END

-- set Activation Business as incompatible with Fiber Aruba
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ConnectivityFiberBusinessActivationABProductId AND ProductBID = @ConnectivityFiberBaseProductId AND CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductAID, ProductBID, CatalogRuleTypeID, BrandID)
	VALUES (@ConnectivityFiberBusinessActivationABProductId, @ConnectivityFiberBaseProductId, 3, 2)
END

-- set Activation Base as incompatible with Fiber Business
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ConnectivityFiberActivationABProductId AND ProductBID = @ConnectivityFiberBusinessProductId AND CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductAID, ProductBID, CatalogRuleTypeID, BrandID)
	VALUES (@ConnectivityFiberActivationABProductId, @ConnectivityFiberBusinessProductId, 3, 2)
END

-- set white area Activation Business as incompatible with Fiber Aruba
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ConnectivityFiberBusinessActivationCDProductId AND ProductBID = @ConnectivityFiberBaseProductId AND CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductAID, ProductBID, CatalogRuleTypeID, BrandID)
	VALUES (@ConnectivityFiberBusinessActivationCDProductId, @ConnectivityFiberBaseProductId, 3, 2)
END

-- set white area Activation Base as incompatible with Fiber Business
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ConnectivityFiberActivationCDProductId AND ProductBID = @ConnectivityFiberBusinessProductId AND CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductAID, ProductBID, CatalogRuleTypeID, BrandID)
	VALUES (@ConnectivityFiberActivationCDProductId, @ConnectivityFiberBusinessProductId, 3, 2)
END

-- set included Support Business as incompatible with Fiber Aruba
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ConnectivityFiberSupportIncludedBusinessProductId AND ProductBID = @ConnectivityFiberBaseProductId AND CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductAID, ProductBID, CatalogRuleTypeID, BrandID)
	VALUES (@ConnectivityFiberSupportIncludedBusinessProductId, @ConnectivityFiberBaseProductId, 3, 2)
END

-- set white area Activation Base as incompatible with Fiber Business
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ConnectivityFiberSupportIncludedBaseProductId AND ProductBID = @ConnectivityFiberBusinessProductId AND CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductAID, ProductBID, CatalogRuleTypeID, BrandID)
	VALUES (@ConnectivityFiberSupportIncludedBaseProductId, @ConnectivityFiberBusinessProductId, 3, 2)
END

-- allow two activation articles in order
UPDATE COMM_CatalogRules
SET MaxQuantity = 2
WHERE ProductCategoryAID = @ConnectivityFiberActivationCategoryId AND ProductCategoryBID = @ConnectivityFiberCategoryId AND CatalogRuleTypeID = 2 AND BrandID = 2 

-- set company bonus as an addon for Fiber business
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ConnectivityFiberBusinessBonusProductId AND ProductBID = @ConnectivityFiberBusinessProductId AND CatalogRuleTypeID = 2)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductAID, ProductBID, CatalogRuleTypeID, BrandID)
	VALUES (@ConnectivityFiberBusinessBonusProductId, @ConnectivityFiberBusinessProductId, 2, 2)
END


-- Sales area
DECLARE @SalesAreaProductFeatureCode VARCHAR(50) = 'SALES_AREA'
DECLARE @SalesAreaProductFeatureName NVARCHAR(128) = 'Buyers group for which service is intended'

-- Fiber Business sales area
DECLARE @SalesAreaProductFeatureFiberBusinessId INT 
SELECT @SalesAreaProductFeatureFiberBusinessId = ProductFeatureID FROM COMM_ProductFeatures WHERE ProductID = @ConnectivityFiberBusinessProductId AND ProductFeatureCode = @SalesAreaProductFeatureCode
IF @SalesAreaProductFeatureFiberBusinessId IS NULL
BEGIN
      INSERT INTO COMM_ProductFeatures(ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES (@ConnectivityFiberBusinessProductId, @SalesAreaProductFeatureCode, @SalesAreaProductFeatureName, 'BUSINESS', 10)
END



-- disable (just for sake) old price list elements (except for renew)
UPDATE COMM_PriceListElements 
SET ValidityEndUtc = @ConnectivityPriceListValidityStartDate
WHERE PriceListElementID IN (SELECT PriceListElementID FROM COMM_PriceListElements WHERE PricingTypeID <> 3 AND PriceListID IN (@ConnectivityPhase1PriceListId, @ConnectivityPhase2PriceListId) AND ValidityEndUtc IS NULL)


-- allow router renew for phase 1 services
declare @ConnectivityPhase1RouterRenewPriceListElementId int = null
select @ConnectivityPhase1RouterRenewPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPhase1PriceListId and ProductID = @ConnectivityFiberRouterProductId and PricingTypeID = 3
if @ConnectivityPhase1RouterRenewPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (0,12,1,@PeriodTypeID,3,@ConnectivityFiberRouterProductId,1,@ConnectivityPhase1PriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 

-- allow router renew for phase 2 services
declare @ConnectivityPhase2RouterRenewPriceListElementId int = null
select @ConnectivityPhase2RouterRenewPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPhase2PriceListId and ProductID = @ConnectivityFiberRouterProductId and PricingTypeID = 3
if @ConnectivityPhase2RouterRenewPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (0,12,1,@PeriodTypeID,3,@ConnectivityFiberRouterProductId,1,@ConnectivityPhase2PriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 


commit
