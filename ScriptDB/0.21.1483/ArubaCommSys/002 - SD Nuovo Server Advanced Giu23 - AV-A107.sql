use ArubaCommSys

--Begin Transaction
declare @TechnorailArticleId int = 6390
declare @BundleFlatTechnorailArticleId int = 6391
declare @BundleConsumoTechnorailArticleId int = 6392
declare @ProductCode varchar(50) = 'AVA107_22D'
declare @ProductName nvarchar(128) = 'AV - A107'
declare @ProductCategoryCode nvarchar(128) = 'ADVANCED' 
declare @PriceListCode varchar(50) = 'DCSERVICE_22D'
declare @Price decimal(18,2) = 114.90 

declare @SetupFee decimal(18,2) = 59.90 
declare @SetupFeeFromMonth int = 1
declare @SetupFeeToMonth int = 5

declare @HOT_SWAP_DISK nvarchar(128) = 'no'
declare @MAX_CPU nvarchar(128) = '1'
declare @MAX_DISK nvarchar(128) = '6'
declare @MIN_DISK nvarchar(128) = '2'
declare @MIN_NUM_CORE_SQL_LICENSES nvarchar(128) = '4'
declare @MIN_NUM_CORE_WIN2016 nvarchar(128) = '12'
declare @NUM_CORE nvarchar(128) = '12'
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



print CHAR(13) + CHAR(13) + CHAR(13) + CHAR(13)
print '--------------------------------------------------------------------------------------------------------------------------------'
print 'INSERIMENTO NUOVO SERVER  ' +  @ProductName + ' - ' + @ProductCode
print '--------------------------------------------------------------------------------------------------------------------------------'


------------------------ inserimento prodotto ----------------------------------------------------------------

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

	print 'server inserito. id=' + cast (@ProductId as nvarchar(50))
end
else
begin
	update COMM_products
	   set Name = @ProductName
	where ProductID = @ProductId
	
	print 'server già presente nel db: id=' + cast (@ProductId as nvarchar(50))
end


------------------------- inserimento pricelistelements -------------------------------------------------------
declare @PriceListElementId int
select @PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListID = @PriceListID and ProductID = @ProductId and PricingTypeID = 2

if @PriceListElementId is null 
begin
	
	INSERT INTO [dbo].[COMM_PriceListElements]
        ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy])
	VALUES (@Price,12,1,@PeriodTypeId,2,@ProductID,1,@PriceListID,GETUTCDATE(),'system')
	
	SET @PriceListElementId  = SCOPE_IDENTITY()

	print 'pricelistelement inserita. id=' + cast (@PriceListElementId as nvarchar(50))

end
else
begin
	update [COMM_PriceListElements] 
	   set Price = @Price
	 where PriceListElementID = @PriceListElementId

	 print 'pricelistelement già presente nel db: id=' + cast (@PriceListElementId as nvarchar(50))
end



------------------------ inserimento in technorail-single-mappings ---------------------------------------------
print CHAR(13) + CHAR(13)
print 'INSERIMENTO TECHNORAIL MAPPINGS:'

if @TechnorailArticleId > 0 
begin

	if not exists (select 1 from COMM_ProductTechnorailSingleMappings where ProductID = @ProductID and MappingTypeID = 1)
	begin

		INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
			   ([MappingTypeID]
			   ,[ProductID]
			   ,[TechnorailID]
			   ,[IDVarianteArticolo_Technorail])
		 VALUES
			   (1
			   ,@ProductID
			   ,@TechnorailArticleId
			   ,null)
			   
		print 'mapping technorail di tipo 1 inserita.'
	end
	else
	begin
		update COMM_ProductTechnorailSingleMappings
		   set TechnorailID = @TechnorailArticleId
		 where ProductID = @ProductID and MappingTypeID = 1
		 
		print 'mapping technorail di tipo 1 aggiornata.'
	end

	if not exists (select 1 from COMM_ProductTechnorailSingleMappings where ProductID = @ProductID and MappingTypeID = 2)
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
			   
		print 'mapping technorail di tipo 2 con la tipologia di elemento "Class" inserita.'
	end


	if not exists (select 1 from COMM_ProductTechnorailSingleMappings where ProductID = @ProductID and MappingTypeID = 3)
	begin

		INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
			   ([MappingTypeID]
			   ,[ProductID]
			   ,[TechnorailID]
			   ,[IDVarianteArticolo_Technorail])
		 VALUES
			   (3
			   ,@ProductID
			   ,@TechnorailArticleId
			   ,null)
			   
		print 'mapping technorail di tipo 3 inserita.'
	end
	else
	begin
		update COMM_ProductTechnorailSingleMappings
		   set TechnorailID = @TechnorailArticleId
		 where ProductID = @ProductID and MappingTypeID = 3
		 
		print 'mapping technorail di tipo 3 aggiornata.'
	end
