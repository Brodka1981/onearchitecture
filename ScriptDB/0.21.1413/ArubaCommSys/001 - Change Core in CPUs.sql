use ArubaCommSys

update COMM_ProductFeatures 
   set Value= 16
 where ProductFeatureId=(select ProductFeatureId 
						   from COMM_ProductFeatures 
						  where ProductFeatureCode = 'NUM_CORE' 
						    and ProductID = (select ProductId 
							                   from COMM_Products 
											  where productCode='CP62_22D'))


update COMM_ProductFeatures 
   set Value= 32
 where ProductFeatureId=(select ProductFeatureId 
						   from COMM_ProductFeatures 
						  where ProductFeatureCode = 'NUM_CORE' 
						    and ProductID = (select ProductId 
							                   from COMM_Products 
											  where productCode='CP63_22D'))

update COMM_ProductFeatures 
   set Value= 48
 where ProductFeatureId=(select ProductFeatureId 
						   from COMM_ProductFeatures 
						  where ProductFeatureCode = 'NUM_CORE' 
						    and ProductID = (select ProductId 
											   from COMM_Products 
											  where productCode='CP64_22D'))

