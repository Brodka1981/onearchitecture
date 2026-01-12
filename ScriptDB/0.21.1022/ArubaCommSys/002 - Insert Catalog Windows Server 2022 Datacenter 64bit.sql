use ArubaCommSys

begin tran

declare @ProductArticleId int = 5578 --Inserire qui l'idarticolo creato su technorail
declare @ProductCode varchar(50) = 'OSW9'
declare @ProductName nvarchar(128) = 'Windows Server 2022 Datacenter 64bit'
declare @ProductCategoryCode nvarchar(128) = 'OS-Win-2022'
declare @ProductCategoryName nvarchar(128) = 'Sistema Operativo Win 2022'
declare @PriceListCode nvarchar(128) = 'DCSERVICE_21B'
declare @Price decimal(18,2) = 18 --Prezzo per Core

--DONT TOUCH--
declare @ParentProductCategoryId int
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
select @ParentProductCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'OS-Win'

select @ProductCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @ProductCategoryCode
if @ProductCategoryId is null
begin
		
	INSERT INTO [dbo].[COMM_ProductCategories]
           ([ProductCategoryCode]
           ,[Name]
           ,[ParentCategoryID]
           ,[SellerSubjectID])
     VALUES
           (@ProductCategoryCode
           ,@ProductCategoryName
           ,@ParentProductCategoryId
           ,@CompanyId)

	SET @ProductCategoryId = SCOPE_IDENTITY()
end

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


if not exists (select 1 from COMM_PriceModifierRules where ProductID = @ProductID and PriceListID = @PriceListID)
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
           (@BrandID
           ,null
           ,@PriceListID
           ,@ProductId
           ,null
           ,null
           ,null
           ,null
           ,null
           ,2
           ,null
           ,0
           ,'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.MinCoreWinServerLicenseModifier'
           ,null)
end

GO


commit