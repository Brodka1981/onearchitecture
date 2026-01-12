Use ArubaCommSys
GO

DECLARE @ProductAID int
DECLARE @BrandId int

select @ProductAID = ProductID from COMM_Products where ProductCode = 'CP67_22D'
select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @ProductAID, COMM_Products.ProductID,3,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductBID = COMM_Products.ProductID and CatalogRuleTypeID = 3)
   and ProductCode in (
'AVI101_22D',
'AVI102_22D',
'AVI103_22D',
'PRI101_22D',
'PRI102_22D',
'PRA103_22D',
'STI101_22D',
'STI102_22D',
'VDS1_22D',
'AVI104_22D',
'AVA105_22D',
'AVA106_22D',
'AVA107_22D',
'PRA1031_22D',
'PRA1032_22D',
'AVI1021_22D',
'AVA1061_22D',
'AVA1071_22D',
'PRI1021_22D',
'PRA1033_22D',
'STI1021_22D'
);


select @ProductAID = ProductID from COMM_Products where ProductCode = 'DI55_22D'
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @ProductAID, COMM_Products.ProductID,3,@BrandId,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @ProductAID and COMM_CatalogRules.ProductBID = COMM_Products.ProductID and CatalogRuleTypeID = 3)
   and ProductCode in (
'AVI101_22D',
'AVI102_22D',
'AVI103_22D',
'PRI101_22D',
'PRI102_22D',
'PRA103_22D',
'STI101_22D',
'STI102_22D',
'VDS1_22D',
'AVI104_22D',
'AVA105_22D',
'AVA106_22D',
'AVA107_22D',
'PRA1031_22D',
'PRA1032_22D',
'AVI1021_22D',
'AVA1061_22D',
'AVA1071_22D',
'PRI1021_22D',
'PRA1033_22D',
'STI1021_22D',
'STI1011_22D'
);


GO



