use ArubaCommSys

declare @NewPriceListCode varchar(50) = 'DCSERVICE_22B'
declare @OldPriceListCode varchar(50) = 'DCSERVICE_22A'

-- Ricopio nuovo listino
declare @OldPriceListId int
select @OldPriceListId = PriceListId from COMM_PriceLists where PriceListCode = @OldPriceListCode
declare @NewPriceListId int
select @NewPriceListId = PriceListId from COMM_PriceLists where PriceListCode = @NewPriceListCode

declare @UnitOfMeasurementUnitId int
declare @UnitOfMeasurementFlagId int
select @UnitOfMeasurementUnitId = UnitOfMeasurementId from COMM_UnitsOfMeasurement where Abbreviation = 'UNT'
select @UnitOfMeasurementFlagId = UnitOfMeasurementId from COMM_UnitsOfMeasurement where Abbreviation = 'FLG'

if @NewPriceListId is null 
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
	select @NewPriceListCode [PriceListCode]
		   ,@NewPriceListCode [Name]
		   ,[CurrencyID]
		   ,[BrandID]
		   ,[CompanyID]
		   ,GETUTCDATE() [CreatedOnUtc]
		   ,'system' [CreatedBy]
		   ,[ModifyOnUtc]
		   ,[ModifiedBy]
		   ,GETUTCDATE() [ValidityBeginUtc]
		   ,[ProductCategoryID] 
	  from COMM_PriceLists 
	  where PriceListCode = @OldPriceListCode
    
	set @NewPriceListId = SCOPE_IDENTITY()

end




INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price]
		   ,[MaxDurationPeriods]
           ,[DurationPeriods]
           ,[PeriodTypeID]
           ,[PricingTypeID]
           ,[ProductID]
           ,[StatusID]
           ,[PriceListID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ModifierCallback]
           ,[ValidityBeginUtc]
           ,[ValidityEndUtc])  
  select [Price]
		,[MaxDurationPeriods]
        ,[DurationPeriods]
        ,[PeriodTypeID]
        ,[PricingTypeID]
        ,[ProductID]
        ,[StatusID]
        ,@NewPriceListId [PriceListID]
        ,GETUTCDATE() [CreatedOnUtc]
        ,'system' [CreatedBy]
        ,[ModifyOnUtc]
        ,[ModifiedBy]
        ,[ModifierCallback]
        ,[ValidityBeginUtc]
        ,[ValidityEndUtc] 
  from COMM_PriceListElements 
  where PriceListID = @OldPriceListId
  and (ValidityEndUtc is null or ValidityEndUtc > GETUTCDATE())
  and PricingTypeID in (1,2)
  and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = COMM_PriceListElements.ProductID and ple.PriceListID = @NewPriceListId)
  and ProductID in ( select ProductID
						   from COMM_Products   
						   --aggiungere i codici delle bande dei server ready (BF20, ecc...)
						  where COMM_Products.ProductCode in ('IP_1','IP_2','IP_3','IP_4','IP_5','IP_6','IP_7','IP_8','IP_9','IP_10','OSW3','OSW4','OSL1','OSL2','OSL3','OSL4','CO6_15A','DI23_15A','DI24_15A','NE2_15A','NE3_15A','PSKN1','PSKN2','PSKN3','PSKNA1','PSKNA2','PSKNA3','PSKNA4','PSKNA5','PSKNA6','SW1_15A','RAMNV3_15A','RAMNV4_15A','OSC1','CO2_19A','CO8_20A','CO3_19A','CR1_19A','DB0_19A','DB1_19A','DB2_19A','DB3_19A','DB4_19A','DB5_19A','DB6_19A','DB7_19A','DB8_19A','DB9_19A','DE2_19A','DE3_19A','DE4_19A','DI2_19A','DI3_19A','DI4_19A','DI6_19A','DI8_19A','DI9_19A','DI10_19A','DI11_19A','DI12_19A','DI13_19A','FW1_19A','FW2_19A','FW3_19A','FW4_19A','FW5_19A','FW6_19A','FW7_19A','MR2_19A','MR3_19A','MR4_19A','MR5_19A','MR6_19A','MR7_19A','MR8_19A','MR9_19A','MR10_19A','OS1_19A','OS3_19A','OS2_19A','OSW1_19A','OSW2_19A','OSW3_19A','OSW4_19A','OSW5_19A','SW2_19A','SW3_19A','IP1_19A','COX3_19A','CLDBK-SD-50','CLDBK-SD-100','CLDBK-SD-250','CLDBK-SD-500','CLDBK-SD-1000','CLDBK-SD-2500','CLDBK-SD-5000','CLDBK-SD-10000','CLDBK-SD-15000','CLDBK-SD-20000','CLDBK-SD-30000','CLDBK-SD-40000','CLDBK-SD-50000','CLDBK-SD-25000','CR4_20A','CPNV16_20A','CPNV17_20A','OS5','CPNV20_22A','CP50_22A','CP52_22A','CP53_22A','CP55_22A','CP56_22A','BC20','BC21','BC22','BC23','BC24','BF20','BF21','BF22','OS1_19A','OS5','OS2_19A','OS3','OSW1_19A','OSW2_19A','OSW3_19A','OSW4_19A','OSW5_19A','OSW6_19A','OSW8','OSW9','HOUSING','HO3_19A','HO2_19A','TS1'))
  and (ModifiedBy is null or ModifiedBy <>'import offers')

