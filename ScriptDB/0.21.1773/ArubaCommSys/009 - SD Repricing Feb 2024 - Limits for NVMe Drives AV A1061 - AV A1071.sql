Use ArubaCommSys
GO

BEGIN

Declare @NVME int 

select @NVME = ProductID from COMM_Products where ProductCode = 'DI53_22D'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @NVME, COMM_Products.ProductID, 2, 2,null,null,2,2,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @NVME and COMM_CatalogRules.ProductBID = COMM_Products.ProductID and CatalogRuleTypeID = 2)
   and ProductCode in (
'AVA1061_22D' 
,'AVA1071_22D')

END
GO