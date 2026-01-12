use ArubaCommSys

--Begin Transaction 
print '----------------------------------------------------------------'
print 'RIMOZIONE DEI VECCHI FIREWALL DAL CATALOGO DEI SERVER DEDICATI  '
print '----------------------------------------------------------------'

DECLARE @TblProductCodes TABLE ( 
			Iterator INT IDENTITY(1, 1), 
			ProductCode nvarchar(50)
			)

			
	INSERT INTO @TblProductCodes
	--	    Product-Code
	-------------------------------------
	VALUES 	(	'FW1'	),
			(	'FW2'	),
			(	'FW3'	),
			(	'FW4'	),
			(	'FW5'	),
			(	'FW1_15A'	),
			(	'FW2_15A'	),
			(	'FW3_15A'	),
			(	'FW4_15A'	),
			(	'FW5_15A'	),
			(	'FW6_15A'	),
			(	'FW1_19A'	),
			(	'FW2_19A'	),
			(	'FW3_19A'	),
			(	'FW4_19A'	),
			(	'FW5_19A'	),
			(	'FW6_19A'	),
			(	'FW7_19A'	)

 	print 'inzializzata tabella temporanea dei codici di prodotto relativi ai firewall da rimuovere'


DECLARE @GlobalIterator int
DECLARE @MaxGlobalIterator int

SELECT @MaxGlobalIterator = MAX(Iterator), @GlobalIterator = 1
FROM   @TblProductCodes

WHILE @GlobalIterator <= @MaxGlobalIterator 
BEGIN

	--select @GlobalIterator 
	declare @ProductId int = null
	declare @ProductCode nvarchar(50) = null
	declare @ProductName nvarchar(128) = null

		SELECT 
			@ProductId = p.ProductID,
			@ProductCode=p.ProductCode,
			@ProductName=p.Name
		FROM 
			@TblProductCodes pc
			join COMM_Products p on p.ProductCode = pc.ProductCode
		WHERE Iterator = @GlobalIterator

		-------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--AGGIORNAMENTO PRICELISTELEMENTS: VANNO DUPLICATI GLI ATTUALI REC DEI PRODOTTI DA RIMUOVERE PER PERMETTERE IL RINNOVO E DISABILITATI QUELLI RELATIVI ALL'ACQUISTO 
		-------------------------------------------------------------------------------------------------------------------------------------------------------------------
		PRINT CHAR(13) + CHAR(13) 
		print '---------------------------------------------------------------------------------------------------------------------------------------------------------'
		print 'GESTIONE PRICELIST-ELEMENTS PER IL PRODOTTO "'+ CAST(@ProductName AS NVARCHAR(30)) + '" - ProductCode: ' + CAST(@ProductCode AS NVARCHAR(30)) + ' - ProductID: ' + CAST(@ProductId AS NVARCHAR(30)) 
		print '---------------------------------------------------------------------------------------------------------------------------------------------------------'

		declare @ProductCategoryCode varchar(50) = 'DED-SRV'

		declare @PeriodTypeId int
		select @PeriodTypeId = PeriodTypeId from COMM_PeriodTypes where Description = 'mese/i'
		   
		declare @MaxIterator INT = 0
		declare @Iterator INT  = 0

		CREATE TABLE #TblPriceLists( Iterator INT IDENTITY(1, 1), PriceListID INT )

		INSERT INTO #TblPriceLists( PriceListID )
		SELECT [PriceListID]
		  FROM [ArubaCommSys].[dbo].[COMM_PriceLists] pl
		  INNER JOIN COMM_ProductCategories pc on pc.ProductCategoryID = pl.ProductCategoryID
		  WHERE pc.ProductCategoryCode = @ProductCategoryCode
		print 'caricamento tabella temp @TblPriceLists'

		SELECT @MaxIterator = MAX(Iterator), @Iterator = 1
		FROM   #TblPriceLists

		--select @MaxIterator, @Iterator 

		WHILE @Iterator <= @MaxIterator 
		   BEGIN 

				declare @PriceListId int
				select @PriceListId = PriceListId from #TblPriceLists where Iterator = @Iterator

				--disattivazione pricelistelement primo acquisto: --> se trova un elemento attivo su di un dato listino lo disattiva per l'acquisto e lo attiva per il rinnovo, altrimenti non fa niente)
				declare @OldPriceListElementId int = 0
				select @OldPriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListID = @PriceListId and ProductID = @ProductId and PricingTypeID = 2 and ValidityEndUtc is null

				if @OldPriceListElementId > 0 
				begin
					UPDATE [dbo].[COMM_PriceListElements]
					   SET ValidityEndUtc = GETUTCDATE(),
						   ModifyOnUtc = GETUTCDATE(),
						   ModifiedBy = 'system'
					 WHERE PriceListElementID = @OldPriceListElementId
					print 'disattivato pricelistelement "primo acquisto" per il listino: ' + CAST(@PriceListId AS NVARCHAR(30))

					--inserimento pricelistelement solo rinnovo
					declare @NewPriceListElementId int
					select @NewPriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListID = @PriceListId and ProductID = @ProductId and PricingTypeID = 3

					if @NewPriceListElementId is null 
					begin
						INSERT INTO [dbo].[COMM_PriceListElements]
							([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy])
							SELECT [Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],3,[ProductID],[StatusID],[PriceListID],GETUTCDATE(),'system'
							FROM [dbo].[COMM_PriceListElements]
							WHERE PriceListElementId = @OldPriceListElementId 
						print 'inserito pricelistelement "solo rinnovo" per il listino: ' + CAST(@PriceListId AS NVARCHAR(30))
					end
					else
					begin	
						print 'pricelistelement "solo rinnovo" già inserito per il listino: ' + CAST(@PriceListId AS NVARCHAR(30))
					end
				end
				else
				begin	
					print 'nessun pricelistelement "primo acquisto"/"solo rinnovo" disattivato/inserito per il listino: ' + CAST(@PriceListId AS NVARCHAR(30))
				end

				SET @Iterator = @Iterator + 1;
		   END
		DROP TABLE #TblPriceLists
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

	SET @GlobalIterator = @GlobalIterator + 1
END

--Rollback