end	
else
begin
	print 'id articolo technorail non impostato!'
end


--------------------------- root e addon ---------------------------------------------
declare @InsertedRows int = 0;

print CHAR(13) + CHAR(13)
print 'INSERIMENTO ROOT:'

if not exists(select 1 from [COMM_CatalogRules] where ProductAID = @ProductId and CatalogRuleTypeID = 1)
begin
	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID],[CatalogRuleTypeID],[BrandID],[Locked]) 
	VALUES (@ProductId,1,@BrandId,0)
	
	SELECT @InsertedRows=@@ROWCOUNT
end

--log
if @InsertedRows > 0 
begin
	print 'nuovo server inserito come root'
end
else
begin
	print 'nessuna operazione eseguita'
end

--addon prodotti (inserisce i prodotti inclusi nell'offerta base come addon del server)
print CHAR(13) + CHAR(13)
print 'INSERIMENTO ADDON:'

--log
SET @InsertedRows=0
SET @InsertedRows = (select count(*) from COMM_Products where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = COMM_Products.ProductID and COMM_CatalogRules.ProductBID = @ProductID and CatalogRuleTypeID = 2) and ProductCode in (
'HWNV23_22D',
'CPNV33_22D',
'RAMNV13_22D',
'CO15_22D'
 ))

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select COMM_Products.ProductID,@ProductID,2,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = COMM_Products.ProductID and COMM_CatalogRules.ProductBID = @ProductID and CatalogRuleTypeID = 2)
   and ProductCode in (
'HWNV23_22D',
'CPNV33_22D',
'RAMNV13_22D',
'CO15_22D'
 )

--log
if @InsertedRows > 0 
begin
	print 'addon inseriti: ' + cast(@InsertedRows  as nvarchar(50))
end
else
begin
	print 'nessuna operazione eseguita'
end

--------------------------- Vincoli sulle qt di prodotto ---------------------------------------------

--hdd  (inserisce la regola che vincola le qt che è possibile acquistare rispetto alla categoria HDD)
print CHAR(13) + CHAR(13)
print 'INSERIMENTO VINCOLI SULLE QT DELLA CATEGORIA HDD:'

declare @HdProductCategoryId int
select @HdProductCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'HDD'

if not exists(select 1 from [COMM_CatalogRules] where ProductBID = @ProductId and CatalogRuleTypeID = 2 and ProductCategoryAID = @HdProductCategoryId)
begin
	INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])
     VALUES
		   (null,@ProductId,2,@BrandId,@HdProductCategoryId,null,@MIN_DISK,@MAX_DISK,'Aruba.Common.Extensions.DedicatedServerCustomCatalogRules.Rules.DiskRule',0)
	print 'regola di vincolo qt inserita'
end
else
begin
	print 'nessuna operazione eseguita'
end

print CHAR(13) + CHAR(13)
print 'INSERIMENTO VINCOLI SULLE QT DEL PRODOTTO HDD DI54_22D:'

declare @HdProductId int
select @HdProductId = ProductId from COMM_Products where ProductCode = 'DI53_22D'

if not exists(select 1 from [COMM_CatalogRules] where ProductBID = @ProductId and CatalogRuleTypeID = 2 and ProductAID = @HdProductId)
begin
	INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])
     VALUES
		   (@HdProductId,@ProductId,2,@BrandId,null,null,@MIN_DISK,@MIN_DISK,NULL,0)
	print 'regola di vincolo qt inserita'
end
else
begin
	print 'nessuna operazione eseguita'
end

--------------------------- Incompatibilità con prodotti ---------------------------------------------
print CHAR(13) + CHAR(13)
print 'INSERIMENTO INCOMPATIBILITA'':'

--server location
declare @serverlocation nvarchar(1000) = '''LOC1'',''LOC2'','

--processori
declare @processori nvarchar(1000) = '''CP61_22D'', ''CP62_22D'', ''CP63_22D'',''CP64_22D'',''CP65_22D'',''CP66_22D'',''CPNV25_22D'',''CPNV26_22D'',''CPNV27_22D'',''CPNV28_22D'',''CPNV29_22D'',''CPNV31_22D'',''CPNV30_22D'','

