USE ArubaCommSys
GO

DECLARE @OS int
DECLARE @PriceListId int
DECLARE @BrandId int
DECLARE @CategoryBID int

select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'
select @CategoryBID = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'OFFERTE'
select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'

--Compatibilità tra i SO Windows Server 2025 ed i server READY (OFFERTE)
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select PRD.ProductID, null, 2, @BrandId, null, @CategoryBID, null, null, null, 0
  from (
		select distinct ProductId from COMM_Products where ProductCode in (
		'OSW12_22D'
		,'OSW13_22D'
		)
) PRD
where not exists(select 1 from COMM_CatalogRules where COMM_CatalogRules.ProductAId = PRD.ProductID and COMM_CatalogRules.ProductCategoryBID = @CategoryBID and CatalogRuleTypeID = 2)

--Rimossa incompatibilità esplicita tra i SO Windows Server 2025 ed i server READY (OFFERTE) già in vendita
delete COMM_CatalogRules where CatalogRuleID in (
select CR.CatalogRuleID 
from COMM_CatalogRules CR
left join COMM_Products PA on PA.ProductID = CR.ProductAID
left join COMM_Products PB on PB.ProductID = CR.ProductBID
left join COMM_ProductCategories PCA on PCA.ProductCategoryID = CR.ProductCategoryAID
left join COMM_ProductCategories PCB on PCB.ProductCategoryID = CR.ProductCategoryBID
where ( CR.ProductAID in(select distinct ProductId from COMM_Products where ProductCode in (
'OSW12_22D'
,'OSW13_22D'
)) or CR.ProductBID in (select distinct ProductId from COMM_Products where ProductCode in (
'OSW12_22D'
,'OSW13_22D'
)))
and CatalogRuleTypeID = 3
and CR.ProductBID in (4198,4184,4253,4191,4156)
)

GO