--SW1_15A
INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price]
		   ,[MaxDurationPeriods]
           ,[DurationPeriods]
           ,[PeriodTypeID]
           ,[PricingTypeID]
           ,[ProductID]
           ,[StatusID]
           ,[PriceListID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ModifierCallback]
           ,[ValidityBeginUtc]
           ,[ValidityEndUtc])  
 select [Price]
		,[MaxDurationPeriods]
        ,[DurationPeriods]
        ,[PeriodTypeID]
        ,[PricingTypeID]
        ,[ProductID]
        ,[StatusID]
        ,@NewPriceListId [PriceListID]
        ,GETUTCDATE() [CreatedOnUtc]
        ,'system' [CreatedBy]
        ,[ModifyOnUtc]
        ,[ModifiedBy]
        ,[ModifierCallback]
        ,[ValidityBeginUtc]
        ,[ValidityEndUtc] 
  from COMM_PriceListElements 
  where PriceListID = (select max(PriceListId) from COMM_PriceListElements where ProductID = (select ProductId from COMM_Products where productCode = 'SW1_15A'))  
  and PricingTypeID in (2)
  and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = COMM_PriceListElements.ProductID and ple.PriceListID = @NewPriceListId)
  and ProductID in ( select ProductID
						   from COMM_Products   
						  where COMM_Products.ProductCode in ('SW1_15A'))



--DI23_15A
INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price]
		   ,[MaxDurationPeriods]
           ,[DurationPeriods]
           ,[PeriodTypeID]
           ,[PricingTypeID]
           ,[ProductID]
           ,[StatusID]
           ,[PriceListID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ModifierCallback]
           ,[ValidityBeginUtc]
           ,[ValidityEndUtc])  
 select [Price]
		,[MaxDurationPeriods]
        ,[DurationPeriods]
        ,[PeriodTypeID]
        ,[PricingTypeID]
        ,[ProductID]
        ,[StatusID]
        ,@NewPriceListId [PriceListID]
        ,GETUTCDATE() [CreatedOnUtc]
        ,'system' [CreatedBy]
        ,[ModifyOnUtc]
        ,[ModifiedBy]
        ,[ModifierCallback]
        ,[ValidityBeginUtc]
        ,[ValidityEndUtc] 
  from COMM_PriceListElements 
  where PriceListID = (select max(PriceListId) from COMM_PriceListElements where ProductID = (select ProductId from COMM_Products where productCode = 'DI23_15A'))  
  and PricingTypeID in (2)
  and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = COMM_PriceListElements.ProductID and ple.PriceListID = @NewPriceListId)
  and ProductID in ( select ProductID
						   from COMM_Products   
						  where COMM_Products.ProductCode in ('DI23_15A'))

