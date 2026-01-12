use ArubaCommSys
--Resa incompatibile l'interfaccia BMC a tutti i server tranne PR-A103.1

Declare @BMC int 

select @BMC = ProductID from COMM_Products where ProductCode = 'CR7_22D'

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @BMC, COMM_Products.ProductID, 3, 2,null,null,null,null,null,0
  from COMM_Products
 where not exists (select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = @BMC and COMM_CatalogRules.ProductBID = COMM_Products.ProductID and CatalogRuleTypeID = 3)
   and ProductCode in (
'AVI101_22D' 
,'AVI102_22D' 
,'AVI103_22D'
,'PRI101_22D'
,'PRI102_22D'
,'PRA103_22D'
,'STI101_22D'
,'STI102_22D'
,'VDS1_22D'
,'AVI104_22D'
,'AVA105_22D'
,'AVA106_22D'
,'AVA107_22D')