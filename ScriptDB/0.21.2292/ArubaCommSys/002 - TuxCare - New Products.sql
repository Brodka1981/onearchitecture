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
	--		ProductCode		| ProductName															|  PCCode		| Price		| TechnorailID	|	NumCorePFRule	| 	NumCpuPFRule	|	MinCpuPFRule	|	NumCore	| NumCpu  --	 
	VALUES 	('ELS1'			, 'ELS x Plesk Reloaded 7.5 Linux 10 Domini'							, 'PSKELS'			, 3.00		, 7568			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS2'			, 'ELS x Plesk Reloaded 7.5 Linux 30 Domini'							, 'PSKELS'			, 5.00		, 7569			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS3'			, 'ELS x Plesk Reloaded 7.5 Linux 100 Domini'							, 'PSKELS'			, 12.00		, 7570			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS4'			, 'ELS x Plesk Reloaded 7.5 Linux 300 Domini'							, 'PSKELS'			, 12.00		, 7571			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS5'			, 'ELS x Plesk Reloaded 7.5 Linux Domini illimitati'					, 'PSKELS'			, 12.00		, 7572			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS6'			, 'ELS x Plesk Reloaded 8 Linux 10 Domini'								, 'PSKELS'			, 3.00		, 7573			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS7'			, 'ELS x Plesk Reloaded 8 Linux 30 Domini'								, 'PSKELS'			, 5.00		, 7574			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS8'			, 'ELS x Plesk Reloaded 8.1 Linux 10 Domini'							, 'PSKELS'			, 12.00		, 7575			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS9'			, 'ELS x Plesk Reloaded 9 Linux 10 Domini'								, 'PSKELS'			, 3.00		, 7576			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS10'		, 'ELS x Plesk Reloaded 9 Linux 30 Domini'								, 'PSKELS'			, 5.00		, 7577			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS11'		, 'ELS x Plesk Reloaded 9 Linux 100 Domini'								, 'PSKELS'			, 12.00		, 7578			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS12'		, 'ELS x Plesk 9.5 Linux 10 Domini'										, 'PSKELS'			, 3.00		, 7579			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS13'		, 'ELS x Plesk 9.5 Linux 30 Domini'										, 'PSKELS'			, 5.00		, 7580			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS14'		, 'ELS x Plesk 9.5 Linux 100 Domini'									, 'PSKELS'			, 12.00		, 7581			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS15'		, 'ELS x Plesk 10 Linux 10 Domini'										, 'PSKELS'			, 3.00		, 7582			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS16'		, 'ELS x Plesk 10 Linux 30 Domini'										, 'PSKELS'			, 5.00		, 7583			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS17'		, 'ELS x Plesk 10 Linux 100 Domini'										, 'PSKELS'			, 12.00		, 7584			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS18'		, 'ELS x Plesk 10 Linux  Domini Illim'									, 'PSKELS'			, 12.00		, 7585			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS19'		, 'ELS x Plesk Reloaded 8.1 Windows 10 Domini'							, 'PSKELS'			, 3.00		, 7586			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS20'		, 'ELS x Plesk Reloaded 8.1 Windows 30 Domini'							, 'PSKELS'			, 5.00		, 7587			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS21'		, 'ELS x Plesk Reloaded 8.1 Windows 100 Domini'							, 'PSKELS'			, 12.00		, 7588			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS22'		, 'ELS x Plesk Reloaded 8.1 Windows 300 Domini'							, 'PSKELS'			, 12.00		, 7589			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS23'		, 'ELS x Plesk Reloaded 8.1 Windows Domini illimitati'					, 'PSKELS'			, 12.00		, 7590			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS24'		, 'ELS x Plesk 7.5 Windows 10 Domini'									, 'PSKELS'			, 3.00		, 7591			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS25'		, 'ELS x Plesk 7.5 Windows 30 Domini'									, 'PSKELS'			, 5.00		, 7592			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS26'		, 'ELS x Plesk 7.5 Windows 100 Domini'									, 'PSKELS'			, 12.00		, 7593			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS27'		, 'ELS x Plesk Reloaded 9 Windows 10 Domini'							, 'PSKELS'			, 3.00		, 7594			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS28'		, 'ELS x Plesk Reloaded 9 Windows 30 Domini'							, 'PSKELS'			, 5.00		, 7595			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS29'		, 'ELS x Plesk Reloaded 9 Windows 100 Domini'							, 'PSKELS'			, 12.00		, 7596			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS30'		, 'ELS x Plesk 9.5 Windows 10 Domini'									, 'PSKELS'			, 3.00		, 7597			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS31'		, 'ELS x Plesk 9.5 Windows 30 Domini'									, 'PSKELS'			, 5.00		, 7598			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS32'		, 'ELS x Plesk 9.5 Windows 100 Domini'									, 'PSKELS'			, 12.00		, 7599			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS33'		, 'ELS x Plesk 10 Windows 10 Domini'									, 'PSKELS'			, 3.00		, 7600			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS34'		, 'ELS x Plesk 10 Windows 30 Domini'									, 'PSKELS'			, 5.00		, 7601			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS35'		, 'ELS x Plesk 10 Linux 10 Domini'										, 'PSKELS'			, 3.00		, 7602			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS36'		, 'ELS x Plesk 10 Linux 30 Domini'										, 'PSKELS'			, 5.00		, 7603			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS37'		, 'ELS x Plesk 10 Linux 100 Domini'										, 'PSKELS'			, 12.00		, 7604			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS38'		, 'ELS x Plesk 10 Linux 300 Domini'										, 'PSKELS'			, 12.00		, 7605			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS39'		, 'ELS x Plesk 10 Windows 10 Domini'									, 'PSKELS'			, 3.00		, 7606			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS40'		, 'ELS x Plesk 10 Windows 30 Domini'									, 'PSKELS'			, 5.00		, 7607			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS41'		, 'ELS x Plesk 10 Windows 100 Domini'									, 'PSKELS'			, 12.00		, 7608			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS42'		, 'ELS x Plesk 10 Windows 300 Domini'									, 'PSKELS'			, 12.00		, 7609			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS43'		, 'ELS x Pesk 10 Windows  Domini Illim'									, 'PSKELS'			, 12.00		, 7610			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS44'		, 'ELS x Plesk 10 Wind Plsk HostSuite'									, 'PSKELS'			, 12.00		, 7611			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS45'		, 'ELS x Plesk Virtuozzo 10 Linux 10 Domini'							, 'PSKELS'			, 3.00		, 7612			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS46'		, 'ELS x Licenze Plesk 10 for Linux/Unix 10 Domini'						, 'PSKELS'			, 3.00		, 7613			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS47'		, 'ELS x Plesk Panel 10.x/11.x and Later (Lease)(Lnx) 10 Domini'		, 'PSKELS'			, 3.00		, 7614			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS48'		, 'ELS x Plesk Panel 10.x/11.x and Later (Lease)(Lnx) 100 Domini'		, 'PSKELS'			, 12.00		, 7615			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS49'		, 'ELS x Panel 10.x/11.x and Later (Lease)(Lnx) Domini Illimitati'		, 'PSKELS'			, 12.00		, 7616			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS50'		, 'ELS x Plesk Panel 10.x/11.x and Later (Lease)(Win) 10 Domini'		, 'PSKELS'			, 3.00		, 7617			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS51'		, 'ELS x Plesk Panel 10.x/11.x and Later (Lease)(Win) 100 Domini'		, 'PSKELS'			, 12.00		, 7618			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS52'		, 'ELS x Panel 10.x/11.x and Later (Lease)(Win) Domini Illimitati'		, 'PSKELS'			, 12.00		, 7619			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS53'		, 'ELS x Plesk Panel 10.x/11.x and Later (Lease)(Win) 10 Domini'		, 'PSKELS'			, 3.00		, 7620			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS54'		, 'ELS x Plesk Panel 10.x/11.x and Later (Lease)(Win) 100 Domini'		, 'PSKELS'			, 12.00		, 7621			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS55'		, 'ELS x Panel 10.x/11.x and Later (Lease)(Win) Domini Illimitati'		, 'PSKELS'			, 12.00		, 7622			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS56'		, 'ELS x Plesk 12 Web Admin(Max 10 Siti)'								, 'PSKELS'			, 3.00		, 7623			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS57'		, 'ELS x Plesk 12 Web Host(Siti Illimitati)'							, 'PSKELS'			, 12.00		, 7624			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS58'		, 'ELS x Plesk 12 Web Pro(Max 30 Siti)'									, 'PSKELS'			, 5.00		, 7625			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS59'		, 'ELS x Plesk 12 per VPS Web Admin(Max 10 Siti)'						, 'PSKELS'			, 3.00		, 7626			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS60'		, 'ELS x Plesk 12 per VPS Web Host(Siti Illimitati)'					, 'PSKELS'			, 9.00		, 7627			, NULL				, NULL				, NULL				, NULL		, NULL),
			('ELS61'		, 'ELS x Plesk 12 per VPS Web Pro(Max 30 Siti)'							, 'PSKELS'			, 5.00		, 7628			, NULL				, NULL				, NULL				, NULL		, NULL)

			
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
			  WHERE PriceListCode in (
					select distinct PL.PriceListCode
					from COMM_PriceLists PL
					inner join COMM_ProductCategories PC ON PC.ProductCategoryID = PL.ProductCategoryID
					where PC.ProductCategoryCode = 'DED-SRV'			  
			  )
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