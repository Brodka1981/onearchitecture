use ArubaCommSys

--Begin Transaction 
print '------------------------------------------------------------------------'
print 'AGGIUNTA DEI NUOVI PRODOTTI HOUSING AL CATALOGO DEI SERVER DEDICATI	   '
print '------------------------------------------------------------------------'


	
DECLARE @TblNewProducts TABLE ( 
			Iterator INT IDENTITY(1, 1), 
			ProductCode varchar(50), 
			ProductName nvarchar(128), 
			ProductCategoryCode nvarchar(128), 
			ProductPrice decimal(18,2), 
			ProductTechnorailID int
			)


	INSERT INTO @TblNewProducts
	--		ProductCode		| ProductName											|  PCCode	  | Price | TechnorailID
	VALUES 	('HOUSING22C'	, 'HOUSING'												, 'HOUSING'   , 59.00 ,		5894	), 
			('HO2_22C'		, 'Unità aggiuntive oltre la seconda per server RACK'	, 'UNIT-HOU'  ,  7.50 ,		5895	),
			('HO3_22C'		, 'Pacchetto Potenza aggiuntiva 100 Watt'				, 'POW-HOU'	  , 33.90 ,		5896	)

 	print 'inzializzata tabella temporanea dei nuovi prodotti Housing'
	

DECLARE @GlobalIterator int
DECLARE @MaxGlobalIterator int

SELECT @MaxGlobalIterator = MAX(Iterator), @GlobalIterator = 1
FROM   @TblNewProducts

