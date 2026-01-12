--use ArubaCommSys

--SET XACT_ABORT ON
--BEGIN TRAN

----elimino mapping e rues dei prodotti perch CO (non vendibili ma in config base), devono rimanere solo i COX
----Altrimenti la getservicedetail m ritorna quel mapping e non va l'upgrade

----select *
-- delete from COMM_CatalogRules 
-- where ProductAID in (  SELECT ProductID 
--			  FROM [COMM_Products]
--			  where ProductCode in ('CO1_15A','CO2_15A','CO3_15A','CO4_15A','CO5_15A','CO6_15A'))
			 
----select *
-- delete from COMM_ProductTechnorailSingleMappings
-- where ProductID in (  SELECT ProductID 
--			  FROM [COMM_Products]
--			  where ProductCode in ('CO1_15A','CO2_15A','CO3_15A','CO4_15A','CO5_15A','CO6_15A'))

--COMMIT TRAN