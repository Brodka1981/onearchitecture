Use ArubaCommSys
GO

DECLARE @ProductAID int
DECLARE @ProductBID int
DECLARE @ProductCategoryAID int
DECLARE @ProductCategoryBID int
DECLARE @BrandId int
DECLARE @PriceListId int
DECLARE @ParentCategoryId int
DECLARE @HPCCategory int

select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'
select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'
select @ParentCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'SERVER'

--compatibilità ed incompatibilità per categoria dei nuovi server HPC

SELECT @HPCCategory = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'HPCNODE'
SELECT @ProductCategoryBID = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'MCISERVER'

INSERT INTO COMM_CatalogRules(CatalogRuleTypeID, BrandID, ProductCategoryAID, ProductCategoryBID, MinQuantity, MaxQuantity, Locked)
SELECT CR.CatalogRuleTypeID, CR.BrandID, CR.ProductCategoryAID, @HPCCategory, CR.MinQuantity, CR.MaxQuantity, CR.Locked
FROM COMM_CatalogRules CR
INNER JOIN COMM_ProductCategories PC ON CR.ProductCategoryAID = PC.ProductCategoryID
WHERE CR.ProductCategoryAID is not null 
AND CR.ProductCategoryBID = @ProductCategoryBID
AND PC.ProductCategoryCode NOT IN ('DB', 'OS-Proxmox', 'OS-VMWare')
AND NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductCategoryAID = CR.ProductCategoryAID AND ProductCategoryBID = @HPCCategory AND CatalogRuleTypeID = CR.CatalogRuleTypeID)

INSERT INTO COMM_CatalogRules(CatalogRuleTypeID, BrandID, ProductCategoryAID, ProductCategoryBID, MinQuantity, MaxQuantity, Locked)
SELECT 2, @BrandId, PC.ProductCategoryID, @HPCCategory, NULL, NULL, 0
FROM COMM_ProductCategories PC
WHERE PC.ProductCategoryCode in ('OS-VMWare')
AND NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductCategoryAID = PC.ProductCategoryID AND ProductCategoryBID = @HPCCategory AND CatalogRuleTypeID = 2)

SELECT @HPCCategory = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'HPCINFRA'

INSERT INTO COMM_CatalogRules(CatalogRuleTypeID, BrandID, ProductCategoryAID, ProductCategoryBID, MinQuantity, MaxQuantity, Locked)
SELECT CR.CatalogRuleTypeID, CR.BrandID, CR.ProductCategoryAID, @HPCCategory, CR.MinQuantity, CR.MaxQuantity, CR.Locked
FROM COMM_CatalogRules CR
WHERE CR.ProductCategoryAID is not null 
AND CR.ProductCategoryBID = @ProductCategoryBID
AND CR.Locked = 1
AND NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductCategoryAID = CR.ProductCategoryAID AND ProductCategoryBID = @HPCCategory AND CatalogRuleTypeID = CR.CatalogRuleTypeID)

INSERT INTO COMM_CatalogRules(CatalogRuleTypeID, BrandID, ProductCategoryAID, ProductCategoryBID, MinQuantity, MaxQuantity, Locked)
SELECT 2, @BrandId, PC.ProductCategoryID, @HPCCategory, NULL, NULL, 0
FROM COMM_ProductCategories PC
WHERE PC.ProductCategoryCode in ('ACN', 'IPCLASS', 'VPNCLIENT', 'VMWL', 'VEEAMS', 'VEEAML', 'BANDE')
AND NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductCategoryAID = PC.ProductCategoryID AND ProductCategoryBID = @HPCCategory AND CatalogRuleTypeID = 2)

INSERT INTO COMM_CatalogRules(CatalogRuleTypeID, BrandID, ProductCategoryAID, ProductCategoryBID, MinQuantity, MaxQuantity, Locked)
SELECT 3, @BrandId, PC.ProductCategoryID, @HPCCategory, NULL, NULL, 0
FROM COMM_ProductCategories PC
WHERE PC.ProductCategoryCode in (
'MD'
,'DB'
,'PSK'
,'PSKM'
,'PSKLP'
,'BKA'
,'LOCATION'
)
AND NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductCategoryAID = PC.ProductCategoryID AND ProductCategoryBID = @HPCCategory AND CatalogRuleTypeID = 3)

