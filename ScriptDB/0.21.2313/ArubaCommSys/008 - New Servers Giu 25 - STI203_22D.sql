use ArubaCommSys

--Begin Transaction

declare @ProductArticleId int = 7687 
declare @ProductCode varchar(50) = 'STI203_22D'
declare @ProductName nvarchar(128) = 'ST - I203'
declare @ProductCategoryCode nvarchar(128) = 'STORAGE'
declare @PriceListCode varchar(50) = 'DCSERVICE_22D'
declare @Price decimal(18,2) = 210.90

declare @SetupFee decimal(18,2) = 99.90
declare @SetupFeeFromMonth int = 1
declare @SetupFeeToMonth int = 5
DECLARE @SetupFeeStartValidity DATETIME = GETUTCDATE();

declare @HOT_SWAP_DISK nvarchar(128) = 'si'
declare @MAX_CPU nvarchar(128) = '1'
declare @MAX_DISK nvarchar(128) = '12'
declare @MIN_DISK nvarchar(128) = '2'
declare @MIN_NUM_CORE_SQL_LICENSES nvarchar(128) = '16'
declare @MIN_NUM_CORE_WIN2016 nvarchar(128) = '16'
declare @NUM_CORE nvarchar(128) = '16'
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


-------------------------------------------------------------------------------------------------------------------
-- Cambiare da qui con i valori corretti per il server che si sta aggiungendo
-------------------------------------------------------------------------------------------------------------------



-------------------------------------------------------------------------------------------------------------------
-- addon prodotti : 
-- Qui vanno tutti i prodotti con quantità inclusa, esclusi i dischi
-------------------------------------------------------------------------------------------------------------------

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select COMM_Products.ProductID,@ProductID,2,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = COMM_Products.ProductID and COMM_CatalogRules.ProductBID = @ProductID and CatalogRuleTypeID = 2)
   and ProductCode in (
'HWNV50_22D',
'CPNV60_22D',
'RAMNV40_22D',
'CO20_22D',
'POWNV2_15A', 
'CR10_22D'
 )


