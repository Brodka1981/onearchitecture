/****** Script per comando SelectTopNRows da SSMS  ******/

declare @PricingTypeID_Rinnovo int 
,@PricingTypeID_PrimoOrdine int 

SELECT @PricingTypeID_PrimoOrdine = [PricingTypeID] FROM [ArubaCommSys].[dbo].[COMM_PricingTypes] where [Description] =  'Primo ordine'
SELECT @PricingTypeID_Rinnovo = [PricingTypeID] FROM [ArubaCommSys].[dbo].[COMM_PricingTypes] where [Description] =  'Rinnovo'




	DECLARE @TranName VARCHAR(20);  
SELECT @TranName = 'MyTransaction';  
  
BEGIN TRANSACTION @TranName; 
BEGIN TRY 

INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price]
           ,[MaxDurationPeriods]
           ,[DurationPeriods]
           ,[PeriodTypeID]
           ,[PricingTypeID]
           ,[ProductID]
           ,[StatusID]
           ,[PriceListID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ModifierCallback]
           ,[ValidityBeginUtc]
           ,[ValidityEndUtc])
(
select 
			[Price]
           ,[MaxDurationPeriods]
           ,[DurationPeriods]
           ,[PeriodTypeID]
           ,@PricingTypeID_Rinnovo
           ,[ProductID]
           ,[StatusID]
           ,[PriceListID]
           ,GETUTCDATE()
           ,'AMSFSD-16'
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ModifierCallback]
           ,[ValidityBeginUtc]
           ,[ValidityEndUtc]

from COMM_priceListElements PL
where pl.ProductID in(SELECT [ProductID]  FROM [ArubaCommSys].[dbo].[COMM_Products]
						where productcode in('OS21_22C','OS51_22C','DBQ1,DBQ2','DBQ3','DB1_19A','DB2_19A','DB3_19A','OSW3','OSW4','OSW1_19A','OSW2_19A')
					 )
  and pl.PricingTypeID=@PricingTypeID_PrimoOrdine
 and pl.ValidityEndUtc is null
 and not EXISTS  (
		select * from COMM_priceListElements PL
where pl.ProductID in(SELECT [ProductID]  FROM [ArubaCommSys].[dbo].[COMM_Products]
					  where productcode in( 'OS21_22C','OS51_22C','DBQ1,DBQ2','DBQ3','DB1_19A','DB2_19A','DB3_19A','OSW3','OSW4','OSW1_19A','OSW2_19A')
					   and pl.PricingTypeID=3
					  )
				 )
 )




 update COMM_priceListElements 
 set
	 [ModifyOnUtc] = GETUTCDATE()
	,[ModifiedBy] = 'AMSFSD-16'
	,[ValidityEndUtc] = GETUTCDATE()
where ProductID in(SELECT [ProductID]  FROM [ArubaCommSys].[dbo].[COMM_Products]
						where productcode in('OS21_22C','OS51_22C','VDSOS4_22D','DBQ1,DBQ2','DBQ3','DB1_19A','DB2_19A','DB3_19A','OSW3','OSW4','OSW1_19A','OSW2_19A')
					 )
  and PricingTypeID=@PricingTypeID_PrimoOrdine
 and ValidityEndUtc is null



 
COMMIT TRANSACTION @TranName;  
END TRY  
BEGIN CATCH 

ROLLBACK TRANSACTION @TranName;  
declare @errornumm int,@erro_mess varchar(8000)
		   SELECT  @errornumm = ERROR_NUMBER(), @erro_mess = ERROR_MESSAGE()



	RAISERROR (@errornumm,-1,-1, @erro_mess);  
END CATCH 
