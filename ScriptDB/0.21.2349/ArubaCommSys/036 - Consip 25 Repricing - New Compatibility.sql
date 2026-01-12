Use ArubaCommSys
GO

Declare @OldProduct int
Declare @NewProduct int
Declare @Server int
Declare @BrandId int
Declare @PricelistId int
Declare @ParentCategoryId int

select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'
select @PricelistId = PricelistId from COMM_Pricelists where PriceListCode = 'CLOUDDCS_CONSIP25'
select @ParentCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'SERVER'

--Renaming RAM e sostituzione compatibilità
UPDATE COMM_Products SET Name = 'Upgrade RAM 128 GB (DDR5 - on die ECC)', DisplayName = 'Upgrade RAM 128 GB (DDR5 - on die ECC)' where ProductCode = 'MR1_C25'

select @Server = ProductId from COMM_Products where ProductCode = 'SR20H_C25'
select @OldProduct = ProductId from COMM_Products where ProductCode = 'MR1_C25'
select @NewProduct = ProductId from COMM_Products where ProductCode = 'MR12_C25'

IF NOT EXISTS (select 1 from COMM_CatalogRules where ProductAID = @OldProduct and ProductBID = @Server and CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	VALUES (@OldProduct, @Server,3,@BrandId,null,null,null,null,null,0)
END

DELETE FROM COMM_CatalogRules where ProductAID = @NewProduct and ProductBID = @Server and CatalogRuleTypeID = 3

select @Server = ProductId from COMM_Products where ProductCode = 'SR21H_C25'

IF NOT EXISTS (select 1 from COMM_CatalogRules where ProductAID = @OldProduct and ProductBID = @Server and CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	VALUES (@OldProduct, @Server,3,@BrandId,null,null,null,null,null,0)
END

DELETE FROM COMM_CatalogRules where ProductAID = @NewProduct and ProductBID = @Server and CatalogRuleTypeID = 3

--Incompatibilità tra i nuovi prodotti e gli altri server CONSIP
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select distinct P.ProductId 
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCategoryID in (select ProductCategoryID from COMM_Productcategories where ParentCategoryID = @ParentCategoryId)
		and P.ProductCode not in(
			'SR8H_C25'
			,'SR7H_C25'
		)
) SRV inner join
	(
	select distinct ProductId from COMM_Products where ProductCode in (
		'MR14_C25'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

--Incompatibilità vecchio taglio di RAM pre-repricing
select @OldProduct = ProductId from COMM_Products where ProductCode = 'MR10_C25'

select @Server = ProductId from COMM_Products where ProductCode = 'SR7H_C25'

IF NOT EXISTS (select 1 from COMM_CatalogRules where ProductAID = @OldProduct and ProductBID = @Server and CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	VALUES (@OldProduct, @Server,3,@BrandId,null,null,null,null,null,0)
END

select @Server = ProductId from COMM_Products where ProductCode = 'SR8H_C25'

IF NOT EXISTS (select 1 from COMM_CatalogRules where ProductAID = @OldProduct and ProductBID = @Server and CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
	VALUES (@OldProduct, @Server,3,@BrandId,null,null,null,null,null,0)
END

GO