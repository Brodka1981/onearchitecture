use ArubaCommSys

update COMM_ProductFeatures set Value = 2 where productFeatureCode = 'NUM_CPU' and productId=(select ProductId from COMM_Products where productCode = 'PRA103_22D')