--DI24_15A
INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price]
		   ,[MaxDurationPeriods]
           ,[DurationPeriods]
           ,[PeriodTypeID]
           ,[PricingTypeID]
           ,[ProductID]
           ,[StatusID]
           ,[PriceListID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ModifierCallback]
           ,[ValidityBeginUtc]
           ,[ValidityEndUtc])  
 select [Price]
		,[MaxDurationPeriods]
        ,[DurationPeriods]
        ,[PeriodTypeID]
        ,[PricingTypeID]
        ,[ProductID]
        ,[StatusID]
        ,@NewPriceListId [PriceListID]
        ,GETUTCDATE() [CreatedOnUtc]
        ,'system' [CreatedBy]
        ,[ModifyOnUtc]
        ,[ModifiedBy]
        ,[ModifierCallback]
        ,[ValidityBeginUtc]
        ,[ValidityEndUtc] 
  from COMM_PriceListElements 
  where PriceListID = (select max(PriceListId) from COMM_PriceListElements where ProductID = (select ProductId from COMM_Products where productCode = 'DI24_15A'))  
  and PricingTypeID in (2)
  and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = COMM_PriceListElements.ProductID and ple.PriceListID = @NewPriceListId)
  and ProductID in ( select ProductID
						   from COMM_Products   
						  where COMM_Products.ProductCode in ('DI24_15A')) 

--CO6_15A
INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price]
		   ,[MaxDurationPeriods]
           ,[DurationPeriods]
           ,[PeriodTypeID]
           ,[PricingTypeID]
           ,[ProductID]
           ,[StatusID]
           ,[PriceListID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ModifierCallback]
           ,[ValidityBeginUtc]
           ,[ValidityEndUtc])  
 select [Price]
		,[MaxDurationPeriods]
        ,[DurationPeriods]
        ,[PeriodTypeID]
        ,[PricingTypeID]
        ,[ProductID]
        ,[StatusID]
        ,@NewPriceListId [PriceListID]
        ,GETUTCDATE() [CreatedOnUtc]
        ,'system' [CreatedBy]
        ,[ModifyOnUtc]
        ,[ModifiedBy]
        ,[ModifierCallback]
        ,[ValidityBeginUtc]
        ,[ValidityEndUtc] 
  from COMM_PriceListElements 
  where PriceListID = (select max(PriceListId) from COMM_PriceListElements where ProductID = (select ProductId from COMM_Products where productCode = 'CO6_15A'))  
  and PricingTypeID in (2)
  and not exists (select 1 from COMM_PriceListElements ple where ple.ProductID = COMM_PriceListElements.ProductID and ple.PriceListID = @NewPriceListId)
  and ProductID in ( select ProductID
						   from COMM_Products   
						  where COMM_Products.ProductCode in ('CO6_15A')) 



insert into [COMM_PriceModifierRules]
(      [BrandID]
      ,[CustomerID]
      ,[PriceListID]
      ,[ProductID]
      ,[CategoryID]
      ,[ParentProductID]
      ,[ParentCategoryID]
      ,[ProvisioningParameterName]
      ,[ProvisioningParameterValueExpression]
      ,[PricingTypeID]
      ,[DiscountRate]
      ,[Price]
      ,[CustomModifier]
      ,[FromQuantity])
