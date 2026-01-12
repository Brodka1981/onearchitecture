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
	VALUES 	('HWNV20_22D'	, 'AV - I104'															, 'HWNV'	  ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV21_22D'	, 'AV - A105'															, 'HWNV'	  ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV22_22D'	, 'AV - A106'															, 'HWNV'	  ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
	
			('CPNV30_22D'	, 'Intel Raptor Lake I5 13500 o sup. 14 Core'							, 'CPUNV'     ,   0.00 ,	   0		,		'true'		,		'true'		,		NULL		,		14	,	1		), 
			('CPNV31_22D'	, 'AMD Ryzen5 7600x o sup. 6 Core (Base 6x4,7 GHz; Turbo 6x5,3 GHz)'	, 'CPUNV'  	  ,   0.00 ,	   0		,		'true'		,		'true'		,		NULL		,		 6	,	1		), 
			('CPNV32_22D'	, 'AMD Ryzen7 7700x o sup. 8 Core (Base 8x4,5 GHz; Turbo 8x5,4 GHz)'	, 'CPUNV'	  ,   0.00 ,	   0		,		'true'		,		'true'		,		NULL		,		 8	,	1		), 
			
			('RAMNV11_22D'	, '32 GB (DDR5 - on die ECC)'											, 'RAMNV'	  ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV12_22D'	, '64 GB (DDR5 - on die ECC)'											, 'RAMNV'	  ,   0.00 ,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR30_22D'		, 'Upgrade RAM 64 GB (DDR5 - on die ECC)'								, 'RAM-UPD'	  ,  17.50 ,	   6350		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			('MR31_22D'		, 'Upgrade RAM 128 GB (DDR5 - on die ECC)'								, 'RAM-UPD'	  ,  35.00 ,	   6351		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),			
			
			('DI53_22D'		, 'SSD NVMe 1 TB'														, 'HDD'	      ,   0.00 ,	   6352		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),		
			('DI54_22D'		, 'SSD NVMe 500 GB'														, 'HDD'	      ,   0.00 ,	   6365		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),		

			('CO15_22D'		, 'Software'															, 'RAIDNV'	  ,   0.00 ,	   6353		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	)
		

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
		print 'GESTIONE PRICELIST-ELEMENTS PER LISTINO DCSERVICE_22D'
		print '-----------------------------------------------------'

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
		--INCOMPATIBILITA CON I VECCHI SERVER ADVANCED, CON GLI STORAGE, I PROFESSIONAL E I VDS OPENSTACK
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13)
		print 'AGGIUNTA INCOMPATIBILITA'' TRA I NUOVI PRODOTTI DEI NUOVI SERVER ADVANCED' 
		print 'RISPETTO AI VECCHI SERVER ADVANCED, GLI STORAGE, I PROFESSIONAL E I VDS 	'
		print '-------------------------------------------------------------------------'

		--vecchi advanced 
		DECLARE @InsertedRows int = 0
		insert into comm_catalogrules  (CatalogRuleTypeID, brandid, ProductAID, ProductBID, Locked)
		select 3, @BrandId, @NewProductId, p.ProductID, 0
			from COMM_Products p
			where p.ProductCode in('AVI101_22D','AVI102_22D','AVI103_22D')
			and not exists(select 1 from COMM_CatalogRules where ProductAID = @NewProductId AND ProductBID = p.ProductID and CatalogRuleTypeID = 3 and BrandId=@BrandId)

		SELECT @InsertedRows=@@ROWCOUNT		 

		if @InsertedRows > 0
		begin
			print 'Inserita incompatibilità con i vecchi server advanced'
		end
		else
		begin
			print 'Vecchi server advanced: nessuna operazione eseguita'
		end

		--professional
		declare @ProfessionalCategoryId int = 0
		select @ProfessionalCategoryId = ProductCategoryID from comm_products where productcode = 'PRI101_22D'

		if not exists(select 1 from COMM_CatalogRules where ProductAID = @NewProductId AND ProductCategoryBID = @ProfessionalCategoryId and CatalogRuleTypeID = 3 and BrandId=@BrandId)
		begin
			insert into comm_catalogrules  (CatalogRuleTypeID, brandid, ProductAID, ProductCategoryBID, Locked)
			values (3, @BrandId, @NewProductId, @ProfessionalCategoryId, 0)
			
			print 'Inserita incompatibilità con i server professional'
		end
		else
		begin
			print 'Server professional: nessuna operazione eseguita'
		end

		--storage
		declare @StorageCategoryId int = 0
		select @StorageCategoryId = ProductCategoryID from comm_products where productcode = 'STI101_22D'

		if not exists(select 1 from COMM_CatalogRules where ProductAID = @NewProductId AND ProductCategoryBID = @StorageCategoryId and CatalogRuleTypeID = 3 and BrandId=@BrandId)
		begin
			insert into comm_catalogrules  (CatalogRuleTypeID, brandid, ProductAID, ProductCategoryBID, Locked)
			values (3, @BrandId, @NewProductId, @StorageCategoryId, 0)
			
			print 'Inserita incompatibilità con i server storage'
		end
		else
		begin
			print 'Server storage: nessuna operazione eseguita'
		end

		--vds
		declare @VDSCategoryId int = 0
		select @VDSCategoryId = ProductCategoryID from comm_products where productcode = 'VDS101_22D'

		if not exists(select 1 from COMM_CatalogRules where ProductAID = @NewProductId AND ProductCategoryBID = @VDSCategoryId and CatalogRuleTypeID = 3 and BrandId=@BrandId)
		begin
			insert into comm_catalogrules  (CatalogRuleTypeID, brandid, ProductAID, ProductCategoryBID, Locked)
			values (3, @BrandId, @NewProductId, @VDSCategoryId, 0)
			
			print 'Inserita incompatibilità con i server VDS'
		end
		else
		begin
			print 'Server VDS: nessuna operazione eseguita'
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
				print 'mapping inserito sull''articolo ' + CAST(@NewProductTechnorailID AS NVARCHAR(30)) 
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