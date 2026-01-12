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
			'AVI201_22D'
			,'AVI203_22D'
			,'PRI201_22D'
			,'PRI202_22D'
			,'STI201_22D'
			,'STI202_22D'
			,'STI203_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
		'MR57_22D'	
		,'MR58_22D'	
		,'MR55_22D'	
		,'MR56_22D'	
		,'CO20_22D'	
		,'CO21_22D'	
		,'DI60_22D'	
		,'DI61_22D'	
		,'DI62_22D'	
		,'NE14_22D'	
		,'CR10_22D'	
	)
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
	select distinct ProductId from COMM_Products where ProductCode in (
		'MR57_22D'	
		,'MR58_22D'	
		,'MR55_22D'	
		,'MR56_22D'	
		,'CO20_22D'	
		,'CO21_22D'	
		,'DI60_22D'	
		,'DI61_22D'	
		,'DI62_22D'	
		,'NE14_22D'	
		,'CR10_22D'	
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

Select @ProductCategoryBID = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'OFFERTE'

--Incompatibilità tra i nuovi prodotti e categoria OFFERTE
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, null, 3, @BrandId, null, @ProductCategoryBID, null, null, null, 0
  from (
	select distinct ProductId from COMM_Products where ProductCode in (
		'MR57_22D'	
		,'MR58_22D'	
		,'MR55_22D'	
		,'MR56_22D'	
		,'CO20_22D'	
		,'CO21_22D'	
		,'DI60_22D'	
		,'DI61_22D'	
		,'DI62_22D'	
		,'NE14_22D'	
		,'CR10_22D'	
	)
) PRD
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductCategoryBID = @ProductCategoryBID and CatalogRuleTypeID = 3)

select @ProductAID = ProductId from COMM_Products where ProductCode = 'LOC3'

----Incompatibilità tra la location Bergamo a pagamento ed i nuovi server PROFESSIONAL
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @ProductAID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		where P.ProductCode in(
			'PRI201_22D'
			,'PRI202_22D'
		)
) SRV 
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

select @ProductAID = ProductId from COMM_Products where ProductCode = 'LOC4'

----Incompatibilità tra la location Bergamo free ed i nuovi server tranne i PROFESSIONAL
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @ProductAID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		where P.ProductCode in(
			'AVI201_22D'
			,'AVI203_22D'
			,'STI201_22D'
			,'STI202_22D'
			,'STI203_22D'
		)
) SRV 
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

select @ProductAID = ProductId from COMM_Products where ProductCode = 'NE14_22D'

----Compatibilità tra la nuova scheda di rete aggiuntiva ed il server AV - I203
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @ProductAID, SRV.ProductID,2,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		where P.ProductCode in(
			'AVI203_22D'
		)
) SRV 
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 2)


--Massimo numero di dischi per NVME
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,2,@BrandId,null,null,0,4,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCategoryID in (select ProductCategoryID from COMM_Productcategories where ParentCategoryID = @ParentCategoryId)
		and P.ProductCode in(
			'AVI203_22D'
			,'PRI201_22D'
			,'PRI202_22D'
			,'STI202_22D'
			,'STI203_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
		'DI55_22D' 
		,'DI59_22D'
		,'DI61_22D'
		,'DI62_22D'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 2)

GO

