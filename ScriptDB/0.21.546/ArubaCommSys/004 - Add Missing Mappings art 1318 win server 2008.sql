use ArubaCommSys

declare @ArticleLICId int = 1318
declare @ProductLICCode varchar(50) = 'OSW_OLD_1318'
declare @ProductLICName varchar(50) = 'Windows Server 2008 Standard 64bit'
declare @Price decimal(18,2) = 3

declare @ProductLICId int
declare @CompanyId int
declare @CategoryId int
declare @UnitMisure int 
declare @PriceListId int
declare @PeriodTypeId int
declare @BrandId int

select @CompanyId = SubjectId from CUST_Subjects where SubjectCode = 'ARUBA'
select @BrandId = BrandId from COMM_Brands where BrandCode = 'ARUBA'
select @CategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'OS-Win-2008'
SELECT @UnitMisure = UnitOfMeasurementID FROM COMM_UnitsOfMeasurement where Abbreviation = 'UNT'
select @PriceListId = PriceListID from COMM_PriceLists where PriceListCode = 'Default'
select @PeriodTypeId = PeriodTypeID from COMM_PeriodTypes where Description = 'mese/i'

--Ins Product 
select @ProductLICId = ProductId from COMM_Products where ProductCode = @ProductLICCode
if @ProductLICId is null 
begin

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ProductLICCode
           ,@ProductLICName
           ,1
           ,@CompanyId
           ,@CategoryId
           ,@ProductLICName)

	set @ProductLICId = SCOPE_IDENTITY()

end

-- ins mappings
if not exists (select 1 from COMM_ProductTechnorailSingleMappings where TechnorailID = @ArticleLICId and ProductID = @ProductLICId and MappingTypeID = 1)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           ([MappingTypeID]
           ,[ProductID]
           ,[TechnorailID]
           ,[IDVarianteArticolo_Technorail])
     VALUES
           (1
           ,@ProductLICId
           ,@ArticleLICId
           ,null)

end

if not exists (select 1 from COMM_PriceListElements where PriceListID = @PriceListId and ProductID = @ProductLICId and PricingTypeID = 2)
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
           ,@ProductLICId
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

--ModifierRules

if not exists (select 1 from COMM_PriceModifierRules where ProductID = @ProductLICId and PriceListID = @PriceListId)
begin

	INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID]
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
     VALUES
           (@BrandId
           ,null
           ,@PriceListId
           ,@ProductLICId
           ,null
           ,null
           ,null
           ,null
           ,null
           ,2
           ,null
           ,0
           ,'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.MinCoreWinServer2012LicenseModifier'
           ,null)

end
