use ArubaCommSys

--Begin Transaction

declare @ProductArticleId int = 7068 
declare @ProductCode varchar(50) = 'AVI1021_22D'
declare @ProductName nvarchar(128) = 'AV - I102.1'
declare @ProductCategoryCode nvarchar(128) = 'ADVANCED' 
declare @PriceListCode varchar(50) = 'DCSERVICE_22D' 
declare @Price decimal(18,2) = 66.90 

declare @SetupFee decimal(18,2) = 44.90
declare @SetupFeeFromMonth int = 1
declare @SetupFeeToMonth int = 5
DECLARE @SetupFeeStartValidity DATETIME = CAST('2024-03-21 00:00:00' as datetime); --GETUTCDATE();

declare @HOT_SWAP_DISK nvarchar(128) = 'si'
declare @MAX_CPU nvarchar(128) = '1'
declare @MAX_DISK nvarchar(128) = '4'
declare @MIN_DISK nvarchar(128) = '2'
declare @MIN_NUM_CORE_SQL_LICENSES nvarchar(128) = '4'
declare @MIN_NUM_CORE_WIN2016 nvarchar(128) = '8'
declare @NUM_CORE nvarchar(128) = '4'
declare @NUM_CPU nvarchar(128) = '1'
declare @NUM_SOCKET nvarchar(128) = '1'
declare @NUM_USB_PORT nvarchar(128) = '2'


--DONT TOUCH--
declare @ParentProductCategoryId int
declare @ProductCategoryId int
declare @ProductId int
declare @BrandId int
declare @CompanyId int
declare @PeriodTypeId int
declare @ServerProductId int
declare @ServerProductCode varchar(50)
declare @UnitOfMeasurementID int
declare @PriceListID int
declare @DiscountProductId int

select @CompanyId = SubjectId from CUST_Subjects where SubjectCode = 'ARUBA'
select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'
select @PeriodTypeId = PeriodTypeId from COMM_PeriodTypes where Description = 'mese/i'
SELECT @UnitOfMeasurementID = [UnitOfMeasurementID] FROM [COMM_UnitsOfMeasurement] where Abbreviation = 'UNT'
select @PriceListID = PriceListId from COMM_PriceLists where PriceListCode = @PriceListCode
select @DiscountProductId = ProductId from COMM_Products where productCode='SD1MONFREE'

select @ProductCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @ProductCategoryCode

select @ProductId = ProductId from COMM_products where ProductCode = @ProductCode
if @ProductId is null 
begin

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ProductCode
           ,@ProductName
           ,1
           ,@CompanyId
           ,@ProductCategoryId
           ,@ProductName)

	SET @ProductId = SCOPE_IDENTITY()

end
else
begin
	update COMM_products
	   set Name = @ProductName
	where ProductID = @ProductId
end

declare @PriceListElementId int
select @PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListID = @PriceListID and ProductID = @ProductId and PricingTypeID = 2

if @PriceListElementId is null 
begin
	
	INSERT INTO [dbo].[COMM_PriceListElements]
        ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy])
	VALUES (@Price,12,1,@PeriodTypeId,2,@ProductID,1,@PriceListID,GETUTCDATE(),'system')

end
else
begin
	update [COMM_PriceListElements] 
	   set Price = @Price
	 where PriceListElementID = @PriceListElementId
end


if @ProductArticleId > 0 and not exists (select 1 from COMM_ProductTechnorailSingleMappings where ProductID = @ProductID and MappingTypeID = 1)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           ([MappingTypeID]
           ,[ProductID]
           ,[TechnorailID]
           ,[IDVarianteArticolo_Technorail])
     VALUES
           (1
           ,@ProductID
           ,@ProductArticleId
           ,null)

end
else if @ProductArticleId > 0 
begin
	update COMM_ProductTechnorailSingleMappings
	   set TechnorailID = @ProductArticleId
	 where ProductID = @ProductID and MappingTypeID = 1
end

if @ProductArticleId > 0 and not exists (select 1 from COMM_ProductTechnorailSingleMappings where ProductID = @ProductID and MappingTypeID = 2)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           ([MappingTypeID]
           ,[ProductID]
           ,[TechnorailID]
           ,[IDVarianteArticolo_Technorail])
     VALUES
           (2
           ,@ProductID
           ,6
           ,null)