Select @ProductCategoryAID = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'OS-VMWARE'

INSERT INTO COMM_CatalogRules(CatalogRuleTypeID, BrandID, ProductCategoryAID, ProductCategoryBID, MinQuantity, MaxQuantity, Locked)
SELECT 3, @BrandId, @ProductCategoryAID, PC.ProductCategoryID, NULL, NULL, 0
FROM COMM_ProductCategories PC
WHERE PC.ProductCategoryCode in (
'BASIC'
, 'STANDARD'
, 'PROFESSIONAL'
, 'STORAGE'
, 'ADVANCED'
, 'VDS-OPENSTACK'
, 'AI-BUNDLE'
, 'MCISERVER'
, 'HPCINFRA'
)
AND NOT EXISTS (SELECT 1 FROM COMM_CatalogRules WHERE ProductCategoryAID = @ProductCategoryAID AND ProductCategoryBID = PC.ProductCategoryID AND CatalogRuleTypeID = 3)

--Incompatibilità tra i nuovi prodotti e gli altri server ancora in vendita
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCategoryID in (select ProductCategoryID from COMM_Productcategories where ParentCategoryID = @ParentCategoryId)
		and P.ProductCode not in(
			'HPCPRI202_22D'
			,'HPCPRA1051_22D'
			,'HPCPRA1041_22D'
			,'HPCAIA1101_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
		'BF23_22D'		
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
		'BF23_22D'	
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

Select @ProductCategoryBID = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'OFFERTE'

--Incompatibilità tra i nuovi prodotti e categoria OFFERTE
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, null, 3, @BrandId, null, @ProductCategoryBID, null, null, null, 0
  from (
	select distinct ProductId from COMM_Products where ProductCode in (
		'BF23_22D'	
	)
) PRD
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductCategoryBID = @ProductCategoryBID and CatalogRuleTypeID = 3)

select @ProductAID = ProductId from COMM_Products where ProductCode = 'LOC5'

----Incompatibilità tra la location Bergamo a pagamento ed i nuovi server HPC
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @ProductAID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		where P.ProductCode in(
			'HPCPRI202_22D'
			,'HPCPRA1051_22D'
			,'HPCPRA1041_22D'
			,'HPCAIA1101_22D'
		)
) SRV 
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

select @ProductAID = ProductId from COMM_Products where ProductCode = 'LOC1'

----Incompatibilità tra la location Arezzo ed i nuovi server HPC
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @ProductAID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		where P.ProductCode in(
			'HPCPRI202_22D'
			,'HPCPRA1051_22D'
			,'HPCPRA1041_22D'
			,'HPCAIA1101_22D'
		)
) SRV 
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

--Massimo e minimo numero di dischi HPC

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,2,@BrandId,null,null,2,2,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCategoryID in (select ProductCategoryID from COMM_Productcategories where ParentCategoryID = @ParentCategoryId)
		and P.ProductCode in(
			'HPCAIA1101_22D'
			,'HPCPRI202_22D'
			,'HPCPRA1041_22D'
			,'HPCPRA1051_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
		'DI47_22D' 
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 2)

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,2,@BrandId,null,null,4,6,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCategoryID in (select ProductCategoryID from COMM_Productcategories where ParentCategoryID = @ParentCategoryId)
		and P.ProductCode in(
			'HPCAIA1101_22D'
			,'HPCPRA1051_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
		'DI55_22D' 
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 2)

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,2,@BrandId,null,null,4,10,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCategoryID in (select ProductCategoryID from COMM_Productcategories where ParentCategoryID = @ParentCategoryId)
		and P.ProductCode in(
			'HPCPRI202_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
		'DI55_22D' 
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 2)

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,2,@BrandId,null,null,2,6,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCategoryID in (select ProductCategoryID from COMM_Productcategories where ParentCategoryID = @ParentCategoryId)
		and P.ProductCode in(
			'HPCPRA1041_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
		'DI62_22D' 
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 2)

GO

