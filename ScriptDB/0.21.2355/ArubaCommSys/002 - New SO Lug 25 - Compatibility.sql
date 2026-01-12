Use ArubaCommSys
GO

DECLARE @ProductAID int
DECLARE @ProductBID int
DECLARE @ProductCategoryAID int
DECLARE @ProductCategoryBID int
DECLARE @BrandId int
DECLARE @PriceListId int
DECLARE @ParentCategoryId int

select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'
select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'
select @ParentCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'SERVER'

--Incompatibilità tra i nuovi prodotti e gli altri server ancora in vendita
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCategoryID in (select ProductCategoryID from COMM_Productcategories where ParentCategoryID = @ParentCategoryId)
		and P.ProductCode not in(
			'AIA108_22D'
			,'AIA109_22D'
			,'AIA110_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode = 'OSW15_22D'
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

--Incompatibilità tra i nuovi prodotti i server disabilitati alla vendita
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
	select P.ProductID, P.Name, P.ProductCode, PC.ProductCategoryID, PC.ProductCategoryCode, PC.ParentCategoryID
	from COMM_PriceListElements PLE 
	inner join COMM_Products P on PLE.ProductID = P.ProductID
	inner join COMM_ProductCategories PC on PC.ProductCategoryID = P.ProductCategoryID
	where PLE.PriceListID = @PriceListId and PLE.PricingTypeID = 3 and (PC.ProductCategoryId = @ParentCategoryId or PC.ParentCategoryID = @ParentCategoryId)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode = 'OSW15_22D'
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

Select @ProductCategoryBID = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'OFFERTE'

--Incompatibilità tra i nuovi prodotti e categoria OFFERTE
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, null, 3, @BrandId, null, @ProductCategoryBID, null, null, null, 0
  from (
	select distinct ProductId from COMM_Products where ProductCode = 'OSW15_22D'
) PRD
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductCategoryBID = @ProductCategoryBID and CatalogRuleTypeID = 3)

select @ProductAID = ProductId from COMM_Products where ProductCode = 'OSW15_22D'
select @ProductCategoryBID = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'AI-BUNDLE'

--Compatibilità tra i server AI-BUNDLE ed il nuovo SO
IF not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductCategoryBID = @ProductCategoryBID and CatalogRuleTypeID = 2)
BEGIN
	INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	VALUES (@ProductAID, null, 2, @BrandId, null, @ProductCategoryBID, null, null, null, 0)
END

--Rimossa incompatibilità tra il SO Ubuntu 24.04 ed i server AI - A108 ed A109

select @ProductAID = ProductId from COMM_Products where ProductCode = 'OS24_22D'
select @ProductBID = ProductId from COMM_Products where ProductCode = 'AIA108_22D'

delete from COMM_CatalogRules where ProductAID = @ProductAID and ProductBID = @ProductBID and CatalogRuleTypeID = 3

select @ProductBID = ProductId from COMM_Products where ProductCode = 'AIA109_22D'

delete from COMM_CatalogRules where ProductAID = @ProductAID and ProductBID = @ProductBID and CatalogRuleTypeID = 3

--Compatibilità tra UBUNTU 24.04 ed i server AI - A108 ed A109

select @ProductAID = ProductId from COMM_Products where ProductCode = 'OS24_22D'
select @ProductBID = ProductId from COMM_Products where ProductCode = 'AIA108_22D'

IF not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductBID = @ProductBID and CatalogRuleTypeID = 2)
BEGIN
	INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	VALUES (@ProductAID, @ProductBID, 2, @BrandId, null, null, null, null, null, 0)
END

select @ProductBID = ProductId from COMM_Products where ProductCode = 'AIA109_22D'

IF not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductBID = @ProductBID and CatalogRuleTypeID = 2)
BEGIN
	INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	VALUES (@ProductAID, @ProductBID, 2, @BrandId, null, null, null, null, null, 0)
END


GO