--ram
declare @ram nvarchar(1000) = '''RAMNV8_22D'',''RAMNV9_22D'',''RAMNV10_22D'',''RAMNV11_22D'',''MR20_22D'',''MR21_22D'',''MR22_22D'',''MR23_22D'',''MR24_22D'',''MR25_22D'',''MR26_22D'',''MR27_22D'',''MR28_22D'',''MR30_22D'',''MR31_22D'','

--dischi
declare @dischi nvarchar(1000) = '''DI40_22D'',''DI41_22D'',''DI42_22D'',''DI46_22D'',''DI47_22D'',''DI50_22D'',''DI51_22D'',''DI52_22D'',''DI54_22D'','

--controller dischi
declare @controllerdischi nvarchar(1000) = '''CO10_22D'',''CO11_22D'',''CO12_22D'','

--memorie esterne
declare @memorieesterne nvarchar(1000) = ''

--schede di rete
declare @schededirete nvarchar(1000) = '''NE10_22D'',''NE11_22D'','

--indirizzi ip
declare @indirizziip nvarchar(1000) = ''

--firewall
declare @firewall nvarchar(1000) = ''

--switch
declare @switch nvarchar(1000) = '''SW10_22D'',''SW11_22D'',''SW12_22D'','

--kvm controller
declare @kvmcontroller nvarchar(1000) = '''CR5_22D'',''CR6_22D'','

--connettività
declare @connettivita nvarchar(1000) = '''BC13'',''BC20'',''BC21'',''BC22'',''BC23'',''BC24'',''BF5'',''BF21'',''BF22'','

--sistemi operativi
declare @sistemioperativi nvarchar(1000) = '''OSW1_19A'',''OSW2_19A'',''OSW3_19A'',''OSW4_19A'',''OS1_22B'','

--db sql server
declare @sqlserver nvarchar(1000) = ''

--housing
declare @housing nvarchar(1000) = '''HO2_22C'',''HO3_22C'',''BF2bis_H'',''BF4_H'',''BF3bis_H'',''BF5_H'',''BC10bis_H'',''BC11_H'',''BC12_H'',''BC13_H'',''BC14_H''' --resi incompatibili vecchi prodotti ip (ancora validi per gli housing) con i nuovi server


--log
SET @InsertedRows=0

