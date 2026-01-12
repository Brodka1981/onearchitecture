use ArubaCommSys
go

begin tran

delete COMM_CatalogRules
from	COMM_CatalogRules
	inner join (
			select	max(CatalogRuleID) MaxCatalogRuleID,
				BrandID,
				ProductAID,
				ProductBID,
				CatalogRuleTypeID,
				ProductCategoryAID,
				ProductCategoryBID,
				count(*) CountDup
			from	COMM_CatalogRules COMM_CatalogRules2
			group by BrandID,
				ProductAID,
				ProductBID,
				CatalogRuleTypeID,
				ProductCategoryAID,
				ProductCategoryBID
			having count(*) > 1 ) as COMM_CatalogRulesDup
		
		on COMM_CatalogRulesDup.BrandID = COMM_CatalogRules.BrandID
		and COMM_CatalogRulesDup.CatalogRuleTypeID = COMM_CatalogRules.CatalogRuleTypeID
		and isnull(COMM_CatalogRulesDup.ProductAID, -1) = isnull(COMM_CatalogRules.ProductAID, -1)
		and isnull(COMM_CatalogRulesDup.ProductBID, -1) = isnull(COMM_CatalogRules.ProductBID, -1)
		and isnull(COMM_CatalogRulesDup.ProductCategoryAID, -1) = isnull(COMM_CatalogRules.ProductCategoryAID, -1)
		and isnull(COMM_CatalogRulesDup.ProductCategoryBID, -1) = isnull(COMM_CatalogRules.ProductCategoryBID, -1)
		and COMM_CatalogRulesDup.MaxCatalogRuleID <> COMM_CatalogRules.CatalogRuleID


commit
go


