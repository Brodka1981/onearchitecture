Use ArubaCommSys
GO

DECLARE @ProductAID int
DECLARE @ProductBID int
DECLARE @ProductCategoryAID int
DECLARE @ProductCategoryBID int
DECLARE @BrandId int
DECLARE @PriceListId int
DECLARE @ParentCategoryId int
DECLARE @Professional int
DECLARE @Server int

select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'
select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'
select @ParentCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'SERVER'
select @Professional = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'PROFESSIONAL'

select @ProductAID = ProductId from COMM_Products where ProductCode = 'LOC3'

--Incompatibilità tra la nuova location a pagamento ed i server PROFESSIONAL
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @ProductAID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCategoryID = @Professional
) SRV 
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

----Incompatibilità tra la nuova location a pagamento ed alcuni server Advanced
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @ProductAID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		where P.ProductCode in(
			'AVI104_22D'
			,'AVA105_22D'
			,'AVA106_22D'
			,'AVA107_22D'
			,'AVA1061_22D'
			,'AVA1071_22D'
		)
) SRV 
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

select @ProductAID = ProductId from COMM_Products where ProductCode = 'LOC4'

--Incompatibilità tra la nuova location free ed i server in vendita che non siano PROFESSIONAL
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @ProductAID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCategoryID in (select ProductCategoryID from COMM_Productcategories where ProductCategoryCode in (
				'STORAGE'
				,'ADVANCED'
				,'MCISERVER'
				,'VDS-OPENSTACK'
		))
) SRV 
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

--Compatibilità tra la nuova location free ed il server AI-A110
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductId, SRV.ProductID,2,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCode = 'AIA110_22D'
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
	'LOC1'
	,'LOC4'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductId and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 2)

--Incompatibilità tra le nuove location, Housing ed Offerte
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
	'LOC3'
	,'LOC4'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

Select @PriceListId = PriceListID from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'

--Incompatibilità tra le nuove location ed i server disabilitati alla vendita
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
	select distinct ProductId from COMM_Products where ProductCode in (
	'LOC3'
	,'LOC4'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

GO