end


if @ProductArticleId > 0 and not exists (select 1 from COMM_ProductTechnorailSingleMappings where ProductID = @ProductID and MappingTypeID = 3)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           ([MappingTypeID]
           ,[ProductID]
           ,[TechnorailID]
           ,[IDVarianteArticolo_Technorail])
     VALUES
           (3
           ,@ProductID
           ,@ProductArticleId
           ,null)

end
else if @ProductArticleId > 0 
begin
	update COMM_ProductTechnorailSingleMappings
	   set TechnorailID = @ProductArticleId
	 where ProductID = @ProductID and MappingTypeID = 3
end

--root
if not exists(select 1 from [COMM_CatalogRules] where ProductAID = @ProductId and CatalogRuleTypeID = 1)
begin
	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID],[CatalogRuleTypeID],[BrandID],[Locked]) 
	VALUES (@ProductId,1,@BrandId,0)
end

--hdd
declare @HdProductCategoryId int
select @HdProductCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'HDD'

if not exists(select 1 from [COMM_CatalogRules] where ProductBID = @ProductId and CatalogRuleTypeID = 2 and ProductCategoryAID = @HdProductCategoryId)
begin
	INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])
     VALUES
		   (null,@ProductId,2,@BrandId,@HdProductCategoryId,null,@MIN_DISK,@MAX_DISK,'Aruba.Common.Extensions.DedicatedServerCustomCatalogRules.Rules.DiskRule',0)
end


--addon prodotti
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select COMM_Products.ProductID,@ProductID,2,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = COMM_Products.ProductID and COMM_CatalogRules.ProductBID = @ProductID and CatalogRuleTypeID = 2)
   and ProductCode in (
'HWNV26_22D',
'CPNV36_22D',
'RAMNV16_22D',
'CO11_22D',
'POWNV2_15A', 
'CR6_22D'
 )

--Incompatibile con prodotti
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select COMM_Products.ProductID,@ProductID,3,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = COMM_Products.ProductID and COMM_CatalogRules.ProductBID = @ProductID and CatalogRuleTypeID = 3)
   and ProductCode in (
'BC20',
'BC21',
'BC22',
'BC24',
'BF22',
'CO10_22D',
'CO11_22D',
'CP62_22D',
'CP63_22D',
'CP64_22D',
'CP65_22D',
'CP66_22D',
'CPNV25_22D',
'CPNV26_22D',
'CPNV27_22D',
'CPNV28_22D',
'CR5_22D',
'CR7_22D',
'DI46_22D',
'DI50_22D',
'DI51_22D',
'DI52_22D',
'DI53_22D',
'DI54_22D',
'MR20_22D',
'MR24_22D',
'MR25_22D',
'MR26_22D',
'MR27_22D',
'MR30_22D',
'MR31_22D',
'RAMNV8_22D',
'RAMNV9_22D',
'OSW1_19A',
'OSW2_19A',
'HO2_22C','HO3_22C','BF2bis_H','BF4_H','BF3bis_H','BF5_H','BC10bis_H','BC11_H','BC12_H','BC13_H','BC14_H' --resi incompatibili vecchi prodotti ip con i nuovi server
 )


--------------------------------- Discounts ----------------------------------------------
declare @DiscountCode varchar(50) 

set @DiscountCode = '1MONTHFREE_'+@ProductCode+'_22D-FIRST'
if not exists(select 1 from COMM_Discounts where discountCode=@DiscountCode)
begin
	INSERT INTO [dbo].[COMM_Discounts]
				([DiscountCode],[DiscountDescription],[BrandID],[PriceListID],[ProductID],[PricingTypeID],[FromDuration],[BehaviourType],[ProductIdDiscount],[ValidityBeginUtc],[AddDuration],[ApplyToOrder])
		 VALUES (@DiscountCode, 'Offerta Dc Service 1 mese gratis '+@ProductCode, @BrandID, @PriceListId, @ProductId,2,12,1,@DiscountProductId,GETUTCDATE(),1,1)
end     

