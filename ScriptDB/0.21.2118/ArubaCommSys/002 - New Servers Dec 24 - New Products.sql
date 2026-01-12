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
	--		ProductCode		| ProductName																|  PCCode	   | Price  | TechnorailID	|	NumCorePFRule	| 	NumCpuPFRule	|	MinCpuPFRule	|	NumCore	| NumCpu  --	 
	VALUES 	('HWNV36_22D'	, 'Dell PowerEdge R7615'													, 'HWNV'	   ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV37_22D'	, 'Dell PowerEdge R7625'													, 'HWNV'	   ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV38_22D'	, 'Dell PowerEdge R7625'													, 'HWNV'	   ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('CPNV46_22D'	, 'AMD EPYC 9124 16 core 3GHz'												, 'CPUNV'	   ,   0.00 ,	   0		,		'true'		,		'true'		,		NULL		,		  8	,	2		), 
			('CPNV47_22D'	, 'AMD EPYC 9124 16 core 3GHz'												, 'CPUNV'	   ,   0.00 ,	   0		,		'true'		,		'true'		,		NULL		,		 16	,	2		), 
			('CPNV48_22D'	, 'AMD EPYC 9124 16 core 3GHz'												, 'CPUNV'	   ,   0.00 ,	   0		,		'true'		,		'true'		,		NULL		,		 16	,	2		), 

			('RAMNV26_22D'	, '128 GB (DDR5 - ECC)'														, 'RAMNV'	   ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV27_22D'	, '128 GB (DDR5 - ECC)'														, 'RAMNV'	   ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV28_22D'	, '128 GB (DDR5 - ECC)'														, 'RAMNV'	   ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('CO17_22D'		, 'PERC 11 (H755) controller'												, 'RAIDNV'	   ,   0.00 ,	7489		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('MR32_22D'		, 'Upgrade RAM 192 GB (DDR5 - ECC)'											, 'RAM-UPD'	   ,  35.00 ,	7481		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR33_22D'		, 'Upgrade RAM 256 GB (DDR5 - ECC)'											, 'RAM-UPD'	   ,  70.00 ,	7482		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR34_22D'		, 'Upgrade RAM 384 GB (DDR5 - ECC)'											, 'RAM-UPD'	   , 140.00 ,	7483		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR35_22D'		, 'Upgrade RAM 512 GB (DDR5 - ECC)'											, 'RAM-UPD'	   , 210.00 ,	7484		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR36_22D'		, 'Upgrade RAM 768 GB (DDR5 - ECC)'											, 'RAM-UPD'	   , 350.00 ,	7485		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR37_22D'		, 'Upgrade RAM 1024 GB (DDR5 - ECC)'										, 'RAM-UPD'	   , 490.00 ,	7486		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR38_22D'		, 'Upgrade RAM 1280 GB (DDR5 - ECC)'										, 'RAM-UPD'	   , 630.00 ,	7487		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR39_22D'		, 'Upgrade RAM 1536 GB (DDR5 - ECC)'										, 'RAM-UPD'	   , 770.00 ,	7488		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('GPNV3_22D'	, 'Nvidia L40S (48GB GDDR6 with ECC)'										, 'GPUNV'	   ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('DI58_22D'		, 'SSD SATA 7680 GB'														, 'HDD'		   ,  83.00 ,	7479		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI59_22D'		, 'SSD NVMe 7680 GB'														, 'HDD'		   , 102.40 ,	7480		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('CR8_22D'		, 'iDRAC9'																	, 'SLA'		   ,   0.00 ,	7478		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('OS24_22D'		, 'Ubuntu 24.04 LTS Server Edition 64bit + Latest CUDA Driver'				, 'OS-Ubuntu'  ,   0.00 ,	7477		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OSW12_22D'	, 'Windows Server 2025 Standard 64 bit'										, 'OS-Win-2025',   3.50 ,	7475		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OSW13_22D'	, 'Windows Server 2025 Datacenter 64 bit'									, 'OS-Win-2025',  22.00 ,	7476		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	)
			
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