-------------------------------------------------------------------------------------------------------------------
-- Incompatibile con prodotti
-- Qui vanno tutti i prodotti che non sono compatibili con il server e che non devono essere
-- visti nelle selezioni del carrello
-------------------------------------------------------------------------------------------------------------------

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select COMM_Products.ProductID,@ProductID,3,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = COMM_Products.ProductID and COMM_CatalogRules.ProductBID = @ProductID and CatalogRuleTypeID = 3)
   and ProductCode in (
'BC20', 'BC21', 'BC22',                                                             -- banda
'CO10_22D','CO11_22D',                                                              -- controller
'CP61_22D','CP62_22D','CP63_22D','CP64_22D','CP65_22D', 'CP66_22D','CP67_22D',		-- cpu di base
'CP68_22D',
'CPNV25_22D','CPNV26_22D','CPNV27_22D','CPNV28_22D',                                -- cpu upgrade
'CR5_22D','CR6_22D', 'CR7_22D','CR8_22D', 'CR9_22D',                                -- interfaccia di gestione
'DE5_22D',																			-- USB
'DI40_22D', 'DI41_22D','DI42_22D','DI46_22D',										-- disco
'DI51_22D','DI52_22D','DI53_22D', 'DI54_22D','DI57_22D',
'MR20_22D','MR21_22D', 'MR22_22D', 'MR23_22D', 'MR24_22D', 'MR25_22D', 'MR26_22D',  -- ram di base
'MR27_22D', 'MR28_22D','MR32_22D','MR38_22D','MR39_22D','MR40_22D','MR41_22D',
'MR42_22D','MR43_22D','MR44_22D','MR45_22D','MR46_22D','MR47_22D','MR48_22D',
'MR49_22D','MR50_22D','MR51_22D','MR52_22D','MR53_22D','MR54_22D','MR56_22D',
'MR57_22D','MR58_22D',
'RAMNV8_22D', 'RAMNV9_22D', 'MR30_22D', 'MR31_22D',                                 -- ram upgrade
'NE10_22D','NE11_22D','NE12_22D','NE13_22D',										-- schede di rete aggiuntive
'OSW1_19A', 'OSW2_19A',                                                             -- OS
'OS14_22D','OS24_22D','OS25_22D','OSW3_19A','OSW4_19A',
'HO2_22C','HO3_22C',
'BF2bis_H','BF4_H','BF3bis_H','BF5_H',                                              -- banda flat (resi incompatibili vecchi prodotti ip con i nuovi server)
'BC10bis_H','BC11_H','BC12_H','BC13_H','BC14_H'                                     -- banda consumo (resi incompatibili vecchi prodotti ip con i nuovi server)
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



-------------------------------------------------------------------------------------------------------------------
-- PriceModifierRules
-- regole di modifica dei prezzi specifici per questo server e differenti dal prezzo del listino
-- per es. la BF20 è spesso 0 , quando nel listino è 
-------------------------------------------------------------------------------------------------------------------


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



-------------------------------------------------------------------------------------------------------------------
-- Correlazioni della banda con i relativi bundle, 
-- BundleServerTechnorailArticleId deve essere 0 fin quando non si ha l'articolo creato su technorail
-------------------------------------------------------------------------------------------------------------------


------------------ COMM_ProductTechnorailCorrelationMappings ---------------------------- 

declare @BundleServerTechnorailArticleId int 
declare @ProductBundleCode varchar(50)
declare @ServerTypeProdId int
declare @ProductBundleId int
select @ServerTypeProdId = ProductId from COMM_Products where ProductCode = 'TS1'


set @BundleServerTechnorailArticleId = 7688
set @ProductBundleCode = 'BF20'
select @ProductBundleId = ProductId from COMM_Products where ProductCode=@ProductBundleCode

if @BundleServerTechnorailArticleId > 0 and not exists(select 1 from COMM_ProductTechnorailCorrelationMappings where MappingTypeID = 1 and ServerTypeProductID = @ServerTypeProdId and ServiceClassProductID = @ProductId and ProductID = @ProductBundleId)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailCorrelationMappings]
           ([MappingTypeID],[ServerTypeProductID],[ServiceClassProductID],[ProductID],[TechnorailID])
     VALUES
           (1,@ServerTypeProdId,@ProductId,@ProductBundleId,@BundleServerTechnorailArticleId)
end

-------------------------------------------------------------------------------------------------------------------

set @BundleServerTechnorailArticleId = 7688
set @ProductBundleCode = 'BF21'
select @ProductBundleId = ProductId from COMM_Products where ProductCode=@ProductBundleCode

if @BundleServerTechnorailArticleId > 0 and not exists(select 1 from COMM_ProductTechnorailCorrelationMappings where MappingTypeID = 1 and ServerTypeProductID = @ServerTypeProdId and ServiceClassProductID = @ProductId and ProductID = @ProductBundleId)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailCorrelationMappings]
           ([MappingTypeID],[ServerTypeProductID],[ServiceClassProductID],[ProductID],[TechnorailID])
     VALUES
           (1,@ServerTypeProdId,@ProductId,@ProductBundleId,@BundleServerTechnorailArticleId)
end

-------------------------------------------------------------------------------------------------------------------

set @BundleServerTechnorailArticleId = 7688
set @ProductBundleCode = 'BF22'
select @ProductBundleId = ProductId from COMM_Products where ProductCode=@ProductBundleCode

