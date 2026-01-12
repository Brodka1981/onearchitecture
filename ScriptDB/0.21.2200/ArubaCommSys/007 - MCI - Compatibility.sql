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

--Incompatibilità tra i nuovi prodotti e gli altri server ancora in vendita
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCategoryID in (select ProductCategoryID from COMM_Productcategories where ParentCategoryID = @ParentCategoryId)
		and P.ProductCode not in(
		'MCIPRA104_22D'
		,'MCIPRA105_22D'
		,'MCIPRA10316C_22D'
		,'MCIAIA110_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
	'CO19_22D'
	,'MR41_22D'
	,'MR42_22D'
	,'MR43_22D'
	,'MR44_22D'
	,'MR45_22D'
	,'MR46_22D'
	,'MR47_22D'
	,'MR48_22D'
	,'MR49_22D'
	,'MR50_22D'
	,'MR51_22D'
	,'MR52_22D'
	,'MR53_22D'
	,'MR54_22D'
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
	'CO19_22D'
	,'MR41_22D'
	,'MR42_22D'
	,'MR43_22D'
	,'MR44_22D'
	,'MR45_22D'
	,'MR46_22D'
	,'MR47_22D'
	,'MR48_22D'
	,'MR49_22D'
	,'MR50_22D'
	,'MR51_22D'
	,'MR52_22D'
	,'MR53_22D'
	,'MR54_22D'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

Select @PriceListId = PriceListID from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'

--Incompatibilità tra i nuovi prodotti ed i server disabilitati alla vendita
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
	'CO19_22D'
	,'MR41_22D'
	,'MR42_22D'
	,'MR43_22D'
	,'MR44_22D'
	,'MR45_22D'
	,'MR46_22D'
	,'MR47_22D'
	,'MR48_22D'
	,'MR49_22D'
	,'MR50_22D'
	,'MR51_22D'
	,'MR52_22D'
	,'MR53_22D'
	,'MR54_22D'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

--Compatibilità nuovi tagli di RAM
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		where P.ProductCode in(
		'MCIPRA105_22D'
		,'MCIPRA10316C_22D'
		,'MCIAIA110_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
	'MR41_22D'
	,'MR42_22D'
	,'MR43_22D'
	,'MR45_22D'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		where P.ProductCode in(
		'MCIPRA104_22D'
		,'MCIPRA105_22D'
		,'MCIAIA110_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
	'MR46_22D'
	,'MR47_22D'
	,'MR48_22D'
	,'MR49_22D'
	,'MR50_22D'
	,'MR51_22D'
	,'MR52_22D'
	,'MR53_22D'
	,'MR54_22D'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

--Incompatibilità per il nuovo controller
select @ProductAID = ProductID from COMM_Products where ProductCode = 'CO19_22D'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @ProductAID, COMM_Products.ProductID,3,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductBID = COMM_Products.ProductID and CatalogRuleTypeID = 3)
   and ProductCode in (
	'MCIPRA104_22D'
	,'MCIPRA105_22D'
	,'MCIAIA110_22D'
);

--Incompatibilità per il nuovo taglio di RAM non condiviso da tutti i nuovi server
select @ProductAID = ProductID from COMM_Products where ProductCode = 'MR44_22D'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @ProductAID, COMM_Products.ProductID,3,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductBID = COMM_Products.ProductID and CatalogRuleTypeID = 3)
   and ProductCode = 'MCIPRA10316C_22D';

--Compatibilità prodotti di base
Select @NewCategory = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'MCISERVER';

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT NULL, NULL, 2, @BrandId, PC.ProductCategoryID, @NewCategory, null, null, null, 0 
FROM COMM_ProductCategories PC 
where PC.ProductCategoryCode in (
'MD'
,'LOCATION'
)
and not exists (select 1 from COMM_CatalogRules where ProductCategoryAId = PC.ProductCategoryID and ProductCategoryBID = @NewCategory and CatalogRuleTypeID = 2)

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT NULL, NULL, 2, @BrandId, PC.ProductCategoryID, @NewCategory, 0, 1, null, 1 
FROM COMM_ProductCategories PC 
where PC.ProductCategoryCode in (
'SLA'
,'FW'
,'SW'
,'BK'
)
and not exists (select 1 from COMM_CatalogRules where ProductCategoryAId = PC.ProductCategoryID and ProductCategoryBID = @NewCategory and CatalogRuleTypeID = 2)

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT NULL, NULL, 2, @BrandId, PC.ProductCategoryID, @NewCategory, 1, 1, null, 0 
FROM COMM_ProductCategories PC 
where PC.ProductCategoryCode in (
'OS-Proxmox'
,'BANDE'
)
and not exists (select 1 from COMM_CatalogRules where ProductCategoryAId = PC.ProductCategoryID and ProductCategoryBID = @NewCategory and CatalogRuleTypeID = 2)

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT NULL, NULL, 2, @BrandId, PC.ProductCategoryID, @NewCategory, 0, 1, null, 0 
FROM COMM_ProductCategories PC 
where PC.ProductCategoryCode in (
'DB'
)
and not exists (select 1 from COMM_CatalogRules where ProductCategoryAId = PC.ProductCategoryID and ProductCategoryBID = @NewCategory and CatalogRuleTypeID = 2)

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT NULL, NULL, 2, @BrandId, PC.ProductCategoryID, @NewCategory, 0, 9, null, 0
FROM COMM_ProductCategories PC 
where PC.ProductCategoryCode in (
'BKA'
)
and not exists (select 1 from COMM_CatalogRules where ProductCategoryAId = PC.ProductCategoryID and ProductCategoryBID = @NewCategory and CatalogRuleTypeID = 2)

--Incompatibilità con licenze Plesk

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
SELECT NULL, NULL, 3, @BrandId, PC.ProductCategoryID, @NewCategory, 0, 9, null, 0
FROM COMM_ProductCategories PC 
where PC.ProductCategoryCode in (
'PSK'
,'PSKM'
,'PSKLP'
)
and not exists (select 1 from COMM_CatalogRules where ProductCategoryAId = PC.ProductCategoryID and ProductCategoryBID = @NewCategory and CatalogRuleTypeID = 3)

--Incompatibilità vecchi prodotti con i nuovi server
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		where P.ProductCode in(
		'MCIPRA104_22D'
		,'MCIPRA105_22D'
		,'MCIPRA10316C_22D'
		,'MCIAIA110_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
		'CP62_22D'
		,'CP68_22D'
		,'MR31_22D'
		,'MR32_22D'
		,'MR40_22D'
		,'DI56_22D'
		,'DI57_22D'
		,'DI43_22D'
		,'DI48_22D'
		,'DI44_22D'
		,'DI45_22D'
		,'DI58_22D'
		,'DI59_22D'
		,'IP2_22D'
		,'CR9_22D'
		,'OS25_22D'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

--Incompatibilità RAM specifiche per server
select @ProductBID = ProductID from COMM_Products where ProductCode = 'MCIPRA104_22D'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select COMM_Products.ProductID, @ProductBID,3,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where ProductAId = COMM_Products.ProductID and ProductBID = @ProductBID and CatalogRuleTypeID = 3)
   and ProductCode in (
	'MR37_22D'
	,'MR38_22D'
	,'MR39_22D'
);

select @ProductBID = ProductID from COMM_Products where ProductCode = 'MCIPRA105_22D'
select @ProductAID = ProductID from COMM_Products where ProductCode = 'MR28_22D'

IF NOT EXISTS (select 1 from COMM_CatalogRules where ProductAId = @ProductAID and ProductBID = @ProductBID and CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	VALUES(@ProductAID, @ProductBID,3,@BrandId,null,null,null,null,null,0)
END

select @ProductBID = ProductID from COMM_Products where ProductCode = 'MCIPRA10316C_22D'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select COMM_Products.ProductID, @ProductBID,3,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where ProductAId = COMM_Products.ProductID and ProductBID = @ProductBID and CatalogRuleTypeID = 3)
   and ProductCode in (
	'MR33_22D'
	,'MR34_22D'
	,'MR35_22D'
	,'MR36_22D'
	,'MR37_22D'
	,'MR38_22D'
	,'MR39_22D'
);

select @ProductBID = ProductID from COMM_Products where ProductCode = 'MCIAIA110_22D'
select @ProductAID = ProductID from COMM_Products where ProductCode = 'MR28_22D'

IF NOT EXISTS (select 1 from COMM_CatalogRules where ProductAId = @ProductAID and ProductBID = @ProductBID and CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	VALUES(@ProductAID, @ProductBID,3,@BrandId,null,null,null,null,null,0)
END

--Settaggio massimo e minimo dei dischi per i nuovi server
Select @Disk = ProductId from COMM_Products where ProductCode = 'DI47_22D'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @Disk, COMM_Products.ProductID,2,@BrandId,null,null,2,2,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where ProductAId = @Disk and ProductBID = COMM_Products.ProductID and CatalogRuleTypeID = 2)
   and ProductCode in (
		'MCIPRA104_22D'
		,'MCIPRA105_22D'
		,'MCIPRA10316C_22D'
		,'MCIAIA110_22D'
);

Select @Disk = ProductId from COMM_Products where ProductCode = 'DI49_22D'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @Disk, COMM_Products.ProductID,2,@BrandId,null,null,3,22,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where ProductAId = @Disk and ProductBID = COMM_Products.ProductID and CatalogRuleTypeID = 2)
   and ProductCode in (
		'MCIPRA104_22D'
		,'MCIPRA105_22D'
		,'MCIAIA110_22D'
);

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @Disk, COMM_Products.ProductID,2,@BrandId,null,null,3,12,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where ProductAId = @Disk and ProductBID = COMM_Products.ProductID and CatalogRuleTypeID = 2)
   and ProductCode = 'MCIPRA10316C_22D';

GO