use ArubaCommSys

--Begin Transaction 

----------------------------------------------------------------------------------------
--FIX IMPOSTAZIONE DATA E UTENTE DI CREAIZONE DEI PRODOTTI DUPLICATI DAL VECCHIO LISTINO
----------------------------------------------------------------------------------------
print '--------------------------------------------------------------------------------------------'
print '--------------------------------------------------------------------------------------------'
print '-- FIX IMPOSTAZIONE DATA E UTENTE DI CREAIZONE DEI PRODOTTI DUPLICATI DAL VECCHIO LISTINO --'
print '--------------------------------------------------------------------------------------------'
print '--------------------------------------------------------------------------------------------'

declare @NewPriceListId INT = NULL 
select @NewPriceListId  = PriceListId From COMM_PriceLists Where PriceListCode = 'DCSERVICE_22D'

UPDATE ple
	SET ple.[CreatedOnUtc] = GETUTCDATE()
	   ,ple.[CreatedBy] = 'system' 
  FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] ple
  JOIN [ArubaCommSys].[dbo].[COMM_Products] p on p.ProductId = ple.ProductId
 WHERE ple.PriceListId = @NewPriceListId
/*housing*/AND(p.ProductCode in ('HOUSING22C','HO2_22C','HO3_22C','BF2bis_H','BF4_H','BF3bis_H','BF5_H','BC10bis_H','BC11_H','BC12_H','BC13_H','BC14_H','IP_1','IP_2','IP_3','IP_4','IP1_19A') --housing
/*srv ded*/ OR p.ProductCode in ('TS1', --prodotto che identifica tutti i server dedicati ed è sempre da duplicare per permettere l'esecuzione dell'ordine
						 'BF20','BC23','BF21','BC24','BF22','FW7_22C','FW2_22B','FW3_22B','FW4_22B','FW5_22B','OS1_22B','OS5_22B','OS51_22C','OS2_22B','OS21_22C','OS6_22C','OS3','OSW1_19A','OSW2_19A','OSW3_19A','OSW4_19A','OSW5_19A','OSW6_19A','OSW8','OSW9','DB0_19A','DB1_19A','DB4_19A' --server dedicati
						 ,'DB7_19A','DB10_22B','DB2_19A','DB5_19A','DB8_19A','DB11_22B','DB3_19A','DB6_19A','DB9_19A','DB12_22B','OSL1','OSL2','OSL3','OSL4','PSKN1','PSKN2','PSKN3','PSKNA5','PSKNA6','PSKNA1','PSKNA2','PSKNA3','PSKNA4','CLDBK-SD-50','CLDBK-SD-100'
						 ,'CLDBK-SD-250','CLDBK-SD-500','CLDBK-SD-1000','CLDBK-SD-2500','CLDBK-SD-5000','CLDBK-SD-10000','CLDBK-SD-15000','CLDBK-SD-20000','CLDBK-SD-25000','CLDBK-SD-30000','CLDBK-SD-40000','CLDBK-SD-50000'
						 ,'BC20','BC21','BC22' --bande di connessione per i server Ready/Offerte
						 ,'RCI1','RCI2'--servizi aggiuntivi per upgrade 
						 ))
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

--Rollback