if @BundleServerTechnorailArticleId > 0 and not exists(select 1 from COMM_ProductTechnorailCorrelationMappings where MappingTypeID = 1 and ServerTypeProductID = @ServerTypeProdId and ServiceClassProductID = @ProductId and ProductID = @ProductBundleId)
begin

      INSERT INTO [dbo].[COMM_ProductTechnorailCorrelationMappings]
           ([MappingTypeID],[ServerTypeProductID],[ServiceClassProductID],[ProductID],[TechnorailID])
     VALUES
           (1,@ServerTypeProdId,@ProductId,@ProductBundleId,@BundleServerTechnorailArticleId)
end

-------------------------------------------------------------------------------------------------------------------

set @BundleServerTechnorailArticleId = 7689
set @ProductBundleCode = 'BC23'
select @ProductBundleId = ProductId from COMM_Products where ProductCode=@ProductBundleCode

if @BundleServerTechnorailArticleId > 0 and not exists(select 1 from COMM_ProductTechnorailCorrelationMappings where MappingTypeID = 1 and ServerTypeProductID = @ServerTypeProdId and ServiceClassProductID = @ProductId and ProductID = @ProductBundleId)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailCorrelationMappings]
           ([MappingTypeID],[ServerTypeProductID],[ServiceClassProductID],[ProductID],[TechnorailID])
     VALUES
           (1,@ServerTypeProdId,@ProductId,@ProductBundleId,@BundleServerTechnorailArticleId)
end

-------------------------------------------------------------------------------------------------------------------

set @BundleServerTechnorailArticleId = 7689
set @ProductBundleCode = 'BC24'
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


-------------------------------------------------------------------------------------------------------------------
-- Configurazioni base con quantità inclusa (compresi i dischi), 
-- deve trovarsi ogni sezione che ha un numero diverso di quntità inclusa,
-- quindi ci sarà sicuramente la sezione 1 , e poi altre per es. con 2 o 4 
-- a secondo delle quantità incluse volute per il nuovo server.
-- Per ogni quantità si specifica quali codici hanno quella quantità inclusa
-- select @BaseConfigurationId,COMM_Products.ProductID, 1  <<--  
-------------------------------------------------------------------------------------------------------------------


-------------- COMM_BaseConfigurationsProducts ------------------------
--Uguale agli addon su CatalogRules piu hard disk

insert into COMM_BaseConfigurationsProducts (BaseConfigurationId,ProductId,Quantity)
select @BaseConfigurationId,COMM_Products.ProductID,1
  from COMM_Products
 where not exists (select 1 from COMM_BaseConfigurationsProducts where COMM_BaseConfigurationsProducts.ProductId = COMM_Products.ProductID and COMM_BaseConfigurationsProducts.BaseConfigurationID = @BaseConfigurationId)
   and ProductCode in (
'HWNV50_22D',
'CPNV60_22D',
'RAMNV40_22D',
'CO20_22D',
'CR10_22D'
 )

-------------------------------------------------------------------------------------------------------------------
 
insert into COMM_BaseConfigurationsProducts (BaseConfigurationId,ProductId,Quantity)
select @BaseConfigurationId,COMM_Products.ProductID,2
  from COMM_Products
 where not exists (select 1 from COMM_BaseConfigurationsProducts where COMM_BaseConfigurationsProducts.ProductId = COMM_Products.ProductID and COMM_BaseConfigurationsProducts.BaseConfigurationID = @BaseConfigurationId)
   and ProductCode in (
    'POWNV2_15A'
)

-------------------------------------------------------------------------------------------------------------------
 
insert into COMM_BaseConfigurationsProducts (BaseConfigurationId,ProductId,Quantity)
select @BaseConfigurationId,COMM_Products.ProductID,4
  from COMM_Products
 where not exists (select 1 from COMM_BaseConfigurationsProducts where COMM_BaseConfigurationsProducts.ProductId = COMM_Products.ProductID and COMM_BaseConfigurationsProducts.BaseConfigurationID = @BaseConfigurationId)
   and ProductCode in (
	'DI44_22D'
)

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
		@BrandId,	@PriceListID, 	@ProductId,			2,	
	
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