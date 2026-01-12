Use ArubaCommSys
GO

DECLARE @ProductAID int
DECLARE @ProductBID int
DECLARE @ProductCategoryAID int
DECLARE @ProductCategoryBID int
DECLARE @BrandId int
DECLARE @PriceListId int
DECLARE @ParentCategoryId int
DECLARE @Disk int

--Settaggio massimo e minimo dei dischi per i nuovi server
Select @Disk = ProductId from COMM_Products where ProductCode = 'DI56_22D'

select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'
select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'
select @ParentCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'SERVER'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @Disk, COMM_Products.ProductID,2,@BrandId,null,null,2,2,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where ProductAId = @Disk and ProductBID = COMM_Products.ProductID and CatalogRuleTypeID = 2)
   and ProductCode in (
		'AIA1081_22D'
		, 'AIA1091_22D'
);

--Compatibilità tra il SO Ubuntu + CUDA ed i nuovi server AI
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,2,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		where P.ProductCode in(
			'AIA1081_22D'
			, 'AIA1091_22D'
			, 'AIA1101_22D'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode = 'OS24_22D'
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 2)

--Compatibilità per il nuovo server AI - A110.1
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,2,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		where P.ProductCode = 'AIA1101_22D'
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
		'LOC1', 'LOC4', 'DE6_22D', 'DE7_22D', 'NE12_22D', 'NE13_22D'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 2)

--Fix Compatibilità RAM e AI - A108.1

Select @ProductAID = ProductId from COMM_Products where ProductCode = 'MR31_22D'
Select @ProductBID = ProductId from COMM_Products where ProductCode = 'AIA1081_22D'

delete from COMM_CatalogRules where ProductAID = @ProductAID and ProductBID = @ProductBID and CatalogRuleTypeID = 3

Select @ProductAID = ProductId from COMM_Products where ProductCode = 'MR55_22D'

IF NOT EXISTS (select 1 from COMM_CatalogRules where ProductAID = @ProductAID and ProductBID = @ProductBID and CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])
	VALUES (@ProductAID, @ProductBID, 3, @BrandId,null,null,null,null,null,0)
END

GO
