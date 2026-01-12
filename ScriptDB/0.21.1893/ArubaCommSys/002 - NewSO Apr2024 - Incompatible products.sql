USE [ArubaCommSys]
GO

begin transaction

declare @BrandId int 
select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'

-- incompatibilità dei SO nuovi non cuda con tutti i server di categoria 'VDS-OPENSTACK'
declare @VDSCatId int 
select @VDSCatId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'VDS-OPENSTACK'
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select p.ProductID,null,3,@BrandId,null,@VDSCatId,null,null,null,0
from COMM_Products p 
where ProductCode in ('OS14_22D','OS15_22D','OS16_22D','OS17_22D','OS18_22D')
and not exists (select 1 from COMM_CatalogRules r where r.ProductAId = p.ProductID and r.ProductCategoryBID = @VDSCatId and CatalogRuleTypeID = 3)


-- incompatibilità dei SO nuovi non cuda con tutti i server di categoria 'AI-BUNDLE'
declare @AICatId int
select @AICatId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'AI-BUNDLE'
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select p.ProductID,null,3,@BrandId,null,@AICatId,null,null,null,0
from COMM_Products p 
where ProductCode in ('OS14_22D','OS15_22D','OS16_22D','OS17_22D','OS18_22D')
and not exists (select 1 from COMM_CatalogRules r where r.ProductAId = p.ProductID and r.ProductCategoryBID = @AICatId and CatalogRuleTypeID = 3)



-- "Debian GNU/Linux 11 64bit + Latest CUDA Driver"
declare @debianCudaId int
select @debianCudaId = p.ProductID from COMM_Products p where p.ProductCode = 'OS19_22D'

-- incompatibilità di "Debian GNU/Linux 11 64bit + Latest CUDA Driver" con tutte le categorie esclusa la BundleAI
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @debianCudaId,null,3,@BrandId,null,pc.ProductCategoryID,null,null,null,0
from COMM_ProductCategories pc
where pc.ProductCategoryCode in ('BASIC','STANDARD','PROFESSIONAL','STORAGE','ADVANCED','VDS-OPENSTACK')
and not exists (select 1 from COMM_CatalogRules r where r.ProductAId = @debianCudaId and r.ProductCategoryBID = pc.ProductCategoryID and CatalogRuleTypeID = 3)

-- inclusione di "Debian GNU/Linux 11 64bit + Latest CUDA Driver" con la categoria BundleAI
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @debianCudaId,null,2,@BrandId,null,@AICatId,null,null,null,0
where not exists (select 1 from COMM_CatalogRules r where r.ProductAId = @debianCudaId and r.ProductCategoryBID = @AICatId and CatalogRuleTypeID = 2)



-- "Rocky Linux 9 + Latest CUDA Driver"
declare @rockyCudaId int
select @rockyCudaId = p.ProductID from COMM_Products p where p.ProductCode = 'OS20_22D'

-- incompatibilità di "Rocky Linux 9 + Latest CUDA Driver" con tutte le categorie esclusa la BundleAI
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @rockyCudaId,null,3,@BrandId,null,pc.ProductCategoryID,null,null,null,0
from COMM_ProductCategories pc
where pc.ProductCategoryCode in ('BASIC','STANDARD','PROFESSIONAL','STORAGE','ADVANCED','VDS-OPENSTACK')
and not exists (select 1 from COMM_CatalogRules r where r.ProductAId = @rockyCudaId and r.ProductCategoryBID = pc.ProductCategoryID and CatalogRuleTypeID = 3)

-- inclusione di "Rocky Linux 9 + Latest CUDA Driver" con la categoria BundleAI
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @rockyCudaId,null,2,@BrandId,null,@AICatId,null,null,null,0
where not exists (select 1 from COMM_CatalogRules r where r.ProductAId = @rockyCudaId and r.ProductCategoryBID = @AICatId and CatalogRuleTypeID = 2)



-- "Rocky Linux 8 + Latest CUDA Driver"
declare @rockyCuda8Id int
select @rockyCuda8Id = p.ProductID from COMM_Products p where p.ProductCode = 'OS21_22D'

-- incompatibilità di "Rocky Linux 8 + Latest CUDA Driver" con tutte le categorie esclusa la BundleAI
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @rockyCuda8Id,null,3,@BrandId,null,pc.ProductCategoryID,null,null,null,0
from COMM_ProductCategories pc
where pc.ProductCategoryCode in ('BASIC','STANDARD','PROFESSIONAL','STORAGE','ADVANCED','VDS-OPENSTACK')
and not exists (select 1 from COMM_CatalogRules r where r.ProductAId = @rockyCuda8Id and r.ProductCategoryBID = pc.ProductCategoryID and CatalogRuleTypeID = 3)

-- inclusione di "Rocky Linux 8 + Latest CUDA Driver" con la categoria BundleAI
INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select @rockyCuda8Id,null,2,@BrandId,null,@AICatId,null,null,null,0
where not exists (select 1 from COMM_CatalogRules r where r.ProductAId = @rockyCuda8Id and r.ProductCategoryBID = @AICatId and CatalogRuleTypeID = 2)



-- inclusione dei SO nuovi non cuda con tutti i server di categoria 'OFFERTE' (i Ready)
declare @ReadyCatId int
select @ReadyCatId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'OFFERTE'

-- creazione temp con i productid degli so nuovi
declare @soProdId TABLE (id INT NOT NULL);
insert into @soProdId select p.ProductID from COMM_Products p where p.ProductCode in ('OS14_22D','OS15_22D','OS16_22D','OS17_22D','OS18_22D')

-- inserimento di una riga di compatibilità (CatalogRuleTypeID=2) per ogni so nuovo con la categoria di server OFFERTE
insert into [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select pids.id,null,2,@BrandId,null,@ReadyCatId,null,null,null,0 from @soProdId pids
where not exists (select 1 from COMM_CatalogRules r where r.ProductAId in (select pids.id from @soProdId pids) and r.ProductCategoryBID = @ReadyCatId and CatalogRuleTypeID = 2)


--rollback
commit