
use ArubaCommSys
go

delete from [COMM_CatalogRules]
where ProductAID = (select ProductID from COMM_Products where ProductCode = 'CO10_22D')
and ProductBID = (select ProductID from COMM_Products where ProductCode = 'STI1011_22D')
and CatalogRuleTypeID = 3