set @DiscountCode = '1MONTHFREE_'+@ProductCode+'_22D-RENEW'
if not exists(select 1 from COMM_Discounts where discountCode=@DiscountCode)
begin
	INSERT INTO [dbo].[COMM_Discounts]
				([DiscountCode],[DiscountDescription],[BrandID],[PriceListID],[ProductID],[PricingTypeID],[FromDuration],[BehaviourType],[ProductIdDiscount],[ValidityBeginUtc],[AddDuration],[ApplyToOrder])
		 VALUES (@DiscountCode, 'Offerta Dc Service 1 mese gratis '+@ProductCode, @BrandID, @PriceListId, @ProductId,3,12,1,@DiscountProductId,GETUTCDATE(),1,1)
end 


--------------------------- PriceModifierRules ---------------------------------------------
declare @ProdPriceChangedId int
declare @ProdPriceChangedCode varchar(50)
declare @ProdPriceChangedPrice decimal(18,2)

set @ProdPriceChangedCode = 'BF20'
set @ProdPriceChangedPrice = 0
select @ProdPriceChangedId = ProductId from COMM_Products where ProductCode=@ProdPriceChangedCode

if not exists(select 1 from COMM_PriceModifierRules where ParentProductID = @ProductId and ProductID = @ProdPriceChangedId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[PriceListID],[ProductID],[ParentProductID],[PricingTypeID],[Price])
     VALUES
           (@BrandID,@PriceListID,@ProdPriceChangedId,@ProductID,2,@ProdPriceChangedPrice)
end

set @ProdPriceChangedCode = 'MR22_22D'
set @ProdPriceChangedPrice = 35.0
select @ProdPriceChangedId = ProductId from COMM_Products where ProductCode=@ProdPriceChangedCode

if not exists(select 1 from COMM_PriceModifierRules where ParentProductID = @ProductId and ProductID = @ProdPriceChangedId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[PriceListID],[ProductID],[ParentProductID],[PricingTypeID],[Price])
     VALUES
           (@BrandID,@PriceListID,@ProdPriceChangedId,@ProductID,2,@ProdPriceChangedPrice)
end

set @ProdPriceChangedCode = 'MR23_22D'
set @ProdPriceChangedPrice = 52.5
select @ProdPriceChangedId = ProductId from COMM_Products where ProductCode=@ProdPriceChangedCode

if not exists(select 1 from COMM_PriceModifierRules where ParentProductID = @ProductId and ProductID = @ProdPriceChangedId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[PriceListID],[ProductID],[ParentProductID],[PricingTypeID],[Price])
     VALUES
           (@BrandID,@PriceListID,@ProdPriceChangedId,@ProductID,2,@ProdPriceChangedPrice)
end

set @ProdPriceChangedCode = 'BC23'
set @ProdPriceChangedPrice = 120.0
select @ProdPriceChangedId = ProductId from COMM_Products where ProductCode=@ProdPriceChangedCode

if not exists(select 1 from COMM_PriceModifierRules where ParentProductID = @ProductId and ProductID = @ProdPriceChangedId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[PriceListID],[ProductID],[ParentProductID],[PricingTypeID],[Price])
     VALUES
           (@BrandID,@PriceListID,@ProdPriceChangedId,@ProductID,2,@ProdPriceChangedPrice)
end

set @ProdPriceChangedCode = 'BF21'
set @ProdPriceChangedPrice = 160.0
select @ProdPriceChangedId = ProductId from COMM_Products where ProductCode=@ProdPriceChangedCode

if not exists(select 1 from COMM_PriceModifierRules where ParentProductID = @ProductId and ProductID = @ProdPriceChangedId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[PriceListID],[ProductID],[ParentProductID],[PricingTypeID],[Price])
     VALUES
           (@BrandID,@PriceListID,@ProdPriceChangedId,@ProductID,2,@ProdPriceChangedPrice)
end


------------------ COMM_ProductTechnorailCorrelationMappings ---------------------------- 

declare @BundleServerTechnorailArticleId int 
declare @ProductBundleCode varchar(50)
declare @ServerTypeProdId int
declare @ProductBundleId int
select @ServerTypeProdId = ProductId from COMM_Products where ProductCode = 'TS1'

set @BundleServerTechnorailArticleId = 7069
set @ProductBundleCode = 'BF20'
select @ProductBundleId = ProductId from COMM_Products where ProductCode=@ProductBundleCode

