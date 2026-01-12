use ArubaCommSys

begin tran

declare @ProductArticleId int = 5920
declare @SdCategorycodeCode varchar(50) = 'DED-SRV'
declare @ProductCode varchar(50) = 'OS21_22C'
declare @ProductName nvarchar(128) = 'Ubuntu 18.04 LTS Server Edition 64bit'
declare @ProductCategoryCode nvarchar(128) = 'OS-Ubuntu'
--massimo per categoria SD 331
declare @PriceListCode nvarchar(128) = (select top 1 PriceListCode from COMM_PriceLists where ProductCategoryID = (select top 1 ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @SdCategorycodeCode) order by PriceListID desc)
declare @Price decimal(18,2) = 0

--DONT TOUCH--
declare @ProductCategoryId int
declare @ProductId int
declare @BrandId int
declare @CompanyId int
declare @PriceListId int
declare @PeriodTypeId int
declare @HousingProductId int
declare @OfferProductCategoryId int

select @CompanyId = SubjectId from CUST_Subjects where SubjectCode = 'ARUBA'
select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'
select @PriceListId = PriceListID from COMM_PriceLists where PriceListCode = @PriceListCode 
select @PeriodTypeId = PeriodTypeId from COMM_PeriodTypes where Description = 'mese/i'
select @HousingProductId = ProductId from COMM_products where ProductCode = 'HOUSING'
select @OfferProductCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'OFFERTE'

set @ProductCategoryId = (select top 1 ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ProductCategoryCode)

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


if not exists (select 1 from COMM_PriceListElements where ProductID = @ProductId and PriceListID = @PriceListId)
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
           ,@ProductID
           ,1
           ,@PriceListID
           ,GETDATE()
           ,'import'
           ,null
           ,null
           ,null
           ,null
           ,null)


end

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
           ,@ProductArticleId
           ,null)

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
           ,8
           ,null)

end



if not exists (select 1 from COMM_CatalogRules where ProductAID = @ProductID and ProductBID = @HousingProductId)
begin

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
     VALUES
           (@ProductID
           ,@HousingProductId
           ,3
           ,@BrandID
           ,null
           ,null
           ,null
           ,null
           ,null
           ,0)
end

if not exists (select 1 from COMM_CatalogRules where ProductAID = @ProductID and ProductCategoryBID = @OfferProductCategoryId)
begin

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
     VALUES
           (@ProductID
           ,null
           ,2
           ,@BrandID
           ,null
           ,@OfferProductCategoryId
           ,null
           ,null
           ,null
           ,0)
end

commit