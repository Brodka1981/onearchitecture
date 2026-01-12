Use ArubaCommSys
GO

DECLARE @ProductAID int
DECLARE @ProductBID int
DECLARE @ProductCategoryAID int
DECLARE @ProductCategoryBID int
DECLARE @BrandId int
DECLARE @PriceListId int
DECLARE @ParentCategoryId int
DECLARE @oldOS int

select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'
select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'
select @ParentCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'SERVER'

--Incompatibilità tra Windows Server 2025 + CUDA e SQL Server 2016 e 2017
select @ProductAID = ProductID from COMM_Products where ProductCode = 'OSW14_22D'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @ProductAID, COMM_Products.ProductID,3,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductBID = COMM_Products.ProductID and CatalogRuleTypeID = 3)
   and ProductCode in (
'DB4_19A'
,'DB5_19A'
,'DB6_19A'
,'DB7_19A'
,'DB8_19A'
,'DB9_19A'
);

--Incompatibilità tra il nuovo SO Windows Server 2025 + CUDA ed i server non AI
select @oldOS = ProductID from COMM_Products where ProductCode = 'OSW10_22D'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @ProductAID, CR.ProductBID, 3, @BrandId, CR.ProductCategoryAID, CR.ProductCategoryBID, null, null, null, 0 
	from COMM_CatalogRules CR where CR.ProductAID = @oldOS and CR.CatalogRuleTypeID = 3
and not exists (select 1 from COMM_CatalogRules where ProductAID = @ProductAID and ISNULL(ProductBID,0) = ISNULL(CR.ProductBID,0) and ISNULL(ProductCategoryAID, 0) = ISNULL(CR.ProductCategoryAID, 0) and ISNULL(ProductCategoryBID, 0) = ISNULL(CR.ProductCategoryBID,0) and CatalogRuleTypeID = 3)

--Compatibilità tra il nuovo SO Windows Server 2025 + CUDA ed i server di tipo AI
select @ProductCategoryBID = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'AI-BUNDLE'

IF NOT EXISTS (select 1 from COMM_CatalogRules where ProductAID = @ProductAID and ProductCategoryBID = @ProductCategoryBID and CatalogRuleTypeID = 2)
BEGIN
	INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	VALUES (@ProductAID, null, 2, @BrandId, null, @ProductCategoryBID, null, null, null, 0)
END

--Incompatibilità tra i nuovi prodotti e gli altri server ancora in vendita
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCategoryID in (select ProductCategoryID from COMM_Productcategories where ParentCategoryID = @ParentCategoryId)
		and P.ProductCode <> 'PRA10316C_22D'
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
	'CO18_22D'
	,'MR40_22D'
	,'CR9_22D'	
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

--Incompatibilità tra i nuovi prodotti ed Housing ed Offerte
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCategoryID in (select ProductCategoryID from COMM_Productcategories where ProductCategoryCode in ('HOUSING', 'OFFERTE'))
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
	'CO18_22D'
	,'MR40_22D'
	,'CR9_22D'	
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

Select @ProductBID = ProductID from COMM_Products where ProductCode = 'PRA10316C_22D'

--Incompatibilità tra i prodotti vecchi ed il server PR - A103.16C
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, @ProductBID,3,@BrandId,null,null,null,null,null,0
  from COMM_Products PRD where ProductCode in(
	'CP67_22D'
	,'CP68_22D'
	,'MR32_22D'
	,'MR33_22D'
	,'MR34_22D'
	,'MR35_22D'
	,'MR36_22D'
	,'MR37_22D'
	,'MR38_22D'
	,'MR39_22D'
	,'DI57_22D'
	,'DI55_22D'
	,'DI59_22D'
	,'DE6_22D'
	,'NE12_22D'
	,'NE13_22D'
	,'CR5_22D'
	,'CR8_22D'
	,'OS25_22D'
	,'OS24_22D'
	,'OS2_22B'
	,'OSW3_19A'
	,'OSW4_19A'
	)
and not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = @ProductBID and CatalogRuleTypeID = 3)

--Incompatibilità tra i nuovi prodotti ed i server disabilitati all'acquisto
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductID
		from COMM_PriceListElements PLE 
		inner join COMM_Products P on PLE.ProductID = P.ProductID
		inner join COMM_ProductCategories PC on PC.ProductCategoryID = P.ProductCategoryID
		where PLE.PriceListID = @PriceListId and PLE.PricingTypeID = 3 and (PC.ProductCategoryId = @ParentCategoryId or PC.ParentCategoryID = @ParentCategoryId)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
	'MR40_22D'
	,'CR9_22D'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

GO