declare @SQL1CHECK NVARCHAR(max) = 'SET @InsertedRows_ = (select count(*) from COMM_Products where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = COMM_Products.ProductID and COMM_CatalogRules.ProductBID = ' + cast(@ProductID as nvarchar(30)) + ' and CatalogRuleTypeID = 3)
   and ProductCode in (' + 
	@serverlocation + @processori + @ram + @dischi + @controllerdischi + @memorieesterne + @schededirete + @indirizziip + @firewall + @switch + @kvmcontroller + @connettivita + @sistemioperativi + @sqlserver + @housing
	+ '))'

exec sp_executesql @SQL1CHECK, N'@InsertedRows_ int OUTPUT', @InsertedRows_ = @InsertedRows OUTPUT
--log


declare @SQL1INSERT NVARCHAR(max) = 'INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select COMM_Products.ProductID,' + cast(@ProductID as nvarchar(30)) + ',3, ' + cast(@BrandId as nvarchar(30)) + ',null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = COMM_Products.ProductID and COMM_CatalogRules.ProductBID = ' + cast(@ProductID as nvarchar(30)) + ' and CatalogRuleTypeID = 3)
   and ProductCode in (' + 
	@serverlocation + @processori + @ram + @dischi + @controllerdischi + @memorieesterne + @schededirete + @indirizziip + @firewall + @switch + @kvmcontroller + @connettivita + @sistemioperativi + @sqlserver + @housing
  + ')'

exec sp_executesql @SQL1INSERT


--log
if @InsertedRows > 0 
begin
	print 'regole di incompatibilità inserite: ' + cast(@InsertedRows  as nvarchar(50))
end
else
begin
	print 'nessuna operazione eseguita'
end


--------------------------------- Discounts ----------------------------------------------
print CHAR(13) + CHAR(13)
print 'INSERIMENTO SCONTI:'

declare @DiscountCode varchar(50) 

SET @InsertedRows=0

set @DiscountCode = '1MONTHFREE_'+@ProductCode+'_22D-FIRST'
if not exists(select 1 from COMM_Discounts where discountCode=@DiscountCode)
begin
	INSERT INTO [dbo].[COMM_Discounts]
				([DiscountCode],[DiscountDescription],[BrandID],[PriceListID],[ProductID],[PricingTypeID],[FromDuration],[BehaviourType],[ProductIdDiscount],[ValidityBeginUtc],[AddDuration],[ApplyToOrder])
		 VALUES (@DiscountCode, 'Offerta Dc Service 1 mese gratis '+@ProductCode, @BrandID, @PriceListId, @ProductId,2,12,1,@DiscountProductId,GETUTCDATE(),1,1)
	SELECT @InsertedRows=@@ROWCOUNT		 
	
	print 'inserito sconto ' + @DiscountCode
end     

set @DiscountCode = '1MONTHFREE_'+@ProductCode+'_22D-RENEW'
if not exists(select 1 from COMM_Discounts where discountCode=@DiscountCode)
begin
	INSERT INTO [dbo].[COMM_Discounts]
				([DiscountCode],[DiscountDescription],[BrandID],[PriceListID],[ProductID],[PricingTypeID],[FromDuration],[BehaviourType],[ProductIdDiscount],[ValidityBeginUtc],[AddDuration],[ApplyToOrder])
		 VALUES (@DiscountCode, 'Offerta Dc Service 1 mese gratis '+@ProductCode, @BrandID, @PriceListId, @ProductId,3,12,1,@DiscountProductId,GETUTCDATE(),1,1)
	SELECT @InsertedRows=@@ROWCOUNT		 	

	print 'inserito sconto ' + @DiscountCode	
end 

if @InsertedRows = 0 
begin
	print 'nessuna operazione eseguita'
end


--------------------------- PriceModifierRules ---------------------------------------------
print CHAR(13) + CHAR(13)
print 'INSERIMENTO PRICE-MODIFIERS-RULES:'

declare @ProdPriceChangedId int
declare @ProdPriceChangedCode varchar(50)
declare @ProdPriceChangedPrice decimal(18,2)


set @ProdPriceChangedCode = 'BF20'
set @ProdPriceChangedPrice = 0
select @ProdPriceChangedId = ProductId from COMM_Products where ProductCode=@ProdPriceChangedCode

SET @InsertedRows=0
if not exists(select 1 from COMM_PriceModifierRules where ParentProductID = @ProductId and ProductID = @ProdPriceChangedId)
begin
	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID],[PriceListID],[ProductID],[ParentProductID],[PricingTypeID],[Price])
     VALUES
           (@BrandID,@PriceListID,@ProdPriceChangedId,@ProductID,2,@ProdPriceChangedPrice)
	
	SELECT @InsertedRows=@@ROWCOUNT
end

--log
if @InsertedRows > 0 
begin
	print 'price modifier rule per BF20 inserita.'
end
else
begin
	print 'nessuna operazione eseguita'
end


------------------ COMM_ProductTechnorailCorrelationMappings ----------------------------
print CHAR(13) + CHAR(13)
print 'INSERIMENTO PRODUCT-TECHNORAIL-CORRELATION-MAPPINGS:'

declare @ProductBundleCode varchar(50)
declare @ServerTypeProdId int
declare @ProductBundleId int
select @ServerTypeProdId = ProductId from COMM_Products where ProductCode = 'TS1'

set @ProductBundleCode = 'BF20'
select @ProductBundleId = ProductId from COMM_Products where ProductCode=@ProductBundleCode

SET @InsertedRows=0
if @BundleFlatTechnorailArticleId > 0 and not exists(select 1 from COMM_ProductTechnorailCorrelationMappings where MappingTypeID = 1 and ServerTypeProductID = @ServerTypeProdId and ServiceClassProductID = @ProductId and ProductID = @ProductBundleId)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailCorrelationMappings]
           ([MappingTypeID],[ServerTypeProductID],[ServiceClassProductID],[ProductID],[TechnorailID])
     VALUES
           (1,@ServerTypeProdId,@ProductId,@ProductBundleId,@BundleFlatTechnorailArticleId)
		   
	SELECT @InsertedRows=@@ROWCOUNT
end

--log
if @InsertedRows > 0 
begin
	print 'mapping con bundle technorail inserita.'
end
else
begin
	print 'nessuna operazione eseguita'
end


------------------ COMM_BaseConfigurations ----------------------------
print CHAR(13) + CHAR(13)
print 'INSERIMENTO BASE-CONFIGURATIONS:'

