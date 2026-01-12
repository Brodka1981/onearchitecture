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
			NumCore			int,
			NumCpu			int
			)

	INSERT INTO @TblNewProducts
	--		ProductCode			| ProductName											|  PCCode	  	| 	Price  | TechnorailID	|	NumCorePFRule	| 	NumCpuPFRule	|	NumCore	| NumCpu  	  --	 
	VALUES 	('VDS1NV_22D'		, 'Virtual Dedicated Server (VDS) - OpenStack'			, 'HWNV'	  	,    0.00 ,	   	   0		,		NULL		,		NULL		,	NULL	,	NULL	),
	                                                                                                                                                                                              
			('VDS101_22D'		, 'VDS - 101 (1 vCPU, 2 GB RAM,  20 GB NVMe)'	, 'VDS-OPENSTACK-SIZE'	,  	13.20 ,	   	6296		,		'true'		,		'true'		,	  1		,	  1		),
			('VDS102_22D'		, 'VDS - 102 (2 vCPU, 4 GB RAM,  80 GB NVMe)'	, 'VDS-OPENSTACK-SIZE'	,  	20.10 ,	   	6297		,		'true'		,		'true'		,	  2		,	  2		),
			('VDS103_22D'		, 'VDS - 103 (4 vCPU, 8 GB RAM, 120 GB NVMe)'	, 'VDS-OPENSTACK-SIZE'	,  	31.20 ,	   	6298		,		'true'		,		'true'		,	  4		,	  4		),
			
			('VDSOS1_22D'		, 'Linux CentOS 7.9 64bit'								, 'OS-CentOs' 	,  	   	0 ,	  	6299		,		NULL		,		NULL		,	NULL	,	NULL	),
			('VDSOS2_22D'		, 'Almalinux 9'											, 'OS-Alma'	  	,  	   	0 ,   	6300		,		NULL		,		NULL		,	NULL	,	NULL	),
			('VDSOS3_22D'		, 'Ubuntu 20.04 LTS Server Edition 64bit'				, 'OS-Ubuntu' 	,  		0 ,   	6301		,		NULL		,		NULL		,	NULL	,	NULL	),
			('VDSOS4_22D'		, 'Debian GNU/Linux 10 64bit'							, 'OS-Debian' 	,  		0 ,	  	6302		,		NULL		,		NULL		,	NULL	,	NULL	),
			('VDSOS5_22D'		, 'Debian GNU/Linux 11 64bit'							, 'OS-Debian' 	,  		0 ,	  	6303		,		NULL		,		NULL		,	NULL	,	NULL	),
			('VDSOSW1_22D'		, 'Windows Server 2016 64bit'							, 'OS-Win-2016' , 	11.68 ,	  	6304		,		NULL		,		NULL		,	NULL	,	NULL	),
			('VDSOSW2_22D'		, 'Windows Server 2019 64bit'							, 'OS-Win-2019' , 	11.68 ,	  	6305		,		NULL		,		NULL		,	NULL	,	NULL	),
			
			('VDSDB1_22D'		, 'SQL Server 2016 Web'									, 'DB-MSSQL' 	, 	 5.50 ,	  	6306		,		NULL		,		NULL		,	NULL	,	NULL	),
			('VDSDB2_22D'		, 'SQL Server 2016 Standard'							, 'DB-MSSQL' 	, 	84.00 ,	  	6307		,		NULL		,		NULL		,	NULL	,	NULL	)
			

 	print 'inzializzata tabella temporanea dei nuovi prodotti del listino'
	

DECLARE @GlobalIterator int
DECLARE @MaxGlobalIterator int

SELECT @MaxGlobalIterator = MAX(Iterator), @GlobalIterator = 1
FROM   @TblNewProducts

