use ArubaCommSys

declare @ProductCode nvarchar(50) = 'CLDBK-SD-50000' 
declare @ProductName nvarchar(50) = 'Cloud Backup 50000' 
declare @ProductPriceFirstPurchase decimal(18,2) = 3999.99
declare @ProductPriceRenew decimal(18,2) = 3999.99
declare @ProductTechnorailArticleId int = 4966

--Not TOUCH
declare @ProductId int 
declare @ProductCategoryCode nvarchar(50) = 'CLDBK-SD' 
declare @ProductCategoryName nvarchar(50) = 'Dedicated Server - Cloud Backup' 
declare @ProductCategoryId int 
declare @SubProductCategoryId int
declare @MasterSDProductCategoryId int
declare @PriceListId int
declare @BrandId int

declare @CompanyId int
declare @VatRateId int
declare @PriceListElementsFirstPurchaseId int
declare @PriceListElementsRenewId int
declare @PeriodTypeId int

SELECT @CompanyId = SubjectId FROM [ArubaCommSys].[dbo].[CUST_Subjects] where SubjectCode = 'ARUBA'
SELECT @VatRateId = VatRateID FROM COMM_VatRate where Rate = 0.22
SELECT @PeriodTypeId = PeriodTypeID FROM COMM_PeriodTypes where Description = 'mese/i'
select @MasterSDProductCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'DED-SRV'
SELECT @BrandId = BrandId FROM COMM_Brands where BrandCode = 'Aruba'

--Get Last PriceList
select top 1 @PriceListId = PriceListID 
  from COMM_PriceLists 
 where ProductCategoryID = @MasterSDProductCategoryId
order by ValidityBeginUtc desc

select @SubProductCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'ACCESSORIES'

--Insert Category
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
           ,@SubProductCategoryId
           ,@CompanyId)

	set @ProductCategoryId = SCOPE_IDENTITY()
end

--Insert Product
select @ProductId = ProductId from COMM_Products where ProductCategoryID = @ProductCategoryId and ProductCode = @ProductCode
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
           ,@VatRateId
           ,@CompanyId
           ,@ProductCategoryId
           ,@ProductName)

	set @ProductId = SCOPE_IDENTITY()
end

-- Insert PriceListElements

--First Purchase
select @PriceListElementsFirstPurchaseId = PriceListElementID from COMM_PriceListElements where PriceListID = @PriceListId and ProductID = @ProductId and PricingTypeID = 2
if @PriceListElementsFirstPurchaseId is null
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
           (@ProductPriceFirstPurchase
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
else
begin
	update [COMM_PriceListElements]
	   set Price = @ProductPriceFirstPurchase
     where PriceListElementID = @PriceListElementsFirstPurchaseId
end


--Renew
select @PriceListElementsRenewId = PriceListElementID from COMM_PriceListElements where PriceListID = @PriceListId and ProductID = @ProductId and PricingTypeID = 3
if @PriceListElementsRenewId is null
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
           (@ProductPriceRenew
           ,12
           ,1
           ,@PeriodTypeId
           ,3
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
else
begin
	update [COMM_PriceListElements]
	   set Price = @ProductPriceRenew
     where PriceListElementID = @PriceListElementsRenewId
end

--Mapping
if not exists (select 1 from COMM_ProductTechnorailSingleMappings where ProductID = @ProductId and TechnorailID = @ProductTechnorailArticleId and MappingTypeID = 1)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           ([MappingTypeID]
           ,[ProductID]
           ,[TechnorailID]
           ,[IDVarianteArticolo_Technorail])
     VALUES
           (1
           ,@ProductId
           ,@ProductTechnorailArticleId
           ,null)

end

--Catalog Rules
if not exists (select 1 from COMM_CatalogRules where ProductCategoryAID = @ProductCategoryId and ProductCategoryBID = @MasterSDProductCategoryId and CatalogRuleTypeID = 2)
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
           (null
           ,null
           ,2
           ,@BrandId
           ,@ProductCategoryId
           ,@MasterSDProductCategoryId
           ,0
           ,1
           ,null
           ,0)

end