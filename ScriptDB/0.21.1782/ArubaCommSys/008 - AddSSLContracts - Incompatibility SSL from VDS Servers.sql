use ArubaCommSys

INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity],[ApplicabilityVerifier],[Locked])   
select XYZ.Pprod, XYZ.VdsProd, 3, 2,null,null,null,null,null,0
from(
select P.ProductID Pprod , VDS.ProductId VdsProd
from COMM_Products P 
inner join (select productCode, ProductId from COMM_Products where ProductCode in 
				( 'VDS1NV_22D',
				  'VDS101_22D',
				  'VDS102_22D',
				  'VDS103_22D',
				  'VDS1_22D')
			) VDS on 1=1 where P.ProductCode like 'SSL%') XYZ
WHere not exists (select 1 from COMM_CatalogRules where ProductAID = XYZ.Pprod and ProductBID = XYZ.VdsProd)