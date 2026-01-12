use ArubaCommSys

--Begin Transaction

declare @ProductArticleId int = 7934
declare @ProductCode varchar(50) = 'SR21H_C25'
declare @ProductName nvarchar(128) = 'ST - I203'
declare @ProductCategoryCode nvarchar(128) = 'STORAGE' 
declare @PriceListCode varchar(50) = 'CLOUDDCS_CONSIP25' 
declare @Price decimal(18,2) = 405.53 

declare @SetupFee decimal(18,2) = 0.00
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
select @DiscountProductId = ProductId from COMM_Products where productCode='COMDSC_C25'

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
		   (null,@ProductId,2,@BrandId,@HdProductCategoryId,null,@MIN_DISK,@MAX_DISK,null,0)
end


--addon prodotti
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select COMM_Products.ProductID,@ProductID,2,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = COMM_Products.ProductID and COMM_CatalogRules.ProductBID = @ProductID and CatalogRuleTypeID = 2)
   and ProductCode in (
'HWNV21_C25',
'CPNV21_C25',
'RAMNV21_C25',
'POWNV1_C25',
'CO4_C25',
'CR2_C25'
 )

--Incompatibile con prodotti
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select COMM_Products.ProductID,@ProductID,3,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = COMM_Products.ProductID and COMM_CatalogRules.ProductBID = @ProductID and CatalogRuleTypeID = 3)
   and ProductCode in (
'MR2_C25', 'MR8_C25', 'MR9_C25', 'MR10_C25', 'MR11_C25', 'MR12_C25', 'MR13_C25',
'DI13_C25', 'DI14_C25', 'DI15_C25',
'OS1_C25', 'OS2_C25', 'OS3_C25', 'OS4_C25', 'OS5_C25', 'OS6_C25', 'OS7_C25', 'OS9_C25',
'OSW1_C25', 'OSW2_C25', 'OSW3_C25', 'OSW4_C25',
'NE1_C25', 'NE2_C25',
'CR1_C25'
)

--------------------------------- Discounts ----------------------------------------------
declare @DiscountCode varchar(50) 

set @DiscountCode = 'CLOUDDCS_CONSIP_'+@ProductCode+'_1Y'
if not exists(select 1 from COMM_Discounts where discountCode=@DiscountCode)
begin
	INSERT INTO [dbo].[COMM_Discounts]
				([DiscountCode],[DiscountDescription],[BrandID],[PriceListID],[ProductID],[PricingTypeID],[FromDuration],[ToDuration],[DiscountRate],[BehaviourType],[ProductIdDiscount],[ValidityBeginUtc],[ApplyToOrder])
		 VALUES (@DiscountCode, 'Consip commitment 1 year '+@ProductCode, @BrandID, @PriceListId, @ProductId,2,12,35,0.1,1,@DiscountProductId,GETUTCDATE(),1)
end     

set @DiscountCode = 'CLOUDDCS_CONSIP_'+@ProductCode+'_1Y_RENEW'
if not exists(select 1 from COMM_Discounts where discountCode=@DiscountCode)
begin
	INSERT INTO [dbo].[COMM_Discounts]
				([DiscountCode],[DiscountDescription],[BrandID],[PriceListID],[ProductID],[PricingTypeID],[FromDuration],[ToDuration],[DiscountRate],[BehaviourType],[ProductIdDiscount],[ValidityBeginUtc],[ApplyToOrder])
		 VALUES (@DiscountCode, 'Consip commitment 1 year renew '+@ProductCode, @BrandID, @PriceListId, @ProductId,3,12,35,0.1,1,@DiscountProductId,GETUTCDATE(),1)
end

set @DiscountCode = 'CLOUDDCS_CONSIP_'+@ProductCode+'_3Y'
if not exists(select 1 from COMM_Discounts where discountCode=@DiscountCode)
begin
	INSERT INTO [dbo].[COMM_Discounts]
				([DiscountCode],[DiscountDescription],[BrandID],[PriceListID],[ProductID],[PricingTypeID],[FromDuration],[DiscountRate],[BehaviourType],[ProductIdDiscount],[ValidityBeginUtc],[ApplyToOrder])
		 VALUES (@DiscountCode, 'Consip commitment 3 years '+@ProductCode, @BrandID, @PriceListId, @ProductId,2,36,0.19,1,@DiscountProductId,GETUTCDATE(),1)
end     

set @DiscountCode = 'CLOUDDCS_CONSIP_'+@ProductCode+'_3Y_RENEW'
if not exists(select 1 from COMM_Discounts where discountCode=@DiscountCode)
begin
	INSERT INTO [dbo].[COMM_Discounts]
				([DiscountCode],[DiscountDescription],[BrandID],[PriceListID],[ProductID],[PricingTypeID],[FromDuration],[DiscountRate],[BehaviourType],[ProductIdDiscount],[ValidityBeginUtc],[ApplyToOrder])
		 VALUES (@DiscountCode, 'Consip commitment 3 years renew '+@ProductCode, @BrandID, @PriceListId, @ProductId,3,36,0.19,1,@DiscountProductId,GETUTCDATE(),1)

end 

------------------ COMM_ProductTechnorailCorrelationMappings ---------------------------- 

declare @BundleServerTechnorailArticleId int 
declare @ProductBundleCode varchar(50)
declare @ServerTypeProdId int
declare @ProductBundleId int
select @ServerTypeProdId = ProductId from COMM_Products where ProductCode = 'TS1'

set @BundleServerTechnorailArticleId = 7935
set @ProductBundleCode = 'BF1_C25'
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
'HWNV21_C25',
'CPNV21_C25',
'RAMNV21_C25',
'CO4_C25',
'CR2_C25'
 )
 
insert into COMM_BaseConfigurationsProducts (BaseConfigurationId,ProductId,Quantity)
select @BaseConfigurationId,COMM_Products.ProductID,2
  from COMM_Products
 where not exists (select 1 from COMM_BaseConfigurationsProducts where COMM_BaseConfigurationsProducts.ProductId = COMM_Products.ProductID and COMM_BaseConfigurationsProducts.BaseConfigurationID = @BaseConfigurationId)
   and ProductCode in (
   'POWNV1_C25'
	)

insert into COMM_BaseConfigurationsProducts (BaseConfigurationId,ProductId,Quantity)
select @BaseConfigurationId,COMM_Products.ProductID,4
  from COMM_Products
 where not exists (select 1 from COMM_BaseConfigurationsProducts where COMM_BaseConfigurationsProducts.ProductId = COMM_Products.ProductID and COMM_BaseConfigurationsProducts.BaseConfigurationID = @BaseConfigurationId)
   and ProductCode in (
	'DI2_C25'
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
/*
if not exists (select 1 from COMM_ProductFeatures where ProductId = @ProductId and ProductFeatureCode = 'MIN_NUM_CORE_SQL_LICENSES')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@ProductID,'MIN_NUM_CORE_SQL_LICENSES','MINIMO NUMERO CORE (Per calcolo licenze)',@MIN_NUM_CORE_SQL_LICENSES,@UnitOfMeasurementUnitId)           
end
*/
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