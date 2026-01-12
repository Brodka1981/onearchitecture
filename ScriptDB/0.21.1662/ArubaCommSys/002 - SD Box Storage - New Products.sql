use ArubaCommSys

--Begin Transaction 

print '-----------------------------------------------------------------'
print '-----------------------------------------------------------------'
print '-- AGGIUNTA DEI NUOVI PRODOTTI AL CATALOGO DEI SERVER DEDICATI --'
print '-----------------------------------------------------------------'
print '-----------------------------------------------------------------'


	
DECLARE @TblNewProducts TABLE ( 
			Iterator INT IDENTITY(1, 1), 
			ProductCode varchar(50), 
			ProductName nvarchar(128), 
			ProductCategoryCode nvarchar(128), 
			ProductPrice decimal(18,2), 
			ProductTechnorailID int,
			
			MaxAvailableStorageSpace 	int,
			MaxAvailableSnapshot		int,
			MaxAvailableDatasets		int,
			IncludeReplica				bit
			)

	INSERT INTO @TblNewProducts
	--		ProductCode		| ProductName													|  PCCode	           | Price   | TechnorailID	| MaxAvailableStorageSpace | 	MaxAvailableSnapshot	| 	MaxAvailableDatasets	| IncludeReplica --	 
	VALUES 		
			('BS1_22D'		, 'Smart Storage 1 TB - 20 snapshots'	                         , 'BOXSTORAGE'  	  ,    4.60  ,	   6867		,		1000	          ,				20				,			20				,      0), 
			('BS2_22D'		, 'Smart Storage 5 TB - 40 snapshots'	                         , 'BOXSTORAGE'  	  ,    21.80 ,	   6868		,		5000	          ,				40				,			20				,      0), 
			('BS3_22D'		, 'Smart Storage 10 TB - 60 snapshots'							 , 'BOXSTORAGE'	      ,    43.30 ,	   6869		,		10000	          ,				60				,			20				,      0), 
			('BS4_22D'		, 'Smart Storage 15 TB - 80 snapshots'							 , 'BOXSTORAGE'	      ,    64.80 ,	   6870		,		15000	          ,				80				,			20				,      0),
			('BS1R_22D'		, 'Smart Storage 1 TB - 20 snapshots - With Replica'	         , 'BOXSTORAGE'  	  ,    5.90  ,	   6990		,		1000	          ,				20				,			20				,      1), 
			('BS2R_22D'		, 'Smart Storage 5 TB - 40 snapshots - With Replica'	         , 'BOXSTORAGE'  	  ,    28.30 ,	   6991		,		5000	          ,				40				,			20				,      1), 
			('BS3R_22D'		, 'Smart Storage 10 TB - 60 snapshots - With Replica'	         , 'BOXSTORAGE'	      ,    56.30 ,	   6992		,		10000	          ,				60				,			20				,      1), 
			('BS4R_22D'		, 'Smart Storage 15 TB - 80 snapshots - With Replica'	         , 'BOXSTORAGE'	      ,    84.30 ,	   6993		,		15000	          ,				80				,			20				,      1)
		

 	print 'inzializzata tabella temporanea dei nuovi prodotti del listino'
	

DECLARE @GlobalIterator int
DECLARE @MaxGlobalIterator int

SELECT @MaxGlobalIterator = MAX(Iterator), @GlobalIterator = 1
FROM   @TblNewProducts