select [BrandID]
      ,[CustomerID]
      ,@NewPriceListId [PriceListID]
      ,proda.[ProductID]
      ,[CategoryID]
      ,[ParentProductID]
      ,[ParentCategoryID]
      ,[ProvisioningParameterName]
      ,[ProvisioningParameterValueExpression]
      ,[PricingTypeID]
      ,[DiscountRate]
      ,[Price]
      ,[CustomModifier]
      ,[FromQuantity]
  from COMM_PriceModifierRules 
  inner join COMM_Products proda on proda.ProductID = COMM_PriceModifierRules.ProductID  
 where PriceListId = @OldPriceListId      
   and CustomModifier in ('Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.CPULicenseModifier','Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.MinCoreWinServerLicenseModifier','Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.MinCoreSqlServerModifier','Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.MinCoreWinServer2012LicenseModifier','Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.MinCoreWinServerLicenseModifier')
   and proda.ProductCode in ('OS1_19A','OS5','OS2_19A','OS3_19A','OSW1_19A','OSW2_19A','OSW3_19A','OSW4_19A','OSW5_19A','OSW6_19A','OSW8','OSW9','DB0_19A','DB1_19A','DB4_19A','DB7_19A','DB2_19A','DB5_19A','DB8_19A','DB3_19A','DB6_19A','DB9_19A')
   and not exists (select 1 from COMM_PriceModifierRules modificator where modificator.ProductID = proda.ProductId and modificator.PriceListID = @NewPriceListId )


update COMM_PriceListElements
set Price = 8
where PriceListID = @NewPriceListId
and ProductID = (select ProductId from COMM_Products where ProductCode='DI23_15A')


update COMM_PriceListElements
set Price = 13.5
where PriceListID = @NewPriceListId
and ProductID = (select ProductId from COMM_Products where ProductCode='DI24_15A')

 ---Crea nuovi prodotti---
declare @NewProductId int
declare @NewProductCategoryId int
declare @NewPriceListElementId int
declare @CompanyId int
declare @PeriodTypeId int
select @CompanyId = SubjectId from CUST_Subjects where SubjectCode = 'ARUBA'
select @PeriodTypeId = PeriodTypeId from COMM_PeriodTypes where Description = 'mese/i'

declare @NewProductCode varchar(50) = 'RAMNV6_22B'
declare @NewProductName nvarchar(128) = '64GB RAM'
declare @NewProductCategoryCode nvarchar(128) = 'RAMNV' 
declare @NewProductPrice decimal(18,2) = 0

select @NewProductCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @NewProductCategoryCode
select @NewProductId = ProductID from COMM_Products where ProductCode = @NewProductCode

if @NewProductId is null 
begin

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@NewProductCode
           ,@NewProductName
           ,1
           ,@CompanyId
           ,@NewProductCategoryId
           ,@NewProductName)

	SET @NewProductId = SCOPE_IDENTITY()

end


select @NewPriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListID = @NewPriceListId and ProductID = @NewProductId and PricingTypeID = 2

if @NewPriceListElementId is null 
begin	
	
	INSERT INTO [dbo].[COMM_PriceListElements]
        ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy])
	VALUES (@NewProductPrice,12,1,@PeriodTypeId,2,@NewProductId,1,@NewPriceListId,GETUTCDATE(),'system')

end
else
begin	
	update [COMM_PriceListElements] 
	   set Price = @NewProductPrice
	 where PriceListElementID = @NewPriceListElementId
end


set @NewProductCode = 'RAMNV7_22B'
set @NewProductName = '128GB RAM'
set @NewProductCategoryCode = 'RAMNV' 
set @NewProductPrice = 0
set @NewProductCategoryId = null
set @NewProductId = null
set @NewPriceListElementId = null

select @NewProductCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @NewProductCategoryCode
select @NewProductId = ProductID from COMM_Products where ProductCode = @NewProductCode

if @NewProductId is null 
begin
	
	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@NewProductCode
           ,@NewProductName
           ,1
           ,@CompanyId
           ,@NewProductCategoryId
           ,@NewProductName)

	SET @NewProductId = SCOPE_IDENTITY()

