use ArubaCommSys

declare @ArticleCPUId int = 1425
declare @ProductCPUCode varchar(50) = 'CPOLD_1425'
declare @ProductCPUName varchar(50) = '2° CPU intel Xeon L5506'
declare @Price decimal(18,2) = 55

declare @ProductCPUId int
declare @CompanyId int
declare @CategoryId int
declare @UnitMisure int 
declare @PriceListId int
declare @PeriodTypeId int
declare @BrandId int

select @BrandId = BrandId from COMM_Brands where BrandCode = 'ARUBA'
select @CompanyId = SubjectId from CUST_Subjects where SubjectCode = 'ARUBA'
select @CategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'CPUNV'
SELECT @UnitMisure = UnitOfMeasurementID FROM COMM_UnitsOfMeasurement where Abbreviation = 'UNT'
select @PriceListId = PriceListID from COMM_PriceLists where PriceListCode = 'Default'
select @PeriodTypeId = PeriodTypeID from COMM_PeriodTypes where Description = 'mese/i'

--Ins Product 
select @ProductCPUId = ProductId from COMM_Products where ProductCode = @ProductCPUCode
if @ProductCPUId is null 
begin

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ProductCPUCode
           ,@ProductCPUName
           ,1
           ,@CompanyId
           ,@CategoryId
           ,@ProductCPUName)

	set @ProductCPUId = SCOPE_IDENTITY()

end

-- ins mappings
if not exists (select 1 from COMM_ProductTechnorailSingleMappings where TechnorailID = @ArticleCPUId and ProductID = @ProductCPUId and MappingTypeID = 1)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           ([MappingTypeID]
           ,[ProductID]
           ,[TechnorailID]
           ,[IDVarianteArticolo_Technorail])
     VALUES
           (1
           ,@ProductCPUId
           ,@ArticleCPUId
           ,null)

end

if not exists (select 1 from COMM_ProductTechnorailSingleMappings where TechnorailID = 5 and ProductID = @ProductCPUId and MappingTypeID = 2)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           ([MappingTypeID]
           ,[ProductID]
           ,[TechnorailID]
           ,[IDVarianteArticolo_Technorail])
     VALUES
           (2
           ,@ProductCPUId
           ,5
           ,null)

end

--Ins Product features
if not exists (select 1 from COMM_ProductFeatures where ProductID = @ProductCPUId and ProductFeatureCode = 'NUM_CORE')
begin

	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID]
           ,[ProductVariantID]
           ,[ProductFeatureCode]
           ,[Name]
           ,[Value]
           ,[UnitOfMeasurementID])
     VALUES
           (@ProductCPUId
           ,null
           ,'NUM_CORE'
           ,'NUMERO CORE (Per calcolo licenze)'
           ,8
           ,@UnitMisure)

end

if not exists (select 1 from COMM_ProductFeatures where ProductID = @ProductCPUId and ProductFeatureCode = 'NUM_CPU')
begin

	INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID]
           ,[ProductVariantID]
           ,[ProductFeatureCode]
           ,[Name]
           ,[Value]
           ,[UnitOfMeasurementID])
     VALUES
           (@ProductCPUId
           ,null
           ,'NUM_CPU'
           ,'NUMERO CPU (Per calcolo licenze)'
           ,2
           ,@UnitMisure)

end

if not exists (select 1 from COMM_PriceListElements where PriceListID = @PriceListId and ProductID = @ProductCPUId and PricingTypeID = 2)
begin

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
     VALUES
           (@Price
           ,12
           ,1
           ,@PeriodTypeId
           ,2
           ,@ProductCPUId
           ,1
           ,@PriceListID
           ,GETUTCDATE()
           ,'system'
           ,null
           ,null
           ,null
           ,null
           ,null)
end
