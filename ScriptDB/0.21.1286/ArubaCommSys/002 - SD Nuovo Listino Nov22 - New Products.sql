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
	--		ProductCode		| ProductName															|  PCCode	  | Price  | TechnorailID	|	NumCorePFRule	| 	NumCpuPFRule	|	MinCpuPFRule	|	NumCore	| NumCpu  --	 
	VALUES 	('HWNV10_22D'	, 'Lenovo ThinkSystem SR250v2'											, 'HWNV'	  ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV11_22D'	, 'Dell PowerEdge R250'													, 'HWNV'	  ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV12_22D'	, 'Dell PowerEdge R450'													, 'HWNV'	  ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV13_22D'	, 'Dell PowerEdge R650XS'												, 'HWNV'	  ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV14_22D'	, 'Dell PowerEdge R6515'												, 'HWNV'	  ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV15_22D'	, 'Dell PowerEdge R750XS'												, 'HWNV'	  ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
	
			('CPNV25_22D'	, 'Intel Xeon E-2324G o sup. 4 Core (4x 3.10 GHz)'						, 'CPUNV'     ,   0.00 ,	   0		,		'true'		,		'true'		,		NULL		,		 4	,	1		), 
			('CPNV26_22D'	, 'Intel Xeon Silver 4309y o sup. 8 Core (8x 2.0 GHz)'					, 'CPUNV'  	  ,   0.00 ,	   0		,		'true'		,		'true'		,		NULL		,		 8	,	1		), 
			('CPNV27_22D'	, 'Intel Xeon Silver 4314 o sup. 16 Core (16x 2.4 GHz)'					, 'CPUNV'	  ,   0.00 ,	   0		,		'true'		,		'true'		,		NULL		,		16	,	1		), 
			('CPNV28_22D'	, 'Intel Xeon Gold 5318y o sup. 24 Core (24x 2.1 GHz)'					, 'CPUNV'	  ,   0.00 ,	   0		,		'true'		,		'true'		,		NULL		,		24	,	1		), 
			('CPNV29_22D'	, 'AMD EPYC 7313p o sup 16 Core (16x 3.0 GHz)'							, 'CPUNV'	  ,   0.00 ,	   0		,		'true'		,		'true'		,		NULL		,		16	,	1		), 
			('CP61_22D'		, 'Upgrade a Intel Xeon E-2378G o sup. 8 Core (8x 2.80 GHz)'			, 'CPU'	  	  ,  20.00 ,	   5955		,		'true'		,		'true'		,		NULL		,		 8	,	1		),
			('CP62_22D'		, 'Upgrade a 2x Xeon Silver 4309y o sup. 8 Core (16x 2.0 GHz)'			, 'CPU'	      ,  50.00 ,	   5956		,		'true'		,		'true'		,		NULL		,		 8	,	2		),
			('CP63_22D'		, 'Upgrade a 2x Intel Xeon Silver 4314 o sup. 16 Core  (32x 2.4 GHz)'	, 'CPU'	  	  , 105.00 ,	   5957		,		'true'		,		'true'		,		NULL		,		16	,	2		),
			('CP64_22D'		, 'Upgrade a 2x Intel Xeon Gold 5318y o sup. 24 Core (48 x 2.1 GHz)'	, 'CPU'	  	  , 145.00 ,	   5958		,		'true'		,		'true'		,		NULL		,		24	,	2		),
			('CP65_22D'		, 'Upgrade a AMD EPYC 7543p o sup 32 Core (32x 2.8 GHz)'				, 'CPU'	  	  ,  40.00 ,	   5959		,		'true'		,		'true'		,		NULL		,		32	,	1		),
			('CP66_22D'		, 'Upgrade a AMD EPYC 7713p o sup 64 Core (64x 2.0 GHz)'				, 'CPU'	  	  , 125.00 ,	   5960		,		'true'		,		'true'		,		NULL		,		64	,	1		),
			
			('RAMNV8_22D'	, '16 GB (DDR4 - ECC)'													, 'RAMNV'	  ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV9_22D'	, '32 GB (DDR4 - ECC)'													, 'RAMNV'	  ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV10_22D'	, '64 GB (DDR4 - ECC)'													, 'RAMNV'	  ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR20_22D'		, 'Upgrade RAM 32 GB (DDR4 - ECC)'										, 'RAM-UPD'	  ,   9.00 ,	   5961		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR21_22D'		, 'Upgrade RAM 64 GB (DDR4 - ECC)'										, 'RAM-UPD'	  ,  17.50 ,	   5962		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR22_22D'		, 'Upgrade RAM 96 GB (DDR4 - ECC)'										, 'RAM-UPD'	  ,  17.50 ,	   5963		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR23_22D'		, 'Upgrade RAM 128 GB (DDR4 - ECC)'										, 'RAM-UPD'	  ,  35.00 ,	   5964		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR24_22D'		, 'Upgrade RAM 192 GB (DDR4 - ECC)'										, 'RAM-UPD'	  ,  70.00 ,	   5965		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR25_22D'		, 'Upgrade RAM 256 GB (DDR4 - ECC)'										, 'RAM-UPD'	  , 105.00 ,	   5966		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR26_22D'		, 'Upgrade RAM 384 GB (DDR4 - ECC)'										, 'RAM-UPD'	  , 175.00 ,	   5967		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR27_22D'		, 'Upgrade RAM 512 GB (DDR4 - ECC)'										, 'RAM-UPD'	  , 245.00 ,	   5968		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR28_22D'		, 'Upgrade RAM 768 GB (DDR4 - ECC)'										, 'RAM-UPD'	  , 385.00 ,	   5969		,		NULL		,		NULL		,		'true'		,	NULL	,	2		),			
			
			('DI40_22D'		, 'HDD SAS 1,2 TB'														, 'HDD'	      ,  13.00 ,	   5970		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('DI41_22D'		, 'HDD SAS 1,8 TB'														, 'HDD'	      ,  17.00 ,	   5971		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('DI42_22D'		, 'HDD SAS 2,4 TB'														, 'HDD'	      ,  20.00 ,	   5972		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('DI43_22D'		, 'HDD SATA 4 TB'														, 'HDD'	      ,   9.00 ,	   5973		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('DI44_22D'		, 'HDD SATA 8 TB'														, 'HDD'	      ,  16.00 ,	   5974		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('DI45_22D'		, 'HDD SATA 12 TB'														, 'HDD'	      ,  20.00 ,	   5975		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('DI46_22D'		, 'HDD SATA 18 TB'														, 'HDD'	      ,  25.00 ,	   6019		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('DI47_22D'		, 'SSD SATA 480 GB'														, 'HDD'	      ,   9.00 ,	   5976		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('DI48_22D'		, 'SSD SATA 960 GB'														, 'HDD'	      ,  15.00 ,	   5977		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('DI49_22D'		, 'SSD SATA 1920 GB'													, 'HDD'	      ,  28.00 ,	   5978		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('DI50_22D'		, 'SSD SATA 3840 GB'													, 'HDD'	      ,  45.00 ,	   6020		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('DI51_22D'		, 'SSD NVMe 960 GB'														, 'HDD'	      ,  25.00 ,	   5979		,		NULL		,		NULL		,		'true'		,	NULL	,	2		),		
			('DI52_22D'		, 'SSD NVMe 1920 GB'													, 'HDD'	      ,  40.00 ,	   6021		,		NULL		,		NULL		,		'true'		,	NULL	,	2		),		
																																			
			('CO10_22D'		, 'Controller ThinkSystem RAID 530-8i PCIe 12Gb Adapter'				, 'RAIDNV'	  ,   0.00 ,	   5980		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('CO11_22D'		, 'Dell PERC H355 o sup.'												, 'RAIDNV'	  ,   0.00 ,	   5981		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('CO12_22D'		, 'Dell PERC H745 con Battery Cache RAM'								, 'RAIDNV'	  ,   0.00 ,	   5982		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			

			('CR5_22D'		, 'Xclarity Enterprise'													, 'SLA'	      ,   0.00 ,	   5983		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('CR6_22D'		, 'iDRAC'																, 'SLA'	      ,   0.00 ,	   5984		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
																																			
			('DE5_22D'		, 'Dispositivo di memorizzazione flash esterno 32GB'					, 'FLASH'	  ,   2.00 ,	   5985		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('DE6_22D'		, 'Disp.memorizzazione flash esterno 128GB'								, 'FLASH'	  ,   4.00 ,	   5986		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('DE7_22D'		, 'Disco esterno USB 1TB'												, 'FLASH'	  ,   7.00 ,	   5987		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
																									
		  --gli indirizzi ip seguono una convenzione per la definizione del codice: devono avere "_1" come suffisso del prodotto di 5 indirizzi ip, e quindi _2,_3,...,_n i successivi prodotti indirizzi ip multipli di 5 (10, 15, ..., 5n) 
		  --*tutta la parte che precede il suffisso deve essere uguale
			('IP2_22D'		, '2° Indirizzo IP'														, 'IP'		  ,   5.00 ,	   5988		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('IP_22D_1'		, '5 Indirizzi IP'														, 'IP'		  ,  11.00 ,	   5989		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('IP_22D_2'		, '10 Indirizzi IP'														, 'IP'		  ,  22.00 ,	   5989		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('IP_22D_3'		, '15 Indirizzi IP'														, 'IP'		  ,  33.00 ,	   5989		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('IP_22D_4'		, '20 Indirizzi IP'														, 'IP'		  ,  44.00 ,	   5989		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
																																			
			('SW10_22D'		, 'Switch di base Dell Powerconnect 2816 (16 porte 10/100/1000)'		, 'SW' 	 	  ,  22.00 ,	   5990		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('SW11_22D'		, 'Switch Dell Powerconnect N2024 (24 porte 100/1000 + 2 porte 10G)'	, 'SW'	 	  ,  68.00 ,	   5991		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('SW12_22D'		, 'Switch Dell Powerconnect N2048 (48 porte 100/1000 + 2 porte 10G)'	, 'SW'	   	  ,  80.00 ,	   5992		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
																																			
			('NE10_22D'		, 'Scheda di rete Dual Port Gigabit Ethernet aggiuntiva'				, 'NE'	 	  ,   8.00 ,	   5993		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('NE11_22D'		, 'Scheda di rete Quad Port Gigabit Ethernet aggiuntiva'				, 'NE'	   	  ,  16.00 ,	   5994		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			
		  --costo di attivazione per i server dedicati
			('COSTO_ATTIVAZIONE_DCSERVICE', 'Costo Attivazione Server Dedicati - Housing'			, 'DED-SRV'	  ,   0.00 ,	    376		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	)
			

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