end


select @NewPriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListID = @NewPriceListId and ProductID = @NewProductId and PricingTypeID = 2

if @NewPriceListElementId is null 
begin
	
	INSERT INTO [dbo].[COMM_PriceListElements]
        ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy])
	VALUES (@NewProductPrice,12,1,@PeriodTypeId,2,@NewProductId,1,@NewPriceListId,GETUTCDATE(),'system')

end
else
begin	
	update [COMM_PriceListElements] 
	   set Price = @NewProductPrice
	 where PriceListElementID = @NewPriceListElementId
end




set @NewProductCode = 'CPNV23_22B'
set @NewProductName = 'Xeon Silver 4214 o sup. 12 Core'
set @NewProductCategoryCode = 'CPUNV' 
set @NewProductPrice = 0
set @NewProductCategoryId = null
set @NewProductId = null
set @NewPriceListElementId = null

select @NewProductCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @NewProductCategoryCode
select @NewProductId = ProductID from COMM_Products where ProductCode = @NewProductCode

if @NewProductId is null 
begin

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@NewProductCode
           ,@NewProductName
           ,1
           ,@CompanyId
           ,@NewProductCategoryId
           ,@NewProductName)

	SET @NewProductId = SCOPE_IDENTITY()

end


select @NewPriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListID = @NewPriceListId and ProductID = @NewProductId and PricingTypeID = 2

if @NewPriceListElementId is null 
begin
	
	INSERT INTO [dbo].[COMM_PriceListElements]
        ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy])
	VALUES (@NewProductPrice,12,1,@PeriodTypeId,2,@NewProductId,1,@NewPriceListId,GETUTCDATE(),'system')

end
else
begin
	update [COMM_PriceListElements] 
	   set Price = @NewProductPrice
	 where PriceListElementID = @NewPriceListElementId
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @NewProductId and ProductFeatureCode = 'NUM_CORE')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@NewProductId,'NUM_CORE','NUMERO CORE (Per calcolo licenze)',12,@UnitOfMeasurementUnitId)           
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @NewProductId and ProductFeatureCode = 'NUM_CPU')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@NewProductId,'NUM_CPU','NUMERO CPU (Per calcolo licenze)',1,@UnitOfMeasurementUnitId)           
end




set @NewProductCode = 'CPNV24_22B'
set @NewProductName = 'Xeon Gold 6230 2.1 GHz 20 Core'
set @NewProductCategoryCode = 'CPUNV' 
set @NewProductPrice = 0
set @NewProductCategoryId = null
set @NewProductId = null
set @NewPriceListElementId = null

select @NewProductCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @NewProductCategoryCode
select @NewProductId = ProductID from COMM_Products where ProductCode = @NewProductCode

if @NewProductId is null 
begin

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@NewProductCode
           ,@NewProductName
           ,1
           ,@CompanyId
           ,@NewProductCategoryId
           ,@NewProductName)

	SET @NewProductId = SCOPE_IDENTITY()

end


select @NewPriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListID = @NewPriceListId and ProductID = @NewProductId and PricingTypeID = 2

if @NewPriceListElementId is null 
begin
	
	INSERT INTO [dbo].[COMM_PriceListElements]
        ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy])
	VALUES (@NewProductPrice,12,1,@PeriodTypeId,2,@NewProductId,1,@NewPriceListId,GETUTCDATE(),'system')

end
else
begin
	update [COMM_PriceListElements] 
	   set Price = @NewProductPrice
	 where PriceListElementID = @NewPriceListElementId
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @NewProductId and ProductFeatureCode = 'NUM_CORE')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@NewProductId,'NUM_CORE','NUMERO CORE (Per calcolo licenze)',20,@UnitOfMeasurementUnitId)           
end

