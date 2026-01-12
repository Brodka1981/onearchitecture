use ArubaCommSys

--Begin Transaction 
print '--------------------------------------------------------'
print 'RIMOZIONE DEGLI INDIRIZZI IP DALLE OFFERTE SD E HOUSING '
print '--------------------------------------------------------'

DECLARE @TblProductCodes TABLE ( 
			Iterator INT IDENTITY(1, 1), 
			ProductCode nvarchar(50)
			)

			
	INSERT INTO @TblProductCodes
	--	    Product-Code
	-------------------------------------
	VALUES 	(	'IP_5'	),
			(	'IP_6'	),
			(	'IP_7'	),
			(	'IP_8'	),
			(	'IP_9'	),
			(   'IP_10'	)
             
 	print 'inzializzata tabella temporanea dei prodotti relativi agli indirizzi ip da rimuovere nelle offerte dei server dedicati e negli housing'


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

				--disattivazione pricelistelement primo acquisto 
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
						print 'pricelistelement "solo rinnovo" già inserito: ' + CAST(@NewPriceListElementId AS NVARCHAR(30)) 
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


		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--FIX QA-14829: RIMOZIONE REGOLE DI INCOMPATIBILITÀ CON TUTTA LA CATEGORIA "SERVER" (CATEGORIE: BASIC(READY), STANDARD, PROFESSIONAL, STORAGE, HOUSING + OFFERTE) AGGIUNTE PER ERRORE
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		PRINT CHAR(13) + CHAR(13) 
		print '---------------------------------------------------------------------------------------------------------------------------------------------------------'
		PRINT 'FIX QA-14829: AGGIORNAMENTO REGOLE DI COMPATIBILITA'' PER IL PRODOTTO "'+ CAST(@ProductName AS NVARCHAR(30)) + '" - ProductCode: ' + CAST(@ProductCode AS NVARCHAR(30)) + ' - ProductID: ' + CAST(@ProductId AS NVARCHAR(30)) 
		print '---------------------------------------------------------------------------------------------------------------------------------------------------------'
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------


		declare @ProductCategoryCodeServer varchar(50) = 'SERVER'
		declare @ProductCategoryCodeOfferte varchar(50) = 'OFFERTE' 
		declare @ProductCategoryCodeHousing varchar(50) = 'HOUSING' 

		declare @BrandId int
		select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'

		declare @MaxIterator2 INT = 0
		declare @Iterator2 INT  = 0

		CREATE TABLE #TblProductCategories ( Iterator INT IDENTITY(1, 1), ProductCategoryID INT, ProductCategoryName NVARCHAR(100)  )

		INSERT INTO #TblProductCategories( ProductCategoryID, ProductCategoryName )
		SELECT f.[ProductCategoryID], f.Name
		  FROM [ArubaCommSys].[dbo].[COMM_ProductCategories] p
		  inner join [ArubaCommSys].[dbo].[COMM_ProductCategories] f on f.ParentCategoryId = p.ProductCategoryId
		  where p.ProductCategoryCode = @ProductCategoryCodeServer or f.ProductCategoryCode = @ProductCategoryCodeOfferte or f.ProductCategoryCode = @ProductCategoryCodeHousing
		print 'caricamento tabella temp @TblProductCategories'

		SELECT @MaxIterator2 = MAX(Iterator), @Iterator2 = 1
		FROM   #TblProductCategories

		WHILE @Iterator2 <= @MaxIterator2
		   BEGIN
						
				declare @CategoryServerId int
				declare @CategoryName nvarchar(100)
				select @CategoryServerId = ProductCategoryID, @CategoryName = ProductCategoryName from #TblProductCategories where Iterator = @Iterator2
						
				if exists(select 1 from COMM_CatalogRules where ProductAID = @ProductId and ProductCategoryBID = @CategoryServerId and CatalogRuleTypeID = 3)
				begin
						DELETE FROM [dbo].[COMM_CatalogRules]
						 WHERE ProductAID = @ProductId and ProductCategoryBID = @CategoryServerId and CatalogRuleTypeID = 3			
						print 'rimossa regola sulla categoria: ' + @CategoryName + ' (' + CAST(@CategoryServerId AS NVARCHAR(30)) + ')'
				end
				else
				begin
					print 'nessuna operazione eseguita'
				end

				SET @Iterator2 = @Iterator2 + 1;
		   END
		   
		DROP TABLE #TblProductCategories
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------


	SET @GlobalIterator = @GlobalIterator + 1
END

--Rollback