if @BundleServerTechnorailArticleId > 0 and not exists(select 1 from COMM_ProductTechnorailCorrelationMappings where MappingTypeID = 1 and ServerTypeProductID = @ServerTypeProdId and ServiceClassProductID = @ProductId and ProductID = @ProductBundleId)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailCorrelationMappings]
           ([MappingTypeID],[ServerTypeProductID],[ServiceClassProductID],[ProductID],[TechnorailID])
     VALUES
           (1,@ServerTypeProdId,@ProductId,@ProductBundleId,@BundleServerTechnorailArticleId)
end

set @BundleServerTechnorailArticleId = 7069
set @ProductBundleCode = 'BF21'
select @ProductBundleId = ProductId from COMM_Products where ProductCode=@ProductBundleCode

if @BundleServerTechnorailArticleId > 0 and not exists(select 1 from COMM_ProductTechnorailCorrelationMappings where MappingTypeID = 1 and ServerTypeProductID = @ServerTypeProdId and ServiceClassProductID = @ProductId and ProductID = @ProductBundleId)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailCorrelationMappings]
           ([MappingTypeID],[ServerTypeProductID],[ServiceClassProductID],[ProductID],[TechnorailID])
     VALUES
           (1,@ServerTypeProdId,@ProductId,@ProductBundleId,@BundleServerTechnorailArticleId)
end

set @BundleServerTechnorailArticleId = 7070
set @ProductBundleCode = 'BC23'
select @ProductBundleId = ProductId from COMM_Products where ProductCode=@ProductBundleCode

if @BundleServerTechnorailArticleId > 0 and not exists(select 1 from COMM_ProductTechnorailCorrelationMappings where MappingTypeID = 1 and ServerTypeProductID = @ServerTypeProdId and ServiceClassProductID = @ProductId and ProductID = @ProductBundleId)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailCorrelationMappings]
           ([MappingTypeID],[ServerTypeProductID],[ServiceClassProductID],[ProductID],[TechnorailID])
     VALUES
           (1,@ServerTypeProdId,@ProductId,@ProductBundleId,@BundleServerTechnorailArticleId)
end


------------------ COMM_BaseConfigurations ----------------------------
declare @BaseConfigurationId int
select @BaseConfigurationId = BaseConfigurationId from COMM_BaseConfigurations where BrandId = @BrandId and CategoryID = @ProductCategoryId and MainProductCode = @ProductCode

if @BaseConfigurationId is null
begin

	INSERT INTO [dbo].[COMM_BaseConfigurations]
        ([BrandID],[CategoryID],[Name],[DisplayName],[MainProductCode])
    VALUES
        (@BrandID,@ProductCategoryId,@ProductName,@ProductName,@ProductCode)

	SET @BaseConfigurationId = SCOPE_IDENTITY()
end


-------------- COMM_BaseConfigurationsProducts ------------------------
--Uguale agli addon su CatalogRules piu hard disk

insert into COMM_BaseConfigurationsProducts (BaseConfigurationId,ProductId,Quantity)
select @BaseConfigurationId,COMM_Products.ProductID,1
  from COMM_Products
 where not exists (select 1 from COMM_BaseConfigurationsProducts where COMM_BaseConfigurationsProducts.ProductId = COMM_Products.ProductID and COMM_BaseConfigurationsProducts.BaseConfigurationID = @BaseConfigurationId)
   and ProductCode in (
'HWNV26_22D',
'CPNV36_22D',
'RAMNV16_22D',
'CO11_22D',
'POWNV2_15A', 
'CR6_22D'
 )

insert into COMM_BaseConfigurationsProducts (BaseConfigurationId,ProductId,Quantity)
select @BaseConfigurationId,COMM_Products.ProductID,2
  from COMM_Products
 where not exists (select 1 from COMM_BaseConfigurationsProducts where COMM_BaseConfigurationsProducts.ProductId = COMM_Products.ProductID and COMM_BaseConfigurationsProducts.BaseConfigurationID = @BaseConfigurationId)
   and ProductCode in (
	'DI47_22D' )



