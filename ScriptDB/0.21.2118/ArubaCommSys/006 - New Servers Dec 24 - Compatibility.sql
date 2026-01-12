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

--Incompatibilità tra Windows Server 2025 e SQL Server 2016 e 2017
select @ProductAID = ProductID from COMM_Products where ProductCode = 'OSW12_22D'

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

--Incompatibilità tra Windows Server 2025 e nuovo server AIA110
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @ProductAID, COMM_Products.ProductID,3,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductBID = COMM_Products.ProductID and CatalogRuleTypeID = 3)
   and ProductCode = 'AIA110_22D';

--Incompatibilità tra Windows Server 2025 e SQL Server 2016 e 2017
select @ProductAID = ProductID from COMM_Products where ProductCode = 'OSW13_22D'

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

--Incompatibilità tra Windows Server 2025 e nuovo server AIA110
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @ProductAID, COMM_Products.ProductID,3,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductBID = COMM_Products.ProductID and CatalogRuleTypeID = 3)
   and ProductCode = 'AIA110_22D';

--Incompatibilità tra il server PR - A104 ed i 3 tagli più grandi della nuova RAM DDR5
select @ProductBID = ProductID from COMM_Products where ProductCode = 'PRA104_22D'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select COMM_Products.ProductID, @ProductBID,3,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = COMM_Products.ProductID and COMM_CatalogRules.ProductBID = @ProductBID and CatalogRuleTypeID = 3)
   and ProductCode in (
'MR37_22D'
,'MR38_22D'
,'MR39_22D'
);

--Incompatibilità tra il server AI - A110 ed i vecchi sistemi operativi AI - Framework
select @ProductBID = ProductID from COMM_Products where ProductCode = 'AIA110_22D'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select COMM_Products.ProductID, @ProductBID,3,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = COMM_Products.ProductID and COMM_CatalogRules.ProductBID = @ProductBID and CatalogRuleTypeID = 3)
   and ProductCode in (
'OS22_22D'
,'OS23_22D'
);

--Incompatibilità tra i nuovi prodotti e gli altri server ancora in vendita
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCategoryID in (select ProductCategoryID from COMM_Productcategories where ParentCategoryID = @ParentCategoryId)
		and P.ProductCode not in(
		'PRA104_22D'
		,'PRA105_22D'
		,'AIA110_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
	'CO17_22D'
	,'MR32_22D'
	,'MR33_22D'
	,'MR34_22D'
	,'MR35_22D'
	,'MR36_22D'
	,'MR37_22D'
	,'MR38_22D'
	,'MR39_22D'
	,'DI58_22D'	
	,'DI59_22D'	
	,'CR8_22D'	
	,'OS24_22D'	
	,'OS25_22D'	
	,'OSW12_22D'
	,'OSW13_22D'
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
	'CO17_22D'
	,'MR32_22D'
	,'MR33_22D'
	,'MR34_22D'
	,'MR35_22D'
	,'MR36_22D'
	,'MR37_22D'
	,'MR38_22D'
	,'MR39_22D'
	,'DI58_22D'	
	,'DI59_22D'	
	,'CR8_22D'	
	,'OS24_22D'	
	,'OS25_22D'	
	,'OSW12_22D'
	,'OSW13_22D'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

--Incompatibilità tra i prodotti vecchi e i nuovi PROFESSIONAL
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		where P.ProductCode in(
		'PRA104_22D'
		,'PRA105_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
	'NE10_22D'
	,'NE11_22D'
	,'CP67_22D'
	,'CP68_22D'
	,'OS24_22D'
	,'OS25_22D'
	,'OS2_22B'
	,'OSW3_19A'
	,'OSW4_19A'
	,'CR5_22D'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

--Incompatibilità tra il server AI - A110 ed i vecchi prodotti
select @ProductBID = ProductID from COMM_Products where ProductCode = 'AIA110_22D'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select COMM_Products.ProductID, @ProductBID,3,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = COMM_Products.ProductID and COMM_CatalogRules.ProductBID = @ProductBID and CatalogRuleTypeID = 3)
   and ProductCode in (
	'CP67_22D'
	,'CP68_22D'
	,'OS10_22D'
	,'DI56_22D'
);

--Compatibilità tra il server AI - A110 ed i vecchi prodotti
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select COMM_Products.ProductID, @ProductBID,2,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = COMM_Products.ProductID and COMM_CatalogRules.ProductBID = @ProductBID and CatalogRuleTypeID = 2)
   and ProductCode in (
	'NE12_22D'
	,'NE13_22D'
	,'OS24_22D'
);

--Compatibilità tra il server AI-BUNDLE e le licenze SQL
select @ProductCategoryAID = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'DB'
select @ProductCategoryBID = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'AI-BUNDLE'

IF NOT EXISTS(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductCategoryAID = @ProductCategoryAID and COMM_CatalogRules.ProductCategoryBID = @ProductCategoryBID and CatalogRuleTypeID = 2)
BEGIN
	INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	VALUES(null, null, 2, @BrandId, @ProductCategoryAID, @ProductCategoryBID, 0, 1, null, 0);
END

--Rimossa incompatibilità tra server AI e Licenze Desktop Remoto
select @ProductCategoryAID = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'OSL'
select @ProductCategoryBID = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'AI-BUNDLE'

delete from COMM_CatalogRules where ProductCategoryAID = @ProductCategoryAID and ProductCategoryBID = @ProductCategoryBID and CatalogRuleTypeID = 3

--Incompatibilità tra i server AI-BUNDLE e le licenze SQL per VDS
select @ProductAID = ProductId from COMM_Products where ProductCode = 'VDSDB1_22D'
select @ProductCategoryBID = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'AI-BUNDLE'

IF NOT EXISTS(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAID = @ProductAID and COMM_CatalogRules.ProductCategoryBID = @ProductCategoryBID and CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	VALUES(@ProductAID, null, 3, @BrandId, null, @ProductCategoryBID, null, null, null, 0);
END

select @ProductAID = ProductId from COMM_Products where ProductCode = 'VDSDB2_22D'
select @ProductCategoryBID = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'AI-BUNDLE'

IF NOT EXISTS(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAID = @ProductAID and COMM_CatalogRules.ProductCategoryBID = @ProductCategoryBID and CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	VALUES(@ProductAID, null, 3, @BrandId, null, @ProductCategoryBID, null, null, null, 0);
END

GO