WHILE @GlobalIterator <= @MaxGlobalIterator 
BEGIN

	--select @GlobalIterator 
	declare @NewProductCode varchar(50)
	declare @NewProductName nvarchar(128)
	declare @NewProductCategoryCode nvarchar(128)
	declare @NewProductPrice decimal(18,2)
	declare @NewProductTechnorailID int 
	

			SELECT 
			@NewProductCode = ProductCode,
			@NewProductName = ProductName,
			@NewProductCategoryCode = ProductCategoryCode,
			@NewProductPrice =ProductPrice,
			@NewProductTechnorailID =ProductTechnorailID
		FROM 
			@TblNewProducts 
		WHERE Iterator = @GlobalIterator


		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		---CREA NUOVI PRODOTTI 
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) + 'GESTIONE INSERIMENTO NUOVO PRODOTTO  ' +  @NewProductName + ' - ' + @NewProductCode
		print '------------------------------------------------------------------------'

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
		--LE PRICELISTELEM VANNO INSERITE SOLO PER IL NUOVO PRICELIST DEI SERVER DEDICATI (VD PRODUCTCATEGORY 331	DED-SRV)
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) + 'GESTIONE PRICELIST-ELEMENTS'

		declare @ProductCategoryCode varchar(50) = 'DED-SRV'

		declare @PeriodTypeId int
		select @PeriodTypeId = PeriodTypeId from COMM_PeriodTypes where Description = 'mese/i'
		   
		declare @MaxIterator INT = 0
		declare @Iterator INT  = 0

		CREATE TABLE #TblPriceLists( Iterator INT IDENTITY(1, 1), PriceListID INT )

		INSERT INTO #TblPriceLists( PriceListID )
		SELECT MAX([PriceListID])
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

				declare @NewPriceListElementId int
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
					print 'update - prod: ' + CAST(@NewProductId AS NVARCHAR(30)) + ' plist: ' + CAST(@PriceListId AS NVARCHAR(30)) + ' price: ' + CAST(@NewProductPrice AS NVARCHAR(30))
				end

				SET @Iterator = @Iterator + 1;
		   END

		DROP TABLE #TblPriceLists 
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		declare @BrandId int
		select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'


		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--INCOMPATIBILITA CON I PRODOTTI EREDITATI DAI VECCHI PRODOTTI CESSATI
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) + 'GESTIONE INCOMPATIBILITA CON I PRODOTTI EREDITATI DAI VECCHI PRODOTTI CESSATI'

		if @NewProductCode = 'HOUSING22C'
			begin
				print 'nessuna incompatibilità inserita'
			end
		else 
		begin
			declare @MaxIterator2 INT = 0
			declare @Iterator2 INT  = 0

			CREATE TABLE #TblIncompatibleProducts ( Iterator INT IDENTITY(1, 1), ProductID INT )

			INSERT INTO #TblIncompatibleProducts( ProductID )
			SELECT p.ProductID
			  FROM [ArubaCommSys].[dbo].[COMM_Products] p
			  where p.ProductCode in (
					'BASIC1_2'
					,'BASIC2_2'
					,'STD2_3'
					,'STD3_3'
					,'PRO1_5'
					,'PRO2_5'
					,'PRO3_5'
					,'PRO4_4'
					,'PRO_STORAGE1_5'
					,'PRO_STORAGE2_5'
					,'PRO_STORAGE3_5'
					,'STD2_5_15A'
					,'STD3_5_15A'
					,'PRO1_6_15A'
					,'PRO2_6_15A'
					,'PRO3_7_15A'
					,'PRO4_7_15A'
					,'PRO5_6_15A'
					,'PRO_STORAGE1_6_15A'
					,'PRO_STORAGE3_6_15A'
					,'BASIC1_3_15B'
					,'BASIC2_3_15B'
					,'PRO1_7_15C'
					,'PRO_STORAGE2_7_15C'
					,'PRO_STORAGE3_7_15C'
					,'BASIC1_4_16A'
					,'BASIC2_4_16A'
					,'STD1_5_16B'
					,'STD2_6_17A'
					,'STD3_6_17A'
					,'BASIC1_5_19A'
					,'BASIC2_5_19A'
					,'STD1_7_19A'
					,'STD2_7_19A'
					,'STD3_7_19A'
					,'PRO1_8_19A'
					,'PRO3_8_19A'
					,'PRO4_8_19A'
					,'PRO5_8_19A'
					,'PRO_STORAGE2_8_19A'
					,'PRO_STORAGE3_8_19A'
					,'STD2_8_20A'
					,'STD3_8_20A'
				  )
			print 'caricamento tabella temp #TblIncompatibleProducts'

			SELECT @MaxIterator2 = MAX(Iterator), @Iterator2 = 1
			FROM   #TblIncompatibleProducts

			WHILE @Iterator2 <= @MaxIterator2
			   BEGIN
						
					declare @IncompatibleProductId int = 0
					select @IncompatibleProductId = ProductID from #TblIncompatibleProducts where Iterator = @Iterator2
						
					if not exists(select 1 from COMM_CatalogRules where ProductAID = @NewProductId and ProductBID = @IncompatibleProductId and CatalogRuleTypeID = 3)
					begin
					
						INSERT INTO [dbo].[COMM_CatalogRules]
							   ([ProductAID],[CatalogRuleTypeID],[BrandID],[ProductBID],[Locked])
						 VALUES
							   (@NewProductId,3,@BrandId,@IncompatibleProductId,0)
						 print 'inserita regola di incompatibilità tra i prodotti: ' + CAST(@NewProductId AS NVARCHAR(30)) + ' e ' + CAST(@IncompatibleProductId AS NVARCHAR(30))
					end
					else
					begin
						print 'nessuna operazione eseguita'
					end

					SET @Iterator2 = @Iterator2 + 1;
			   END

			DROP TABLE #TblIncompatibleProducts
		end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--INCOMPATIBILITA CON LE CATEGORIE DI SERVER  READY, BASIC, STANDARD, PROFESSIONAL e STORAGE
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		print CHAR(13) + CHAR(13) + 'GESTIONE INCOMPATIBILITA CON LE CATEGORIE DI SERVER  READY, BASIC, STANDARD, PROFESSIONAL e STORAGE'

		declare @ProductCategoryCodeServer varchar(50) = 'SERVER'
		declare @ProductCategoryCodeOfferte varchar(50) = 'OFFERTE' -->READY (?? TODO: verificare con Manuele)

		if @NewProductCode = 'HOUSING22C'
			begin
				print 'nessuna incompatibilità inserita'
			end
		else 
		begin
			declare @MaxIterator3 INT = 0
			declare @Iterator3 INT  = 0

			CREATE TABLE #TblIncompatibleSrvCategories ( Iterator INT IDENTITY(1, 1), SrvCategoryID INT )

			INSERT INTO #TblIncompatibleSrvCategories( SrvCategoryID )
				SELECT f.[ProductCategoryID]
					FROM [ArubaCommSys].[dbo].[COMM_ProductCategories] p
					inner join [ArubaCommSys].[dbo].[COMM_ProductCategories] f on f.ParentCategoryId = p.ProductCategoryId
					where p.ProductCategoryCode = @ProductCategoryCodeServer or f.ProductCategoryCode = @ProductCategoryCodeOfferte
			print 'caricamento tabella temp #TblIncompatibleProducts'

			SELECT @MaxIterator3 = MAX(Iterator), @Iterator3 = 1
			FROM   #TblIncompatibleSrvCategories

			WHILE @Iterator3 <= @MaxIterator3
			   BEGIN
						
					declare @IncompatibleSrvCategoryId int = 0
					select @IncompatibleSrvCategoryId = SrvCategoryID from #TblIncompatibleSrvCategories where Iterator = @Iterator3
						
					if not exists(select 1 from COMM_CatalogRules where ProductAID = @NewProductId and ProductCategoryBID = @IncompatibleSrvCategoryId and CatalogRuleTypeID = 3)
					begin
					
						INSERT INTO [dbo].[COMM_CatalogRules]
						   ([ProductAID],[CatalogRuleTypeID],[BrandID],[ProductCategoryBID],[Locked])
					 VALUES
						   (@NewProductId,3,@BrandId,@IncompatibleSrvCategoryId,0)
						 print 'inserita regola di incompatibilità tra il prodotto: ' + CAST(@NewProductId AS NVARCHAR(30)) + ' e la categoria: ' + CAST(@IncompatibleSrvCategoryId AS NVARCHAR(30))
					end
					else
					begin
						print 'nessuna operazione eseguita'
					end

					SET @Iterator3 = @Iterator3 + 1;
			   END

			DROP TABLE #TblIncompatibleSrvCategories
		end


		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--REGOLE DI ROOT E ADDON SUI SERVER DELLA CATEGORIA HOUSING 
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) + 'GESTIONE REGOLE DI ROOT E ADDON'

		declare @CategoryAddOnId int = 0
		select @CategoryAddOnId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'HOUSING'

		if @NewProductCode = 'HOUSING22C'
			begin
					if not exists(select 1 from COMM_CatalogRules where ProductAID = @NewProductId and CatalogRuleTypeID = 1)
					begin
						INSERT INTO [dbo].[COMM_CatalogRules]
								([ProductAID],[CatalogRuleTypeID],[BrandID],[Locked])
							VALUES
								(@NewProductId, 1, @BrandId, 0)
							print 'inserita regola di definizione di prodotto principale per il prodotto: ' + CAST(@NewProductId AS NVARCHAR(30))
					end
					else
					begin
						print 'nessuna operazione eseguita'
					end

					--inserimento in BaseConfiguration del prodotto principale HOUSING22C
					if not exists(select 1 from COMM_BaseConfigurations where MainProductCode='HOUSING22C')
					begin
						INSERT INTO [dbo].[COMM_BaseConfigurations]
								([BrandID],[CategoryId],[Name],[DisplayName], [MainProductCode])
							SELECT TOP 1 [BrandID],[CategoryId],[Name],[DisplayName],'HOUSING22C'
							FROM [dbo].[COMM_BaseConfigurations]
							WHERE CategoryId=@CategoryAddOnId and BrandId=@BrandID
							print 'inserito record di definizione di prodotto principale in BaseConfiguration per il prodotto: ' + CAST(@NewProductId AS NVARCHAR(30))
					end

					declare @CurrentBaseConfMainProdID int = 0
					select @CurrentBaseConfMainProdID = BaseConfigurationID from COMM_BaseConfigurations where MainProductCode='HOUSING' and CategoryId=@CategoryAddOnId and BrandId=@BrandID

					declare @NewBaseConfMainProdID int = 0
					select @NewBaseConfMainProdID = BaseConfigurationID from COMM_BaseConfigurations where MainProductCode='HOUSING22C' and CategoryId=@CategoryAddOnId and BrandId=@BrandID

						--inserimento in BaseConfigurationProducts delle relazioni tra i prodotti collegati al vecchio prod principale HOUSING al nuovo HOUSING22C
					if not exists (select 1 from COMM_BaseConfigurationsProducts b join COMM_Products p on p.ProductID=b.ProductID where p.ProductCode = 'CPNV10' and b.BaseConfigurationID = @NewBaseConfMainProdID)
					begin
						INSERT INTO [dbo].[COMM_BaseConfigurationsProducts]
								([BaseConfigurationID],[ProductID],[Quantity])
							SELECT TOP 1 @NewBaseConfMainProdID, b.[ProductID], [Quantity]
							FROM COMM_BaseConfigurationsProducts b 
							JOIN COMM_Products p on p.ProductID=b.ProductID 
							WHERE p.ProductCode = 'CPNV10' and b.BaseConfigurationID = @CurrentBaseConfMainProdID
						print 'inserita in BaseConfigurationsProducts relazione tra il prodotto CPNV10 e il prodotto principale HOUSING22C'
					end

					if not exists (select 1 from COMM_BaseConfigurationsProducts b join COMM_Products p on p.ProductID=b.ProductID where p.ProductCode = 'POWNV3' and b.BaseConfigurationID = @NewBaseConfMainProdID)
					begin
						INSERT INTO [dbo].[COMM_BaseConfigurationsProducts]
								([BaseConfigurationID],[ProductID],[Quantity])
							SELECT TOP 1 @NewBaseConfMainProdID, b.[ProductID], [Quantity]
							FROM COMM_BaseConfigurationsProducts b 
							JOIN COMM_Products p on p.ProductID=b.ProductID 
							WHERE p.ProductCode = 'POWNV3' and b.BaseConfigurationID = @CurrentBaseConfMainProdID
						print 'inserita in BaseConfigurationsProducts relazione tra il prodotto POWNV3 e il prodotto principale HOUSING22C'
					end

					if not exists (select 1 from COMM_BaseConfigurationsProducts b join COMM_Products p on p.ProductID=b.ProductID where p.ProductCode = 'CPNV10_15A' and b.BaseConfigurationID = @NewBaseConfMainProdID)
					begin
						INSERT INTO [dbo].[COMM_BaseConfigurationsProducts]
								([BaseConfigurationID],[ProductID],[Quantity])
							SELECT TOP 1 @NewBaseConfMainProdID, b.[ProductID], [Quantity]
							FROM COMM_BaseConfigurationsProducts b 
							JOIN COMM_Products p on p.ProductID=b.ProductID 
							WHERE p.ProductCode = 'CPNV10_15A' and b.BaseConfigurationID = @CurrentBaseConfMainProdID
						print 'inserita in BaseConfigurationsProducts relazione tra il prodotto CPNV10_15A e il prodotto principale HOUSING22C'
					end

					if not exists (select 1 from COMM_BaseConfigurationsProducts b join COMM_Products p on p.ProductID=b.ProductID where p.ProductCode = 'POWNV3_15A' and b.BaseConfigurationID = @NewBaseConfMainProdID)
					begin
						INSERT INTO [dbo].[COMM_BaseConfigurationsProducts]
								([BaseConfigurationID],[ProductID],[Quantity])
							SELECT TOP 1 @NewBaseConfMainProdID, b.[ProductID], [Quantity]
							FROM COMM_BaseConfigurationsProducts b 
							JOIN COMM_Products p on p.ProductID=b.ProductID 
							WHERE p.ProductCode = 'POWNV3_15A' and b.BaseConfigurationID = @CurrentBaseConfMainProdID
						print 'inserita in BaseConfigurationsProducts relazione tra il prodotto POWNV3_15A e il prodotto principale HOUSING22C'
					end
			end
		else if @NewProductCode = 'HO2_22C'
			begin
					if not exists(select 1 from COMM_CatalogRules where ProductAID = @NewProductId and ProductCategoryBID = @CategoryAddOnId and CatalogRuleTypeID = 2)
					begin
						INSERT INTO [dbo].[COMM_CatalogRules]
							   ([ProductAID],[CatalogRuleTypeID],[BrandID],[ProductCategoryBID],[MinQuantity], [MaxQuantity], [Locked])
						 VALUES
							   (@NewProductId,2,@BrandId,@CategoryAddOnId,0,4,0)
						 print 'inserita regola di addon del prodotto: ' + CAST(@NewProductId AS NVARCHAR(30)) + ' rispetto alla categoria: ' + CAST(@CategoryAddOnId AS NVARCHAR(30))
					end
					else
					begin
						print 'nessuna operazione eseguita'
					end
			end
		else 
			begin
					if not exists(select 1 from COMM_CatalogRules where ProductAID = @NewProductId and ProductCategoryBID = @CategoryAddOnId and CatalogRuleTypeID = 2)
					begin
						INSERT INTO [dbo].[COMM_CatalogRules]
								([ProductAID],[CatalogRuleTypeID],[BrandID],[ProductCategoryBID],[MinQuantity], [MaxQuantity], [Locked])
							VALUES
								(@NewProductId,2,@BrandId,@CategoryAddOnId,0,10,0)
							print 'inserita regola di addon del prodotto: ' + CAST(@NewProductId AS NVARCHAR(30)) + ' rispetto alla categoria: ' + CAST(@CategoryAddOnId AS NVARCHAR(30))
					end
					else
					begin
						print 'nessuna operazione eseguita'
					end
		end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		if @NewProductCode = 'HOUSING22C'
			begin
			--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
			--MAPPINGS (DI TIPO 2, 3, 4 e 5 VERSO IDTECHNORAIL E COD NUMERICO = 11) PER IL PRODOTTO HOUSING22C
			--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
			print CHAR(13) + CHAR(13) + 'GESTIONE MAPPING TECHNORAIL DI TIPO 2, 3, 4 e 5'

			if @NewProductTechnorailID > 0 and not exists (select 1 from COMM_ProductTechnorailSingleMappings where MappingTypeID = 2 and ProductID = @NewProductId and TechnorailId = 11)
				begin		
					insert into COMM_ProductTechnorailSingleMappings (MappingTypeID,ProductId,TechnorailId)
					values(2, @NewProductId, 11)
				end
			else
				begin
					print 'nessuna operazione eseguita'
				end


			if @NewProductTechnorailID > 0 and not exists (select 1 from COMM_ProductTechnorailSingleMappings where MappingTypeID = 3 and ProductID = @NewProductId and TechnorailId = @NewProductTechnorailID)
				begin
					insert into COMM_ProductTechnorailSingleMappings (MappingTypeID,ProductId,TechnorailId)
					values(3, @NewProductId, @NewProductTechnorailID)			
				end
			else
				begin
					print 'nessuna operazione eseguita'
				end

			if @NewProductTechnorailID > 0 and not exists (select 1 from COMM_ProductTechnorailSingleMappings where MappingTypeID = 4 and ProductID = @NewProductId and TechnorailId = @NewProductTechnorailID)
				begin
					insert into COMM_ProductTechnorailSingleMappings (MappingTypeID,ProductId,TechnorailId)
					values(4, @NewProductId, @NewProductTechnorailID)			
				end
			else
				begin
					print 'nessuna operazione eseguita'
				end

			if @NewProductTechnorailID > 0 and not exists (select 1 from COMM_ProductTechnorailSingleMappings where MappingTypeID = 5 and ProductID = @NewProductId and TechnorailId = @NewProductTechnorailID)
				begin
					insert into COMM_ProductTechnorailSingleMappings (MappingTypeID,ProductId,TechnorailId)
					values(5, @NewProductId, @NewProductTechnorailID)			
				end
			else
				begin
					print 'nessuna operazione eseguita'
				end
			--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
			end
		else
			begin
			--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
			--MAPPINGS (SIA DI TIPO 1 CHE 2, RISPETT. VERSO IDTECHNORAIL E COD NUMERICO = 5) PER I PRODOTTI HO2_22C e HO3_22C
			--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
			print CHAR(13) + CHAR(13) + 'GESTIONE MAPPING TECHNORAIL DI TIPO 1 e 2'

			if @NewProductTechnorailID > 0 and not exists (select 1 from COMM_ProductTechnorailSingleMappings where MappingTypeID = 1 and ProductID = @NewProductId and TechnorailId = @NewProductTechnorailID)
				begin
					insert into COMM_ProductTechnorailSingleMappings (MappingTypeID,ProductId,TechnorailId)
					values(1, @NewProductId, @NewProductTechnorailID)			
				end
			else
				begin
					print 'nessuna operazione eseguita'
				end

			if @NewProductTechnorailID > 0 and not exists (select 1 from COMM_ProductTechnorailSingleMappings where MappingTypeID = 2 and ProductID = @NewProductId and TechnorailId = 5)
				begin		
					insert into COMM_ProductTechnorailSingleMappings (MappingTypeID,ProductId,TechnorailId)
					values(2, @NewProductId, 5)
				end
			else
				begin
					print 'nessuna operazione eseguita'
				end
			--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
			end

	SET @GlobalIterator = @GlobalIterator + 1
END                                                          		
--Rollback