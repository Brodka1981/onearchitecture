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
select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'CLOUDDCS_CONSIP25'
select @ParentCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'SERVER'

--Settaggio massimo e minimo dei dischi per i nuovi server
Select @Disk = ProductId from COMM_Products where ProductCode = 'DI13_C25'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @Disk, COMM_Products.ProductID,2,@BrandId,null,null,2,2,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where ProductAId = @Disk and ProductBID = COMM_Products.ProductID and CatalogRuleTypeID = 2)
   and ProductCode in (
		'SR1H_C25'
		, 'SR2H_C25'
);

Select @Disk = ProductId from COMM_Products where ProductCode = 'DI14_C25'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @Disk, COMM_Products.ProductID,2,@BrandId,null,null,2,2,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where ProductAId = @Disk and ProductBID = COMM_Products.ProductID and CatalogRuleTypeID = 2)
   and ProductCode in (
		'SR5H_C25'
		, 'SR6H_C25'
);

Select @Disk = ProductId from COMM_Products where ProductCode = 'DI15_C25'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @Disk, COMM_Products.ProductID,2,@BrandId,null,null,2,2,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where ProductAId = @Disk and ProductBID = COMM_Products.ProductID and CatalogRuleTypeID = 2)
   and ProductCode in (
		'SR7H_C25'
		, 'SR8H_C25'
);

--Incompatibilità Windows Server 2025 e SQL Server 2016 / 2017
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select OS.ProductID, DBS.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct ProductId 
		from COMM_Products 
		where ProductCode in(
			'DB1_C25',
			'DB2_C25',
			'DB5_C25',
			'DB6_C25',
			'DB9_C25',
			'DB10_C25'
		)
) DBS inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
			'OSW3_C25',
			'OSW4_C25',
			'OSW9_C25',
			'OSW10_C25'
	)
) OS on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = OS.ProductID and COMM_CatalogRules.ProductBID = DBS.ProductID and CatalogRuleTypeID = 3)

--Compatibilità AI-Bundle Consip con i SO CUDA
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select OS.ProductID, SRV.ProductID,2,@BrandId,null,null,null,null,null,0
  from (
		select distinct ProductId 
		from COMM_Products 
		where ProductCode in(
			'SR1H_C25',
			'SR2H_C25',
			'SR3H_C25',
			'SR4H_C25'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
		'OS4_C25',
		'OS3_C25',
		'OS5_C25',
		'OS6_C25',
		'OS7_C25',
		'OSW1_C25',
		'OSW2_C25',
		'OSW3_C25',
		'OSW4_C25'
	)
) OS on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = OS.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 2)

--Compatibilità AI-Bundle Consip con gli indirizzi IP aggiuntivi
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select IPA.ProductID, SRV.ProductID,2,@BrandId,null,null,null,null,null,0
  from (
		select distinct ProductId 
		from COMM_Products 
		where ProductCode in(
			'SR1H_C25',
			'SR2H_C25',
			'SR3H_C25',
			'SR4H_C25'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
			'IP_C25',
			'IP_C25_1',
			'IP_C25_2',
			'IP_C25_3',
			'IP_C25_4',
			'IP_C25_6',
			'IP_C25_8'
	)
) IPA on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = IPA.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 2)

--Compatibilità AI-A110 Consip con le schede di rete e le locations
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select NE.ProductID, SRV.ProductID,2,@BrandId,null,null,null,null,null,0
  from (
		select distinct ProductId 
		from COMM_Products 
		where ProductCode in(
			'SR3H_C25'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
		'LOC1_C25',
		'LOC2_C25',
		'NE1_C25',
		'NE2_C25'
	)
) NE on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = NE.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 2)

--Compatibilità AI-A110E.64 Consip con le locations, schede di rete
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select ADDON.ProductID, SRV.ProductID,2,@BrandId,null,null,null,null,null,0
  from (
		select distinct ProductId 
		from COMM_Products 
		where ProductCode in(
			'SR4H_C25'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
			'LOC1_C25',
			'LOC2_C25',
			'NE3_C25'
	)
) ADDON on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = ADDON.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 2)

GO