declare @BrandId int = 0
select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'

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
		--INCOMPATIBILITA CON I SERVER HOUSING
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13)
		print 'AGGIUNTA INCOMPATIBILITA'' TRA I NUOVI PRODOTTI DEI SERVER ' 
		print 'DEDICATI RISPETTO AI SERVER DELLA FAMIGLIA HOUSING		  '
		print '-----------------------------------------------------------'

		declare @FamCategoryId int = 0
		select @FamCategoryId = productcategoryID from comm_productCategories where productcategorycode = 'HOUSING'
		
		if not exists(select 1 from COMM_CatalogRules where ProductAID = @NewProductId AND ProductCategoryBID = @FamCategoryId and CatalogRuleTypeID = 3 and BrandId=@BrandId)
		begin
			insert into comm_catalogrules  (CatalogRuleTypeID, brandid, ProductAID, ProductCategoryBID, Locked)
			values (3, @BrandId, @NewProductId, @FamCategoryId, 0)
			print 'Inserita incompatibilità'
		end
		else
		begin
			print 'Nessuna operazione eseguita'
		end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--INCOMPATIBILITA CON I SERVER ADVANCED
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13)
		print 'AGGIUNTA INCOMPATIBILITA'' TRA I NUOVI PRODOTTI DEI SERVER ' 
		print 'DEDICATI RISPETTO AI SERVER DELLA FAMIGLIA ADVANCED        '
		print '-----------------------------------------------------------'

		set @FamCategoryId = 0
		select @FamCategoryId = productcategoryID from comm_productCategories where productcategorycode = 'ADVANCED'

		if not exists(select 1 from COMM_CatalogRules where ProductAID = @NewProductId AND ProductCategoryBID = @FamCategoryId and CatalogRuleTypeID = 3 and BrandId=@BrandId)
		begin
			insert into comm_catalogrules  (CatalogRuleTypeID, brandid, ProductAID, ProductCategoryBID, Locked)
			values (3, @BrandId, @NewProductId, @FamCategoryId, 0)
			print 'Inserita incompatibilità'
		end
		else
		begin
			print 'Nessuna operazione eseguita'
		end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--INCOMPATIBILITA CON I SERVER PROFESSIONAL
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13)
		print 'AGGIUNTA INCOMPATIBILITA'' TRA I NUOVI PRODOTTI DEI SERVER ' 
		print 'DEDICATI RISPETTO AI SERVER DELLA FAMIGLIA PROFESSIONAL    '
		print '-----------------------------------------------------------'

		set @FamCategoryId = 0
		select @FamCategoryId = productcategoryID from comm_productCategories where productcategorycode = 'PROFESSIONAL'

		if not exists(select 1 from COMM_CatalogRules where ProductAID = @NewProductId AND ProductCategoryBID = @FamCategoryId and CatalogRuleTypeID = 3 and BrandId=@BrandId)
		begin
			insert into comm_catalogrules  (CatalogRuleTypeID, brandid, ProductAID, ProductCategoryBID, Locked)
			values (3, @BrandId, @NewProductId, @FamCategoryId, 0)
			print 'Inserita incompatibilità'
		end
		else
		begin
			print 'Nessuna operazione eseguita'
		end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------


		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--INCOMPATIBILITA CON I SERVER STORAGE
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13)
		print 'AGGIUNTA INCOMPATIBILITA'' TRA I NUOVI PRODOTTI DEI SERVER ' 
		print 'DEDICATI RISPETTO AI SERVER DELLA FAMIGLIA STORAGE         '
		print '-----------------------------------------------------------'

		set @FamCategoryId = 0
		select @FamCategoryId = productcategoryID from comm_productCategories where productcategorycode = 'STORAGE'

		if not exists(select 1 from COMM_CatalogRules where ProductAID = @NewProductId AND ProductCategoryBID = @FamCategoryId and CatalogRuleTypeID = 3 and BrandId=@BrandId)
		begin
			insert into comm_catalogrules  (CatalogRuleTypeID, brandid, ProductAID, ProductCategoryBID, Locked)
			values (3, @BrandId, @NewProductId, @FamCategoryId, 0)
			print 'Inserita incompatibilità'
		end
		else
		begin
			print 'Nessuna operazione eseguita'
		end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------


		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--GESTIONE PRODUCT FEATURES (per calcolo licenze SO e Sql in base al numero dei core/cpu)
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
		
		if @NumCorePFRule is null and @NumCpuPFRule is null  
		begin
			print 'nessuna operazione eseguita'
		end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------


		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--MAPPINGS (SIA DI TIPO 1 CHE 2, RISPETT. VERSO IDTECHNORAIL E COD NUMERICO = 5 (=> Aruba.Business.ReadModel.Enums.OrderElementType: "Accessori")) 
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
				print 'mapping inserito sul codice numerico 5 (Accessori)'
			end
		else
			begin
				print 'nessuna operazione eseguita'
			end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

	SET @GlobalIterator = @GlobalIterator + 1
END                                                                                 		
--Rollback