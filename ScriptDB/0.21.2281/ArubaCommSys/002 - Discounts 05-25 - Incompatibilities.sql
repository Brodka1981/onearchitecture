USE ArubaCommSys
GO

DECLARE @OS int
DECLARE @ParentCategoryId int
DECLARE @PriceListId int
DECLARE @BrandId int

select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'
select @ParentCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'SERVER'
select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'

select @OS = ProductID from COMM_Products where ProductCode = 'OSW12_22D'

--rimozione dell'incompatibilità tra i server in vendita ed il sistema operativo Windows Server 2025
delete from COMM_CatalogRules where ProductAID = @OS and ProductBID in (

		select distinct P.ProductId
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCategoryID in (select ProductCategoryID from COMM_Productcategories where ParentCategoryID = @ParentCategoryId)
		AND P.ProductCategoryID not in (select ProductCategoryID from COMM_Productcategories where ProductCategoryCode in (
			'VDS-OPENSTACK'
			,'AI-BUNDLE'
			,'MCISERVER'
		))
) and CatalogRuleTypeID = 3

select @OS = ProductID from COMM_Products where ProductCode = 'OSW13_22D'

--rimozione dell'incompatibilità tra i server in vendita ed il sistema operativo Windows Server 2025
delete from COMM_CatalogRules where ProductAID = @OS and ProductBID in (

		select distinct P.ProductId
		from COMM_Products P 
		inner join COMM_PriceListElements PE on PE.ProductID = P.ProductID and PE.PriceListID = @PriceListId and PE.PricingTypeID = 2 and (ValidityEndUtc is null or ValidityEndUtc >= GETUTCDATE())
		where P.ProductCategoryID in (select ProductCategoryID from COMM_Productcategories where ParentCategoryID = @ParentCategoryId)
		AND P.ProductCategoryID not in (select ProductCategoryID from COMM_Productcategories where ProductCategoryCode in (
			'VDS-OPENSTACK'
			,'AI-BUNDLE'
			,'MCISERVER'
		))
) and CatalogRuleTypeID = 3

--Incompatibilità tra la RAM DDR5 ed i server disabilitati alla vendita
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, SRV.ProductID,3,@BrandId,null,null,null,null,null,0
  from (
		select P.ProductID
		from COMM_PriceListElements PLE 
		inner join COMM_Products P on PLE.ProductID = P.ProductID
		inner join COMM_ProductCategories PC on PC.ProductCategoryID = P.ProductCategoryID
		where PLE.PriceListID = @PriceListId and PLE.PricingTypeID = 3 and (PC.ProductCategoryId = @ParentCategoryId or PC.ParentCategoryID = @ParentCategoryId)  
) SRV
inner join  (
	select distinct ProductId from COMM_Products where ProductCode in (
	'MR32_22D'
	,'MR33_22D'
	,'MR34_22D'
	,'MR35_22D'
	,'MR36_22D'
	,'MR37_22D'
	,'MR38_22D'
	,'MR39_22D'
	)
) PRD on 1=1
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductBID = SRV.ProductID and CatalogRuleTypeID = 3)

GO