use ArubaCommSys
  
delete COMM_CatalogRules 
 where ProductAID in (  SELECT ProductID 
			  FROM [COMM_Products]
			  where ProductCode in ('CO1_15A','CO2_15A','CO3_15A','CO4_15A','CO5_15A','CO6_15A'))
			 
delete COMM_ProductTechnorailSingleMappings
  where ProductID in (  SELECT ProductID 
			  FROM [COMM_Products]
			  where ProductCode in ('CO1_15A','CO2_15A','CO3_15A','CO4_15A','CO5_15A','CO6_15A'))
  