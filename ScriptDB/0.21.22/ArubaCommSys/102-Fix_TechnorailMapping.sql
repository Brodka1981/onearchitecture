Use ArubaCommSys

--Elimina dalla tabella di mapping degli articoli di technorail il mapping dei prodotti non vendibili
--i prodotti della categoria 'HDDNV','RAIDNV' sono presenti negli addon del catalog.xlsx e 
--con il carrello nuovo si creano problemi per il rinnovo nel caso di mappatura doppia.
--Occorre modificare lo script del catalog in modo che non scriva il mapping per gli articoli non vendibili.


--select  * 
delete
from [COMM_ProductTechnorailSingleMappings]
  where MappingTypeID = 1
  and ProductID in 
  (
  select ProductID from comm_products where productcode in 
	  ('DINV1_15B','DINV2_15B','DINV3_16A',  
	  'CO1_15A','CO2_15A','CO3_15A','CO4_15A','CO5_15A','CO6_15A')
	  and ProductCategoryID in 
		(select ProductCategoryID from Comm_ProductCategories where ProductCategoryCode in ('HDDNV','RAIDNV'))
  )

--Record deleted:  
--MappingTypeID	ProductID	TechnorailID
--1	1567	2874
--1	1568	2875
--1	1569	2876
--1	1570	2877
--1	1571	2878
--1	1572	2879
--1	1700	1962
--1	1701	1963
--1	1748	1964