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
			
			NumCorePFRule 	bit,
			NumCpuPFRule	bit,			
			MinCpuPFRule	bit,
			NumCore			int,
			NumCpu			int
			)

	INSERT INTO @TblNewProducts
	--		ProductCode		| ProductName																|  PCCode		| Price		| TechnorailID	|	NumCorePFRule	| 	NumCpuPFRule	|	MinCpuPFRule	|	NumCore	| NumCpu  --	 
	VALUES 	('HWNV44_22D'	, 'Lenovo ThinkSystem SR250v3'												, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV45_22D'	, 'Lenovo ThinkSystem SR630v3'												, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV46_22D'	, 'Lenovo ThinkSystem SR630v3'												, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV47_22D'	, 'Lenovo ThinkSystem SR650v3'												, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV48_22D'	, 'Lenovo ThinkSystem SR250V3'												, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV49_22D'	, 'Lenovo ThinkSystem SR650v3'												, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV50_22D'	, 'Lenovo ThinkSystem SR650v3'												, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
																														  
			('CPNV54_22D'	, 'Intel Xeon 6325P 4 Core (3.5GHz)'										, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		  4	,	1		), 
			('CPNV55_22D'	, 'Intel Xeon 4509Y 8 Core (2.60/4.1 GHz)'									, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		  8	,	1		), 
			('CPNV56_22D'	, 'Intel Xeon 6542Y 24 Core (2.9 / 4.1 GHz)'								, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		 24	,	1		), 
			('CPNV57_22D'	, '2x Intel Xeon 6542Y 24 Core (2.9 / 4.1 GHz)'								, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		 24	,	2		), 
			('CPNV58_22D'	, 'Intel Xeon 6325P 4 Core (3.5GHz)'										, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		  4	,	1		), 
			('CPNV59_22D'	, 'Intel Xeon 4509Y 8 Core (2.60/4.1 GHz)'									, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		  8	,	1		), 
			('CPNV60_22D'	, 'Intel Xeon Gold 6526Y 16 Core (2.8 / 3.9 GHz)'							, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		 16 ,	1		), 
																														  
			('RAMNV34_22D'	, '32 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV35_22D'	, '128 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV36_22D'	, '128 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV37_22D'	, '128 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV38_22D'	, '32 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV39_22D'	, '64 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV40_22D'	, '64 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
																														  
			('MR57_22D'		, 'Upgrade RAM 64 GB (DDR5 - ECC)'											, 'RAM-UPD'		,   17.50	,	   7694		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR58_22D'		, 'Upgrade RAM 96 GB (DDR5 - ECC)'											, 'RAM-UPD'		,   35.00	,	   7695		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR55_22D'		, 'Upgrade RAM 128 GB (DDR5 - ECC)'											, 'RAM-UPD'		,   35.00	,	   7692		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR56_22D'		, 'Upgrade RAM 2048 GB (DDR5 - ECC)'										, 'RAM-UPD'		, 1050.00	,	   7693		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
																														  
			('CO20_22D'		, 'Controller 9350i-16 4GB'													, 'RAIDNV'		,    0.00	,	   7696		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('CO21_22D'		, 'Controller RAID 9350-8i 2GB'												, 'RAIDNV'		,    0.00	,	   7697		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
																														  
			('DI60_22D'		, 'HDD 8TB SAS'																, 'HDD'			,   15.00	,	   7691		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI61_22D'		, 'SSD NVMe 960 GB'															, 'HDD'			,   25.00	,	   7745		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI62_22D'		, 'SSD NVMe 1920 GB'														, 'HDD'			,   40.00	,	   7746		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
																														  
			('NE14_22D'		, 'Additional Broadcom Quad Port 10/25Gbps SFP28 OCP network card'			, 'NE'			,   35.00	,	   7698		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
																														  
			('CR10_22D'		, 'XClarity Controller 2 (XCC)'												, 'SLA'			,    0.00	,	   7690		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	)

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

	declare @NumCorePFRule 	bit 					= NULL
	declare @NumCpuPFRule	bit 					= NULL
	declare @MinCpuPFRule	bit 					= NULL
	
	declare @NumCore		int 					= NULL
	declare @NumCpu			int 					= NULL

			SELECT 
			@NewProductCode 			= ProductCode,
			@NewProductName 			= ProductName,
			@NewProductCategoryCode 	= ProductCategoryCode,
			@NewProductPrice 			= ProductPrice,
			@NewProductTechnorailID 	= ProductTechnorailID,
			@NumCorePFRule 				= NumCorePFRule,
			@NumCpuPFRule				= NumCpuPFRule,
			@MinCpuPFRule				= MinCpuPFRule,
			@NumCore					= NumCore,
			@NumCpu						= NumCpu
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
		print 'GESTIONE PRICELIST-ELEMENTS'
		print '---------------------------'

		if @NewProductCode = 'COSTO_ATTIVAZIONE_DCSERVICE'
		begin
			print 'nessuna operazione eseguita'
		end
		else
		begin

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
		end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--INCOMPATIBILITA CON IL SERVER HOUSING  HOUSING22C
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13)
		print 'AGGIUNTA INCOMPATIBILITA'' TRA I NUOVI PRODOTTI DEI SERVER ' 
		print 'DEDICATI RISPETTO ALL''ATTUALE SERVER HOUSING: HOUSING22C  '
		print '-----------------------------------------------------------'

		declare @HousingRootProductId int = 0
		select @HousingRootProductId = ProductID from comm_products where productcode = 'HOUSING22C'

		declare @BrandId int = 0
		select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'

		if not exists(select 1 from COMM_CatalogRules where ProductAID = @NewProductId AND ProductBID = @HousingRootProductId and CatalogRuleTypeID = 3 and BrandId=@BrandId)
		begin
			insert into comm_catalogrules  (CatalogRuleTypeID, brandid, ProductAID, ProductBID, Locked)
			values (3, @BrandId, @NewProductId, @HousingRootProductId, 0)
			print 'Inserita incompatibilità'
		end
		else
		begin
			print 'Nessuna operazione eseguita'
		end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------


		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--GESTIONE PRODUCT FEATURES (per cpu, ram e dischi)
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) 
		print 'GESTIONE PRODUCT FEATURES'
		print '-------------------------'
		
		if @NumCorePFRule = 'true'
		begin

			if not exists (select 1 from COMM_ProductFeatures where ProductId = @NewProductId and ProductFeatureCode = 'NUM_CORE')
			begin	
				INSERT INTO [dbo].[COMM_ProductFeatures]
					   ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
				 VALUES (@NewProductId,'NUM_CORE','NUMERO CORE (Per calcolo licenze)',@NumCore,10)           
				 print 'regola NUM_CORE inserita'
			end
			else
			begin 
				print 'regola NUM_CORE già presente nel db'
			end
		end

		if @NumCpuPFRule = 'true'
		begin
			if not exists (select 1 from COMM_ProductFeatures where ProductId = @NewProductId and ProductFeatureCode = 'NUM_CPU')
			begin	
				INSERT INTO [dbo].[COMM_ProductFeatures]
					   ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
				 VALUES (@NewProductId,'NUM_CPU','NUMERO CPU (Per calcolo licenze)',@NumCpu,10)           
				 print 'regola NUM_CPU inserita'
			end
			else
			begin 
				print 'regola NUM_CPU già presente nel db'
			end
		end

		if @MinCpuPFRule = 'true'
		begin
			if not exists (select 1 from COMM_ProductFeatures where ProductId = @NewProductId and ProductFeatureCode = 'MIN_CPU')
			begin	
				INSERT INTO [dbo].[COMM_ProductFeatures]
					   ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
				 VALUES (@NewProductId,'MIN_CPU','MIN CPU (Per applicabilità)',@NumCpu,10)           
				 print 'regola MIN_CPU inserita'
			end
			else
			begin 
				print 'regola MIN_CPU già presente nel db'
			end
		end
		
		if @NumCorePFRule is null and @NumCpuPFRule is null  and @MinCpuPFRule is null 
		begin
			print 'nessuna operazione eseguita'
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
				print 'mapping inserito sull''articolo' + CAST(@NewProductTechnorailID AS NVARCHAR(30)) 
			end
		else
			begin
				print 'nessuna operazione eseguita'
			end

		print 'mapping tipo 2:'
		if @NewProductTechnorailID > 0 and @NewProductCode <> 'COSTO_ATTIVAZIONE_DCSERVICE' and not exists (select 1 from COMM_ProductTechnorailSingleMappings where MappingTypeID = 2 and ProductID = @NewProductId and TechnorailId = 5)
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