use ArubaCommSys

--Begin Transaction 

update Comm_ProductFeatures
   set value = 1
 where ProductId = (select ProductId from Comm_Products where ProductCode = 'PRA1034_22D') and ProductFeatureCode = 'NUM_CPU'

--Rollback