if not exists (select 1 from COMM_ProductFeatures where ProductId = @NewProductId and ProductFeatureCode = 'NUM_CPU')
begin	
	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
     VALUES (@NewProductId,'NUM_CPU','NUMERO CPU (Per calcolo licenze)',1,@UnitOfMeasurementUnitId)           
end






set @NewProductCode = 'DI34_22B'
set @NewProductName = 'Hard Disk SSD Datacenter class 1920 GB'
set @NewProductCategoryCode = 'HDD' 
set @NewProductPrice = 25
set @NewProductCategoryId = null
set @NewProductId = null
set @NewPriceListElementId = null

select @NewProductCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @NewProductCategoryCode
select @NewProductId = ProductID from COMM_Products where ProductCode = @NewProductCode

select @NewProductId = ProductId from COMM_products where ProductCode = @NewProductCode
if @NewProductId is null 
begin

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@NewProductCode
           ,@NewProductName
           ,1
           ,@CompanyId
           ,@NewProductCategoryId
           ,@NewProductName)

	SET @NewProductId = SCOPE_IDENTITY()

end


select @NewPriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListID = @NewPriceListId and ProductID = @NewProductId and PricingTypeID = 2

if @NewPriceListElementId is null 
begin
	
	INSERT INTO [dbo].[COMM_PriceListElements]
        ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy])
	VALUES (@NewProductPrice,12,1,@PeriodTypeId,2,@NewProductId,1,@NewPriceListId,GETUTCDATE(),'system')

end
else
begin
	
	update [COMM_PriceListElements] 
	   set Price = @NewProductPrice
	 where PriceListElementID = @NewPriceListElementId
end

if not exists (select 1 from COMM_ProductTechnorailSingleMappings where ProductID = @NewProductId and MappingTypeID = 1)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           ([MappingTypeID]
           ,[ProductID]
           ,[TechnorailID]
           ,[IDVarianteArticolo_Technorail])
     VALUES
           (1
           ,@NewProductId
           ,5686
           ,null)
end


if not exists (select 1 from COMM_ProductTechnorailSingleMappings where ProductID = @NewProductId and MappingTypeID = 2)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           ([MappingTypeID]
           ,[ProductID]
           ,[TechnorailID]
           ,[IDVarianteArticolo_Technorail])
     VALUES
           (2
           ,@NewProductId
           ,5
           ,null)

end

---category Storage.----
declare @ProductCategoryIdServer int
select @ProductCategoryIdServer = ProductCategoryId from COMM_productCategories where productCategoryCode = 'SERVER'

if not exists(select 1 from COMM_ProductCategories where ProductCategoryCode = 'STORAGE')
begin

	INSERT INTO [dbo].[COMM_ProductCategories]
           ([ProductCategoryCode],[Name],[ParentCategoryID],[SellerSubjectID])
		 VALUES
		   ('STORAGE','Server Storage',@ProductCategoryIdServer,@CompanyId)
end



declare @StorageCategoryId int
select @StorageCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'STORAGE'

INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID]
           ,[ProductBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[ProductCategoryAID]
           ,[ProductCategoryBID]
           ,[MinQuantity]
           ,[MaxQuantity]
           ,[ApplicabilityVerifier]
           ,[Locked])
select [ProductAID]
        ,[ProductBID]
        ,[CatalogRuleTypeID]
        ,[BrandID]
        ,[ProductCategoryAID]
        ,@StorageCategoryId [ProductCategoryBID]
        ,[MinQuantity]
        ,[MaxQuantity]
        ,[ApplicabilityVerifier]
        ,[Locked] 
  from COMM_CatalogRules 
  inner join COMM_ProductCategories on COMM_ProductCategories.ProductCategoryID = COMM_CatalogRules.ProductCategoryAID
 where ProductCategoryBID = (select ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'PROFESSIONAL')
   and not exists (select 1 from COMM_CatalogRules a where a.ProductCategoryBId = @StorageCategoryId and a.ProductCategoryAId = COMM_CatalogRules.ProductCategoryAId)