--------------------------- ProductFeatures ---------------------------------------------
declare @UnitOfMeasurementUnitId int
declare @UnitOfMeasurementFlagId int
select @UnitOfMeasurementUnitId = UnitOfMeasurementId from COMM_UnitsOfMeasurement where Abbreviation = 'UNT'
select @UnitOfMeasurementFlagId = UnitOfMeasurementId from COMM_UnitsOfMeasurement where Abbreviation = 'FLG'

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'MAX_CPU')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'MAX_CPU','max cpu fisiche',@MAX_CPU,@UnitOfMeasurementUnitId)           
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'NUM_SOCKET')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'NUM_SOCKET','NUMERO SOCKET (Per calcolo licenze)',@NUM_SOCKET,@UnitOfMeasurementUnitId)           
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'HOT_SWAP_DISK')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'HOT_SWAP_DISK','dischi hot swap',@HOT_SWAP_DISK,@UnitOfMeasurementFlagId)           
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'MIN_DISK')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'MIN_DISK','min dischi (di tipo "DI") supportati',@MIN_DISK,@UnitOfMeasurementUnitId)           
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'MAX_DISK')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'MAX_DISK','max dischi (di tipo "DI") supportati',@MAX_DISK,@UnitOfMeasurementUnitId)           
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'NUM_CORE')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'NUM_CORE','NUMERO CORE (Per calcolo licenze)',@NUM_CORE,@UnitOfMeasurementUnitId)           
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'MIN_NUM_CORE_WIN2016')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'MIN_NUM_CORE_WIN2016','NUMERO CORE (Per calcolo licenze)',@MIN_NUM_CORE_WIN2016,@UnitOfMeasurementUnitId)           
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'NUM_CPU')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'NUM_CPU','NUMERO CPU (Per calcolo licenze)',@NUM_CPU,@UnitOfMeasurementUnitId)           
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'NUM_USB_PORT')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'NUM_USB_PORT','Numero porte usb disponibili',@NUM_USB_PORT,@UnitOfMeasurementUnitId)           
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'MIN_NUM_CORE_SQL_LICENSES')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'MIN_NUM_CORE_SQL_LICENSES','MINIMO NUMERO CORE (Per calcolo licenze)',@MIN_NUM_CORE_SQL_LICENSES,@UnitOfMeasurementUnitId)           
end

--------------------------- SetupFee ---------------------------------------------
if @SetupFee > 0 --and not exists (select 1 from COMM_Discounts where DiscountCode = concat('SETUPFEE_',@ProductCode))
begin

  declare @ProductIdDiscount int = null;

  select @ProductIdDiscount = ProductId from Comm_Products where ProductCode = 'COSTO_ATTIVAZIONE_DCSERVICE'

  IF NOT EXISTS (select 1 from [ArubaCommSys].[dbo].[COMM_Discounts] where DiscountCode = concat('SETUPFEE_',@ProductCode) 
																		   and PriceListID = @PriceListID 
																		   and ProductId = @ProductId 
																		   and PricingTypeID = 2 
																		   and ProductIdDiscount = @ProductIdDiscount)
  BEGIN

	  insert into [ArubaCommSys].[dbo].[COMM_Discounts] (DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, FromDuration, ToDuration, Discount, BehaviourType, ApplyDuration, ApplyQuantity, ValidityBeginUtc, ApplyToOrder, ProductIdDiscount)
	  values (
	  --DiscountCode						DiscountDescription																				
		concat('SETUPFEE_',@ProductCode), 	concat(concat(concat('Costo di attivazione "Setup Fee" per ', @ProductCategoryCode), '  '), @ProductName),		
	
	  --BrandID		PriceListID	 	ProductID		PricingTypeID	
		@BrandId,	@PriceListID, 	@ProductId,		2,	
	
	  --FromDuration			ToDuration				Discount		BehaviourType				
		@SetupFeeFromMonth,		@SetupFeeToMonth,		-@SetupFee,			1,	

	 --ApplyDuration	ApplyQuantity	ValidityBeginUtc	ApplyToOrder	ProductIdDiscount
			1,				1,			@SetupFeeStartValidity,			0,			@ProductIdDiscount
	  )
  END
  ELSE
  BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_Discounts] Set FromDuration = @SetupFeeFromMonth
														 , ToDuration = @SetupFeeToMonth
														 , Discount = -@SetupFee
														 , ValidityBeginUtc = @SetupFeeStartValidity
		WHERE DiscountCode = concat('SETUPFEE_',@ProductCode) 
							 and PriceListID = @PriceListID 
							 and ProductId = @ProductId 
							 and PricingTypeID = 2 
							 and ProductIdDiscount = @ProductIdDiscount;
  END
end

--Rollback