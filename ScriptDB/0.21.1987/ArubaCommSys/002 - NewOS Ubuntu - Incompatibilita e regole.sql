
use ArubaCommSys

begin transaction

declare @BrandId int 
select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'
-- 2

declare @VdsCatId int
select @VdsCatId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'VDS-OPENSTACK'
-- 501

declare @osId int

-- "Ubuntu Server 22.04 LTS 64bit"
select @osId = p.ProductID from COMM_Products p where p.ProductCode = 'VDSOS6_22D'

-- incompatibilità con tutte le categorie esclusa la 'VDS-OPENSTACK'
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @osId,null,3,@BrandId,null,pc.ProductCategoryID,null,null,null,0
from COMM_ProductCategories pc
where pc.ProductCategoryCode in ('BASIC','STANDARD','PROFESSIONAL','STORAGE','ADVANCED','AI-BUNDLE')
and not exists (select 1 from COMM_CatalogRules r where r.ProductAId = @osId and r.ProductCategoryBID = pc.ProductCategoryID and CatalogRuleTypeID = 3)


-- "Ubuntu Server 22.04 LTS 64bit - MinIO"
select @osId = p.ProductID from COMM_Products p where p.ProductCode = 'VDSOS7_22D'

-- incompatibilità con tutte le categorie esclusa la 'VDS-OPENSTACK'
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @osId,null,3,@BrandId,null,pc.ProductCategoryID,null,null,null,0
from COMM_ProductCategories pc
where pc.ProductCategoryCode in ('BASIC','STANDARD','PROFESSIONAL','STORAGE','ADVANCED','AI-BUNDLE')
and not exists (select 1 from COMM_CatalogRules r where r.ProductAId = @osId and r.ProductCategoryBID = pc.ProductCategoryID and CatalogRuleTypeID = 3)


-- "Ubuntu Server 22.04 Virtual Desktop 64bit"
select @osId = p.ProductID from COMM_Products p where p.ProductCode = 'VDSOS8_22D'

-- incompatibilità con tutte le categorie esclusa la 'VDS-OPENSTACK'
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @osId,null,3,@BrandId,null,pc.ProductCategoryID,null,null,null,0
from COMM_ProductCategories pc
where pc.ProductCategoryCode in ('BASIC','STANDARD','PROFESSIONAL','STORAGE','ADVANCED','AI-BUNDLE')
and not exists (select 1 from COMM_CatalogRules r where r.ProductAId = @osId and r.ProductCategoryBID = pc.ProductCategoryID and CatalogRuleTypeID = 3)

commit


-- le regole degli so nuovi
--select * from [dbo].[COMM_CatalogRules]
--where [ProductBID] in (4353,4354,4355) or [ProductAID] in (4353,4354,4355)
--order by CatalogRuleId desc

--select * from COMM_Products p where p.ProductCode in ('VDSOS6_22D','VDSOS7_22D','VDSOS8_22D')
--4353,4354,4355








