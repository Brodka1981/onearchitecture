use ArubaCommSys
GO

declare @ProductAID int
declare @CatalogRuleTypeID int
declare @BrandID int
declare @ProductCategoryBID int

select @ProductAID=ProductID from dbo.COMM_Products where ProductCode='SW1_15A'
select @CatalogRuleTypeID=CatalogRuleTypeID from dbo.COMM_CatalogRuleTypes where Name='Addon'
select @BrandID=BrandID from dbo.COMM_Brands where [BrandCode] = 'Aruba'
select @ProductCategoryBID=ProductCategoryID from dbo.COMM_ProductCategories where ProductCategoryCode='OFFERTE'

if not exists(
SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] 
WHERE ProductAID = @ProductAID and 
	  ProductBID is null and
	  CatalogRuleTypeID = @CatalogRuleTypeID AND 
	  BrandID = @BrandID and
	  ProductCategoryAID is null and
	  ProductCategoryBID= @ProductCategoryBID  )
	
INSERT INTO [dbo].[COMM_CatalogRules] 
([ProductAID], [ProductBID], [CatalogRuleTypeID],  [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) VALUES 
(@ProductAID,  NULL 	   , @CatalogRuleTypeID,   @BrandID ,  NULL,				@ProductCategoryBID,  0,             1,             NULL)  


update COMM_CatalogRules
   set Locked=1
where ProductAID in (select ProductID from COMM_Products where ProductCode in ('SW1_15A'))
  and CatalogRuleTypeID = 2
