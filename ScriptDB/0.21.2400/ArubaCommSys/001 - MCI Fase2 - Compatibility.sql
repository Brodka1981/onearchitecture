Use ArubaCommSys
GO

DECLARE @ProductAID int
DECLARE @ProductBID int
DECLARE @ProductCategoryAID int
DECLARE @ProductCategoryBID int
DECLARE @BrandId int
DECLARE @PriceListId int
DECLARE @ParentCategoryId int
DECLARE @NewCategory int
DECLARE @Disk int

select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'
select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'
select @ParentCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'SERVER'

--Incompatibilità tra i server MCI e le location diverse da Bergamo free
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, null,3,@BrandId,null,SRV.ProductCategoryID,null,null,null,0
  from (
		select distinct P.ProductCategoryID
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCategoryID in (select ProductCategoryID from COMM_Productcategories where ParentCategoryID = @ParentCategoryId)
		and P.ProductCode in(
		'MCIPRA104_22D'
		,'MCIPRA105_22D'
		,'MCIPRA10316C_22D'
		,'MCIAIA110_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
	'LOC1'
	,'LOC2'
	,'LOC3'
	,'LOC5'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductCategoryBID = SRV.ProductCategoryID and CatalogRuleTypeID = 3)

--Incompatibilità vecchi tagli di RAM
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		where P.ProductCode in(
		'MCIPRA10316C_22D'
		,'MCIPRA104_22D'
		,'MCIPRA105_22D'
		,'MCIAIA110_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
		'MR55_22D'
		,'MR56_22D'
		,'MR57_22D'
		,'MR58_22D'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

--Incompatibilità vecchi HD
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		where P.ProductCode in(
		'MCIPRA10316C_22D'
		,'MCIPRA104_22D'
		,'MCIPRA105_22D'
		,'MCIAIA110_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
		'DI51_22D'
		,'DI52_22D'
		,'DI60_22D'
		,'DI61_22D'
		,'DI62_22D'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

--Incompatibilità altri articoli
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		where P.ProductCode in(
		'MCIPRA10316C_22D'
		,'MCIPRA104_22D'
		,'MCIPRA105_22D'
		,'MCIAIA110_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode = 'CR10_22D'
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

GO