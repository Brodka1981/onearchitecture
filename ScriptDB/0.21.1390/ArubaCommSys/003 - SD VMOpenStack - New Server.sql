use ArubaCommSys

--Begin Transaction 

declare @TechnorailArticleId int = 6308
declare @ProductCode varchar(50) = 'VDS1_22D'
declare @ProductName nvarchar(128) = 'Virtual Dedicated Server (VDS) - OpenStack'
declare @ProductCategoryCode nvarchar(128) = 'VDS-OPENSTACK' 
declare @PriceListCode varchar(50) = 'DCSERVICE_22D' 
declare @Price decimal(18,2) = 0
 
declare @MAX_CPU nvarchar(128) = '4'
declare @MIN_NUM_CORE_SQL_LICENSES nvarchar(128) = '1'
declare @MIN_NUM_CORE_WIN2016 nvarchar(128) = '1'
declare @NUM_CORE nvarchar(128) = '1'
declare @NUM_CPU nvarchar(128) = '1'
declare @HIDE_NO_OS nvarchar(128) = 'si'

 
--DONT TOUCH--
declare @ProductCategoryId int
declare @ProductId int
declare @BrandId int
declare @CompanyId int
declare @PeriodTypeId int
declare @PriceListID int

select @CompanyId = SubjectId from CUST_Subjects where SubjectCode = 'ARUBA'
select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'
select @PeriodTypeId = PeriodTypeId from COMM_PeriodTypes where Description = 'mese/i'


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
	
	print 'server esistente. id=' + cast (@ProductId as nvarchar(50))
end

------------------------- inserimento pricelistelements -------------------------------------------------------
select @PriceListID = PriceListId from COMM_PriceLists where PriceListCode = @PriceListCode

declare @PriceListElementId int
select @PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListID = @PriceListID and ProductID = @ProductId and PricingTypeID = 2

if @PriceListElementId is null 
begin
	
	INSERT INTO [dbo].[COMM_PriceListElements]
        ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy])
	VALUES (@Price,12,1,@PeriodTypeId,2,@ProductID,1,@PriceListID,GETUTCDATE(),'system')

	print 'pricelistelement inserita. id=' + cast (@PriceListElementId as nvarchar(50))
end
else
begin
	update [COMM_PriceListElements] 
	   set Price = @Price
	 where PriceListElementID = @PriceListElementId
	 print 'pricelistelement aggiornata. id=' + cast (@PriceListElementId as nvarchar(50))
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
			   ,6 --(=> Aruba.Business.ReadModel.Enums.OrderElementType: "Class")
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

--root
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
'VDS1NV_22D',
'VDS101_22D',
'BF20'
 ))
--log

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select COMM_Products.ProductID,@ProductID,2,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = COMM_Products.ProductID and COMM_CatalogRules.ProductBID = @ProductID and CatalogRuleTypeID = 2)
   and ProductCode in (
'VDS1NV_22D',
'VDS101_22D',
'BF20'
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
	print 'price modifier rule inserita.'
end
else
begin
	print 'nessuna operazione eseguita'
end


------------------ COMM_ProductTechnorailCorrelationMappings ----------------------------
print CHAR(13) + CHAR(13)
print 'INSERIMENTO PRODUCT-TECHNORAIL-CORRELATION-MAPPINGS:'

declare @BundleServerTechnorailArticleId int 
declare @ProductBundleCode varchar(50)
declare @ServerTypeProdId int
declare @ProductBundleId int
select @ServerTypeProdId = ProductId from COMM_Products where ProductCode = 'TS1'

set @BundleServerTechnorailArticleId = 6309
set @ProductBundleCode = 'BF20'
select @ProductBundleId = ProductId from COMM_Products where ProductCode=@ProductBundleCode

SET @InsertedRows=0
if @BundleServerTechnorailArticleId > 0 and not exists(select 1 from COMM_ProductTechnorailCorrelationMappings where MappingTypeID = 1 and ServerTypeProductID = @ServerTypeProdId and ServiceClassProductID = @ProductId and ProductID = @ProductBundleId)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailCorrelationMappings]
           ([MappingTypeID],[ServerTypeProductID],[ServiceClassProductID],[ProductID],[TechnorailID])
     VALUES
           (1,@ServerTypeProdId,@ProductId,@ProductBundleId,@BundleServerTechnorailArticleId)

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
   'VDS1NV_22D',
   'VDS101_22D',
   'BF20'))
--log

--inserimento prodotti addon alla configurazione di base
insert into COMM_BaseConfigurationsProducts (BaseConfigurationId,ProductId,Quantity)
select @BaseConfigurationId,COMM_Products.ProductID,1
  from COMM_Products
 where not exists (select 1 from COMM_BaseConfigurationsProducts where COMM_BaseConfigurationsProducts.ProductId = COMM_Products.ProductID and COMM_BaseConfigurationsProducts.BaseConfigurationID = @BaseConfigurationId)
   and ProductCode in (
   'VDS1NV_22D',
   'VDS101_22D',
   'BF20')
   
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
select @UnitOfMeasurementUnitId = UnitOfMeasurementId from COMM_UnitsOfMeasurement where Abbreviation = 'UNT'


SET @InsertedRows=0
if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'MAX_CPU')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'MAX_CPU','max cpu fisiche',@MAX_CPU,@UnitOfMeasurementUnitId)           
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

if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'MIN_NUM_CORE_SQL_LICENSES')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'MIN_NUM_CORE_SQL_LICENSES','MINIMO NUMERO CORE (Per calcolo licenze)',@MIN_NUM_CORE_SQL_LICENSES,@UnitOfMeasurementUnitId)
	 SELECT @InsertedRows= @InsertedRows + @@ROWCOUNT