WHILE @GlobalIterator <= @MaxGlobalIterator 
BEGIN

	--select @GlobalIterator 
	declare @NewProductCode varchar(50) 			= NULL
	declare @NewProductName nvarchar(128) 			= NULL
	declare @NewProductCategoryCode nvarchar(128) 	= NULL
	declare @NewProductPrice decimal(18,2) 			= NULL
	declare @NewProductTechnorailID int 			= NULL

	declare @MaxAvailableStorageSpace 	int 		= NULL
	declare @MaxAvailableSnapshot		int 		= NULL
	declare @MaxAvailableDatasets		int			= NULL
	declare @IncludeReplica		        bit 		= NULL

			SELECT 
			@NewProductCode 			= ProductCode,
			@NewProductName 			= ProductName,
			@NewProductCategoryCode 	= ProductCategoryCode,
			@NewProductPrice 			= ProductPrice,
			@NewProductTechnorailID 	= ProductTechnorailID,
			@MaxAvailableStorageSpace 	= MaxAvailableStorageSpace,
			@MaxAvailableSnapshot		= MaxAvailableSnapshot,
			@MaxAvailableDatasets		= MaxAvailableDatasets,
			@IncludeReplica				= IncludeReplica
		FROM 
			@TblNewProducts 
		WHERE Iterator = @GlobalIterator


		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		---CREA NUOVI PRODOTTI 
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) + CHAR(13) + CHAR(13)
		print '--------------------------------------------------------------------------------------------------------------------------------'
		print 'GESTIONE INSERIMENTO NUOVO PRODOTTO  ' +  @NewProductName + ' - ' + @NewProductCode
		print '--------------------------------------------------------------------------------------------------------------------------------'

		declare @NewProductId int
		declare @NewProductCategoryId int
		declare @CompanyId int

		SET @NewProductId = NULL
		SET @NewProductCategoryId = NULL
		SET @CompanyId = NULL

		select @NewProductId = ProductID from COMM_Products where ProductCode = @NewProductCode
		select @NewProductCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @NewProductCategoryCode
		select @CompanyId = SubjectId from CUST_Subjects where SubjectCode = 'ARUBA'

		if @NewProductId is null 
		begin

			INSERT INTO [dbo].[COMM_Products]
				   ([ProductCode]
				   ,[Name]
				   ,[VatRateID]
				   ,[SellerSubjectID]
				   ,[ProductCategoryID]
				   ,[DisplayName])
			 VALUES
				   (@NewProductCode
				   ,N'' + @NewProductName + ''
				   ,1
				   ,@CompanyId
				   ,@NewProductCategoryId
				   ,@NewProductName)

			SET @NewProductId = SCOPE_IDENTITY()

			print 'inserito nuovo prodotto: '  + CAST(@NewProductId AS NVARCHAR(30))
		end
		else
		begin
			print 'prodotto già esistente: '  + CAST(@NewProductId AS NVARCHAR(30))
			update COMM_products
			   set Name = N'' + @NewProductName + ''
			where ProductID = @NewProductId
			print 'aggiornato COMM_products.Name: ' + CAST(@NewProductName AS NVARCHAR(128))
		end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------


		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--LE PRICELISTELEM VANNO INSERITE SOLO PER IL NUOVO PRICELIST DEI SERVER DEDICATI DCSERVICE_22D
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) 
		print 'GESTIONE PRICELIST-ELEMENTS PER LISTINO DCSERVICE_22D'
		print '-----------------------------------------------------'

		declare @PeriodTypeId int
		select @PeriodTypeId = PeriodTypeId from COMM_PeriodTypes where Description = 'mese/i'
			   
		declare @MaxIterator INT = 0
		declare @Iterator INT  = 0

		CREATE TABLE #TblPriceLists( Iterator INT IDENTITY(1, 1), PriceListID INT )

		INSERT INTO #TblPriceLists( PriceListID )
		SELECT [PriceListID]
			FROM [ArubaCommSys].[dbo].[COMM_PriceLists] pl
			WHERE PriceListCode = 'DCSERVICE_22D'
		print 'caricamento tabella temp @TblPriceLists'

		SELECT @MaxIterator = MAX(Iterator), @Iterator = 1
		FROM   #TblPriceLists

		--select @MaxIterator, @Iterator 

		WHILE @Iterator <= @MaxIterator 
			BEGIN 

				declare @PriceListId int 
				SET @PriceListId = NULL
				select @PriceListId = PriceListId from #TblPriceLists where Iterator = @Iterator

				declare @NewPriceListElementId int
				set @NewPriceListElementId = NULL
				select @NewPriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListID = @PriceListId and ProductID = @NewProductId and PricingTypeID = 2

				if @NewPriceListElementId is null 
				begin	
					INSERT INTO [dbo].[COMM_PriceListElements]
						([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy])
					VALUES (@NewProductPrice,12,1,@PeriodTypeId,2,@NewProductId,1,@PriceListId,GETUTCDATE(),'system')
					print 'insert - prod: ' + CAST(@NewProductId AS NVARCHAR(30)) + ' plist: ' + CAST(@PriceListId AS NVARCHAR(30)) + ' price: ' + CAST(@NewProductPrice AS NVARCHAR(30))
				end
				else
				begin	
					update [COMM_PriceListElements]  
						set Price = @NewProductPrice
						where PriceListElementID = @NewPriceListElementId
					print 'update - prod: ' + CAST(@NewProductId AS NVARCHAR(30)) + ' plist: ' + CAST(@PriceListId AS NVARCHAR(30)) + ' price: ' + CAST(@NewProductPrice AS NVARCHAR(30)) + ' prcelistelem: '+ CAST(@NewPriceListElementId AS NVARCHAR(30))
				end

				SET @Iterator = @Iterator + 1;
			END

		DROP TABLE #TblPriceLists 
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------


		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--GESTIONE PRODUCT FEATURES 
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) 
		print 'GESTIONE PRODUCT FEATURES'
		print '-------------------------'
				
		declare @ProductFeatureId int = NULL
		declare @OldValue int  = NULL
		declare @OldStringValue nvarchar(128) = null

		--MAX_AVAILABLE_STORAGESPACE_GB
		select @ProductFeatureId = ProductFeatureID, @OldValue = Value from COMM_ProductFeatures where ProductId = @NewProductId and ProductFeatureCode = 'MAX_AVAILABLE_STORAGESPACE_GB'

		if @ProductFeatureId IS NULL
		begin	
			INSERT INTO [dbo].[COMM_ProductFeatures]
					([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
				VALUES (@NewProductId,'MAX_AVAILABLE_STORAGESPACE_GB','NUMERO MASSIMO DI GB DI STORAGE DISPONIBILI ',@MaxAvailableStorageSpace,10)           
				print 'regola MAX_AVAILABLE_STORAGESPACE_GB inserita'
		end
		else if @MaxAvailableStorageSpace <> @OldValue begin 
			UPDATE [dbo].[COMM_ProductFeatures]
				SET Value = @MaxAvailableStorageSpace
				WHERE ProductFeatureId = @ProductFeatureID 
			print 'regola MAX_AVAILABLE_STORAGESPACE_GB aggiornata: old value = ' + CAST(@OldVAlue as nvarchar(10)) + ' - new value = ' + CAST(@MaxAvailableStorageSpace as nvarchar(10))
		end
		else begin
			print 'regola MAX_AVAILABLE_STORAGESPACE_GB già esistente.'
		end

		set @ProductFeatureId = null
		set @OldValue = null

		--MAX_AVAILABLE_SNAPSHOT
		select @ProductFeatureId = ProductFeatureID, @OldValue = Value from COMM_ProductFeatures where ProductId = @NewProductId and ProductFeatureCode = 'MAX_AVAILABLE_SNAPSHOT'

		if @ProductFeatureId IS NULL
		begin	
			INSERT INTO [dbo].[COMM_ProductFeatures]
					([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
				VALUES (@NewProductId,'MAX_AVAILABLE_SNAPSHOT','NUMERO MASSIMO DI SNAPSHOT DISPONIBILI',@MaxAvailableSnapshot,10)           
				print 'regola MAX_AVAILABLE_SNAPSHOT inserita'
		end
		else if @MaxAvailableSnapshot <> @OldValue begin 
			UPDATE [dbo].[COMM_ProductFeatures]
				SET Value = @MaxAvailableSnapshot
				WHERE ProductFeatureId = @ProductFeatureID 
			print 'regola MAX_AVAILABLE_SNAPSHOT aggiornata: old value = ' + CAST(@OldVAlue as nvarchar(10)) + ' - new value = ' + CAST(@MaxAvailableSnapshot as nvarchar(10))
		end
		else begin
			print 'regola MAX_AVAILABLE_SNAPSHOT già esistente.'
		end


		set @ProductFeatureId = null
		set @OldValue = null

		--MAX_AVAILABLE_DATSASETS
		select @ProductFeatureId = ProductFeatureID, @OldValue = Value from COMM_ProductFeatures where ProductId = @NewProductId and ProductFeatureCode = 'MAX_AVAILABLE_DATSASETS'

		if @ProductFeatureId IS NULL
		begin	
			INSERT INTO [dbo].[COMM_ProductFeatures]
					([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
				VALUES (@NewProductId,'MAX_AVAILABLE_DATSASETS','NUMERO MASSIMO DI DATASET DISPONIBILI',@MaxAvailableDatasets,10)           
				print 'regola MAX_AVAILABLE_DATASETS inserita'
		end
		else if @MaxAvailableDatasets <> @OldValue begin 
			UPDATE [dbo].[COMM_ProductFeatures]
				SET Value = @MaxAvailableDatasets
				WHERE ProductFeatureId = @ProductFeatureID 
			print 'regola MAX_AVAILABLE_DATASETS aggiornata: old value = ' + CAST(@OldVAlue as nvarchar(10)) + ' - new value = ' + CAST(@MaxAvailableDatasets as nvarchar(10))
		end
		else begin
			print 'regola MAX_AVAILABLE_DATASETS già esistente.'
		end


		set @ProductFeatureId = null
		set @OldValue = null

		--INCLUDE_REPLICA
		select @ProductFeatureId = ProductFeatureID, @OldValue = Value from COMM_ProductFeatures where ProductId = @NewProductId and ProductFeatureCode = 'INCLUDE_REPLICA'

		if @ProductFeatureId IS NULL
		begin	
			INSERT INTO [dbo].[COMM_ProductFeatures]
					([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
				VALUES (@NewProductId,'INCLUDE_REPLICA','REPLICA INCLUSA',@IncludeReplica,10)           
				print 'regola INCLUDE_REPLICA inserita'
		end
		else if @IncludeReplica <> @OldValue begin 
			UPDATE [dbo].[COMM_ProductFeatures]
				SET Value = @IncludeReplica
				WHERE ProductFeatureId = @ProductFeatureID 
			print 'regola INCLUDE_REPLICA aggiornata: old value = ' + CAST(@OldVAlue as nvarchar(10)) + ' - new value = ' + CAST(@IncludeReplica as nvarchar(10))
		end
		else begin
			print 'regola INCLUDE_REPLICA già esistente.'
		end
		
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------



		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--MAPPINGS (SIA DI TIPO 1 CHE 2, RISPETT. VERSO IDTECHNORAIL E COD NUMERICO = 5) 
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) 
		print 'GESTIONE MAPPING TECHNORAIL DI TIPO 1 e 2'
		print '-----------------------------------------'

		print 'mapping tipo 1:'
		if @NewProductTechnorailID > 0 and not exists (select 1 from COMM_ProductTechnorailSingleMappings where MappingTypeID = 1 and ProductID = @NewProductId and TechnorailId = @NewProductTechnorailID)
			begin
				insert into COMM_ProductTechnorailSingleMappings (MappingTypeID,ProductId,TechnorailId)
				values(1, @NewProductId, @NewProductTechnorailID)			
				print 'mapping inserito sull''articolo ' + CAST(@NewProductTechnorailID AS NVARCHAR(30)) 
			end
		else
			begin
				print 'nessuna operazione eseguita'
			end

		print 'mapping tipo 2:'
		if @NewProductTechnorailID > 0 and not exists (select 1 from COMM_ProductTechnorailSingleMappings where MappingTypeID = 2 and ProductID = @NewProductId and TechnorailId = 5)
			begin		
				insert into COMM_ProductTechnorailSingleMappings (MappingTypeID,ProductId,TechnorailId)
				values(2, @NewProductId, 5)
				print 'mapping inserito sul codice numerico 5'
			end
		else
			begin
				print 'nessuna operazione eseguita'
			end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

	SET @GlobalIterator = @GlobalIterator + 1
END                                                          		

--Rollback