declare @BaseConfigurationId int
select @BaseConfigurationId = BaseConfigurationId from COMM_BaseConfigurations where BrandId = @BrandId and CategoryID = @ProductCategoryId and MainProductCode = @ProductCode

SET @InsertedRows=0
if @BaseConfigurationId is null
begin

	INSERT INTO [dbo].[COMM_BaseConfigurations]
        ([BrandID],[CategoryID],[Name],[DisplayName],[MainProductCode])
    VALUES
        (@BrandID,@ProductCategoryId,@ProductName,@ProductName,@ProductCode)

	SET @BaseConfigurationId = SCOPE_IDENTITY()
	SELECT @InsertedRows=@@ROWCOUNT
end

--log
if @InsertedRows > 0 
begin
	print 'configurazione di base inserita.'
end
else
begin
	print 'nessuna operazione eseguita'
end


-------------- COMM_BaseConfigurationsProducts ------------------------
print CHAR(13) + CHAR(13)
print 'INSERIMENTO BASE-CONFIGURATIONS-PRODUCTS:'

--log
SET @InsertedRows=0
SET @InsertedRows = (select count(*) from COMM_Products where not exists (select 1 from COMM_BaseConfigurationsProducts where COMM_BaseConfigurationsProducts.ProductId = COMM_Products.ProductID and COMM_BaseConfigurationsProducts.BaseConfigurationID = @BaseConfigurationId)
   and ProductCode in (
'HWNV23_22D',
'CPNV33_22D',
'RAMNV13_22D',
'CO15_22D',
'DI53_22D'))
--log

--inserimento prodotti addon alla configurazione di base (uguale agli addon su CatalogRules piu hard disk)
insert into COMM_BaseConfigurationsProducts (BaseConfigurationId,ProductId,Quantity)
select @BaseConfigurationId,COMM_Products.ProductID,1
  from COMM_Products
 where not exists (select 1 from COMM_BaseConfigurationsProducts where COMM_BaseConfigurationsProducts.ProductId = COMM_Products.ProductID and COMM_BaseConfigurationsProducts.BaseConfigurationID = @BaseConfigurationId)
   and ProductCode in (
'HWNV23_22D',
'CPNV33_22D',
'RAMNV13_22D',
'CO15_22D')

insert into COMM_BaseConfigurationsProducts (BaseConfigurationId,ProductId,Quantity)
select @BaseConfigurationId,COMM_Products.ProductID,2
  from COMM_Products
 where not exists (select 1 from COMM_BaseConfigurationsProducts where COMM_BaseConfigurationsProducts.ProductId = COMM_Products.ProductID and COMM_BaseConfigurationsProducts.BaseConfigurationID = @BaseConfigurationId)
   and ProductCode in (
	'DI53_22D' 
 )

--log
if @InsertedRows > 0 
begin
	print 'addon inseriti come prodotti della configurazione di base: ' + cast(@InsertedRows  as nvarchar(50))
end
else
begin
	print 'nessuna operazione eseguita'
end   

--------------------------- ProductFeatures ---------------------------------------------
print CHAR(13) + CHAR(13)
print 'INSERIMENTO PRODUCTS FEATURES:'

declare @UnitOfMeasurementUnitId int
declare @UnitOfMeasurementFlagId int
select @UnitOfMeasurementUnitId = UnitOfMeasurementId from COMM_UnitsOfMeasurement where Abbreviation = 'UNT'
select @UnitOfMeasurementFlagId = UnitOfMeasurementId from COMM_UnitsOfMeasurement where Abbreviation = 'FLG'