end


if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'HIDE_NO_OS')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'HIDE_NO_OS','Inibire la scelta No-SistemaOperativo',@HIDE_NO_OS, 20)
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

--------------------------- Incompatibilità con prodotti ---------------------------------------------
print CHAR(13) + CHAR(13)
print 'INSERIMENTO INCOMPATIBILITÀ:'

--log
SET @InsertedRows=0
SET @InsertedRows = (select count(*) from COMM_Products where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = COMM_Products.ProductID and COMM_CatalogRules.ProductBID = @ProductID and CatalogRuleTypeID = 3)
   and ProductCode in (
--processori
'CP61_22D','CP62_22D','CP63_22D','CP64_22D','CP65_22D','CP66_22D','CPNV25_22D','CPNV26_22D','CPNV27_22D','CPNV28_22D','CPNV29_22D',
--ram
'RAMNV8_22D','RAMNV9_22D','RAMNV10_22D','MR20_22D','MR21_22D','MR22_22D','MR23_22D','MR24_22D','MR25_22D','MR26_22D','MR27_22D','MR28_22D',
--dischi
'DI40_22D','DI41_22D','DI42_22D','DI43_22D','DI44_22D','DI45_22D','DI46_22D','DI47_22D','DI48_22D','DI49_22D','DI50_22D','DI51_22D','DI52_22D',
--controller dischi
'CO10_22D','CO11_22D','CO12_22D',
--memorie esterne
'DE5_22D','DE6_22D','DE7_22D',
--schede di rete
'NE10_22D','NE11_22D',
--indirizzi ip
'IP2_22D','IP_22D_1','IP_22D_2','IP_22D_3','IP_22D_4',
--firewall
'FW2_22B','FW3_22B','FW4_22B','FW5_22B','FW7_22C',
--switch
'SW10_22D','SW11_22D','SW12_22D',
--kvm controller
'CR5_22D','CR6_22D',
--connetività
'BF21','BF22','BC20','BC21','BC22','BC23','BC24',
--sistemi operativi
'OS3', 
'OSL1','OSL2','OSL3','OSL4',
'OSW1_19A','OSW2_19A','OSW3_19A','OSW4_19A','OSW5_19A','OSW6_19A','OSW8','OSW9',
'OS1_22B','OS5_22B','OS51_22C','OS2_22B','OS21_22C','OS6_22C',
--db sql server
'DB0_19A','DB1_19A','DB2_19A','DB3_19A','DB4_19A','DB5_19A','DB6_19A','DB7_19A','DB8_19A','DB9_19A','DB10_22B','DB11_22B','DB12_22B',
--housing
'HO2_22C','HO3_22C','BF2bis_H','BF4_H','BF3bis_H','BF5_H','BC10bis_H','BC11_H','BC12_H','BC13_H','BC14_H' --resi incompatibili vecchi prodotti ip (ancora validi per gli housing) con i nuovi server
))
--log


INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select COMM_Products.ProductID,@ProductID,3,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = COMM_Products.ProductID and COMM_CatalogRules.ProductBID = @ProductID and CatalogRuleTypeID = 3)
   and ProductCode in (
--processori
'CP61_22D','CP62_22D','CP63_22D','CP64_22D','CP65_22D','CP66_22D','CPNV25_22D','CPNV26_22D','CPNV27_22D','CPNV28_22D','CPNV29_22D',
--ram
'RAMNV8_22D','RAMNV9_22D','RAMNV10_22D','MR20_22D','MR21_22D','MR22_22D','MR23_22D','MR24_22D','MR25_22D','MR26_22D','MR27_22D','MR28_22D',
--dischi
'DI40_22D','DI41_22D','DI42_22D','DI43_22D','DI44_22D','DI45_22D','DI46_22D','DI47_22D','DI48_22D','DI49_22D','DI50_22D','DI51_22D','DI52_22D',
--controller dischi
'CO10_22D','CO11_22D','CO12_22D',
--memorie esterne
'DE5_22D','DE6_22D','DE7_22D',
--schede di rete
'NE10_22D','NE11_22D',
--indirizzi ip
'IP2_22D','IP_22D_1','IP_22D_2','IP_22D_3','IP_22D_4',
--firewall
'FW2_22B','FW3_22B','FW4_22B','FW5_22B','FW7_22C',
--switch
'SW10_22D','SW11_22D','SW12_22D',
--kvm controller
'CR5_22D','CR6_22D',
--connetività
'BF21','BF22','BC20','BC21','BC22','BC23','BC24',
--sistemi operativi
'OS3', 
'OSL1','OSL2','OSL3','OSL4',
'OSW1_19A','OSW2_19A','OSW3_19A','OSW4_19A','OSW5_19A','OSW6_19A','OSW8','OSW9',
'OS1_22B','OS5_22B','OS51_22C','OS2_22B','OS21_22C','OS6_22C',
--db sql server
'DB0_19A','DB1_19A','DB2_19A','DB3_19A','DB4_19A','DB5_19A','DB6_19A','DB7_19A','DB8_19A','DB9_19A','DB10_22B','DB11_22B','DB12_22B',
--housing
'HO2_22C','HO3_22C','BF2bis_H','BF4_H','BF3bis_H','BF5_H','BC10bis_H','BC11_H','BC12_H','BC13_H','BC14_H' --resi incompatibili vecchi prodotti ip (ancora validi per gli housing) con i nuovi server
)

--log
if @InsertedRows > 0 
begin
	print 'regole di incompatibilità inserite: ' + cast(@InsertedRows  as nvarchar(50))
end
else
begin
	print 'nessuna operazione eseguita'
end

--Rollback