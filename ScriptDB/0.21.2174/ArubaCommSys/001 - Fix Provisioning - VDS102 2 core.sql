use ArubaCommSys

update COMM_ProductFeatures 
   set Value = 2
 where ProductId = (select ProductId from COMM_Products where ProductCode='VDS1_22D')
   and ProductFeatureCode = 'MIN_NUM_CORE_SQL_LICENSES'

update COMM_ProductFeatures 
   set Value = 2
 where ProductId = (select ProductId from COMM_Products where ProductCode='VDS103_22D')
   and ProductFeatureCode = 'NUM_CPU'