SET @InsertedRows=0
if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'MAX_CPU')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'MAX_CPU','max cpu fisiche',@MAX_CPU,@UnitOfMeasurementUnitId)           
	SELECT @InsertedRows= @InsertedRows + @@ROWCOUNT
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'NUM_SOCKET')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'NUM_SOCKET','NUMERO SOCKET (Per calcolo licenze)',@NUM_SOCKET,@UnitOfMeasurementUnitId)           
	SELECT @InsertedRows= @InsertedRows + @@ROWCOUNT
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'HOT_SWAP_DISK')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'HOT_SWAP_DISK','dischi hot swap',@HOT_SWAP_DISK,@UnitOfMeasurementFlagId)           
	SELECT @InsertedRows= @InsertedRows + @@ROWCOUNT
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'MIN_DISK')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'MIN_DISK','min dischi (di tipo "DI") supportati',@MIN_DISK,@UnitOfMeasurementUnitId)           
	SELECT @InsertedRows= @InsertedRows + @@ROWCOUNT
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'MAX_DISK')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'MAX_DISK','max dischi (di tipo "DI") supportati',@MAX_DISK,@UnitOfMeasurementUnitId)           
	SELECT @InsertedRows= @InsertedRows + @@ROWCOUNT
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'NUM_CORE')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'NUM_CORE','NUMERO CORE (Per calcolo licenze)',@NUM_CORE,@UnitOfMeasurementUnitId)           
	SELECT @InsertedRows= @InsertedRows + @@ROWCOUNT
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'MIN_NUM_CORE_WIN2016')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'MIN_NUM_CORE_WIN2016','NUMERO CORE (Per calcolo licenze)',@MIN_NUM_CORE_WIN2016,@UnitOfMeasurementUnitId)           
	SELECT @InsertedRows= @InsertedRows + @@ROWCOUNT
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'NUM_CPU')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'NUM_CPU','NUMERO CPU (Per calcolo licenze)',@NUM_CPU,@UnitOfMeasurementUnitId)
	SELECT @InsertedRows= @InsertedRows + @@ROWCOUNT
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'NUM_USB_PORT')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'NUM_USB_PORT','Numero porte usb disponibili',@NUM_USB_PORT,@UnitOfMeasurementUnitId)           
	SELECT @InsertedRows= @InsertedRows + @@ROWCOUNT
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'MIN_NUM_CORE_SQL_LICENSES')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'MIN_NUM_CORE_SQL_LICENSES','MINIMO NUMERO CORE (Per calcolo licenze)',@MIN_NUM_CORE_SQL_LICENSES,@UnitOfMeasurementUnitId)           
	SELECT @InsertedRows= @InsertedRows + @@ROWCOUNT
end

--log
if @InsertedRows > 0 
begin
	print 'products features inserite: ' + cast(@InsertedRows  as nvarchar(50))
end
else
begin
	print 'nessuna operazione eseguita'
end


--------------------------- SetupFee ---------------------------------------------
print CHAR(13) + CHAR(13)
print 'INSERIMENTO SETUP-FEE:'

SET @InsertedRows=0

declare @SetupFeeId INT = NULL 
select @SetupFeeId = DiscountID from COMM_Discounts where DiscountCode = concat('SETUPFEE_',@ProductCode)

if @SetupFee > 0 and @SetupFeeId is null
begin

  declare @ProductIdDiscount int = null;
  select @ProductIdDiscount = ProductId from Comm_Products where ProductCode = 'COSTO_ATTIVAZIONE_DCSERVICE'

  insert into [ArubaCommSys].[dbo].[COMM_Discounts] (DiscountCode, DiscountDescription, BrandID, PriceListID, ProductID, PricingTypeID, FromDuration, ToDuration, Discount, BehaviourType, ApplyDuration, ApplyQuantity, ValidityBeginUtc, ApplyToOrder, ProductIdDiscount)
  values (
  --DiscountCode						DiscountDescription																				
	concat('SETUPFEE_',@ProductCode), 	concat(concat(concat('Costo di attivazione "Setup Fee" per ', @ProductCategoryCode), '  '), @ProductName),		
	
  --BrandID		PriceListID	 	ProductID		PricingTypeID	
	@BrandId,	@PriceListID, 	@ProductId,			2,	
	
  --FromDuration			ToDuration				Discount		BehaviourType				
	@SetupFeeFromMonth,		@SetupFeeToMonth,		-@SetupFee,			1,	

 --ApplyDuration	ApplyQuantity	ValidityBeginUtc	ApplyToOrder	ProductIdDiscount
		1,				1,			GETUTCDATE(),			0,			@ProductIdDiscount
  )
  
  SELECT @InsertedRows= @InsertedRows + @@ROWCOUNT
end
else if @SetupFeeId > 0
begin

	update [ArubaCommSys].[dbo].[COMM_Discounts] 
	   set Discount = -@SetupFee
	 where DiscountID = @SetupFeeId
end

--log
if @InsertedRows > 0 
begin
	print 'setup-fee inserita'
end
else if @SetupFeeId > 0
begin
	print 'setup-fee aggiornata: ' + CAST(@SetupFee AS NVARCHAR(30)) 
end
else 
begin
	print 'nessuna operazione eseguita'
end

--Rollback