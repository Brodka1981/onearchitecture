Use ArubaCommSys
GO

update COMM_ProductFeatures set Value = 8 
where productId = (select ProductId from COMM_Products where productCode = 'PRA104_22D') and ProductFeatureCode = 'MIN_NUM_CORE_WIN2016'

update COMM_ProductFeatures set Value = 8 
where productId = (select ProductId from COMM_Products where productCode = 'PRA104_22D') and ProductFeatureCode = 'MIN_NUM_CORE_SQL_LICENSES'

GO