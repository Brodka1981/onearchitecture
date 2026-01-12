use ArubaCommSys

--Begin Transaction 

print '--------------------------------------------'
print '--------------------------------------------'
print '-- FIX DEI SERVIZI AGGIUNTIVI PER UPGRADE --'
print '--------------------------------------------'
print '--------------------------------------------'

--si aggiungono al listino i servizi aggiuntivi per upgrade
 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
--DUPLICAZIONE IN PRICELISTELEMENTS DI ALCUNI PRODOTTI DEL LISTINO ATTUALE DCSERVICE_22C NEL NUOVO DCSERVICE_22D 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		declare @CurrentPriceListId INT = NULL 
		select @CurrentPriceListId  = PriceListId FRom COMM_PriceLists Where PriceListCode = 'DCSERVICE_22C'

		declare @NewPriceListId INT = NULL 
		select @NewPriceListId  = PriceListId From COMM_PriceLists Where PriceListCode = 'DCSERVICE_22D'


		declare @MaxIterator INT = 0
		declare @Iterator INT  = 0

		CREATE TABLE #TblCurrentPriceListElements( Iterator INT IDENTITY(1, 1), 
			[Price] [decimal](18, 2) NOT NULL,
			[MaxDurationPeriods] [int] NULL,
			[DurationPeriods] [int] NOT NULL,
			[PeriodTypeID] [int] NOT NULL,
			[PricingTypeID] [int] NOT NULL,
			[ProductID] [int] NOT NULL,
			[StatusID] [int] NOT NULL,
			[PriceListID] [int] NOT NULL,
			[CreatedOnUtc] [datetime] NULL,
			[CreatedBy] [varchar](64) NULL,
			[ModifyOnUtc] [datetime] NULL,
			[ModifiedBy] [varchar](64) NULL,
			[ModifierCallback] [varchar](256) NULL,
			[ValidityBeginUtc] [datetime] NULL,
			[ValidityEndUtc] [datetime] NULL,
			[ProductCode] [varchar](50) NULL,
		)

		INSERT INTO #TblCurrentPriceListElements( 
			[Price]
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
			,[ValidityEndUtc]
			,[ProductCode]
		)
		SELECT 	ple.[Price],ple.[MaxDurationPeriods],ple.[DurationPeriods],ple.[PeriodTypeID],ple.[PricingTypeID],ple.[ProductID],ple.[StatusID],@NewPriceListID,ple.[CreatedOnUtc],ple.[CreatedBy],ple.[ModifyOnUtc]
			   ,ple.[ModifiedBy],ple.[ModifierCallback],ple.[ValidityBeginUtc],ple.[ValidityEndUtc], p.[ProductCode]
		  FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] ple
		  JOIN [ArubaCommSys].[dbo].[COMM_Products] p on p.ProductId = ple.ProductId
		 WHERE ple.PriceListId = @CurrentPriceListId
		   AND (ValidityEndUtc is null or ValidityEndUtc > GETUTCDATE())
		   AND PricingTypeID in (1,2)
		   AND p.ProductCode in ('RCI1','RCI2') /*servizi per upgrade*/
			
		print 'caricamento tabella temp #TblCurrentPriceListElements'

		SELECT @MaxIterator = MAX(Iterator), @Iterator = 1
		FROM   #TblCurrentPriceListElements

		--select @MaxIterator, @Iterator 
		declare @InsPLECounter int = 0
		WHILE @Iterator <= @MaxIterator 
		   BEGIN 

				declare @ProductId int = NULL
				declare @PricingTypeId int = NULL
				declare @ProductCode nvarchar(50) = NULL
				select @ProductId = ProductId, @ProductCode = ProductCode, @PricingTypeId = PricingTypeId from #TblCurrentPriceListElements where Iterator = @Iterator

				if not exists (select 1 from COMM_PriceListElements Where PriceListId = @NewPriceListId and ProductId=@ProductId and PricingTypeID=@PricingTypeID) 
				begin	
					INSERT INTO [dbo].[COMM_PriceListElements]
					   ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
					 SELECT [Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc]
					   FROM #TblCurrentPriceListElements where Iterator = @Iterator
					print 'inserito prodotto ' + @ProductCode + '(id:' + CAST(@ProductId AS NVARCHAR(30)) + ') in pricelistelements'
					SET @InsPLECounter = @InsPLECounter + 1
				end
				else
				begin	
					print 'prodotto ' + CAST(@ProductId AS NVARCHAR(30)) + '/' + @ProductCode + ' già presente nel nuovo listino'
				end

				SET @Iterator = @Iterator + 1;
		   END
		   print CHAR(13) 
		   print 'prodotti inseriti: ' + CAST(@InsPLECounter AS NVARCHAR(30))

		DROP TABLE #TblCurrentPriceListElements
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
--Rollback