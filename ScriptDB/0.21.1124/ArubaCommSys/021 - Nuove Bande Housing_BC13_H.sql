use ArubaCommSys


	declare @NewProductCode varchar(50) = 'BC13_H'
	declare @NewProductName nvarchar(128) = '2 Gb/s consumo 250TB/mese (Port-Channel 2x1 Gb/s)'
	declare @NewProductCategoryCode nvarchar(128) = 'BC'
	declare @NewProductPrice decimal(18,2) = 250
	declare @NewProductTechnorailID int  = 5778
	declare	@NewProductFeatureValueMax nvarchar(128) = '2'
	declare	@NewProductFeatureAbbreviationMax varchar(50) = 'GBS'
	declare	@NewProductFeatureValueLimit nvarchar(128) = '250'
	declare	@NewProductFeatureAbbreviationLimit varchar(50) = 'TBMONTH'
	
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		---CREA NUOVI PRODOTTI BANDE HOUSING 
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) + 'GESTIONE INSERIMENTO NUOVO PRODOTTO  ' +  @NewProductCode

		declare @NewProductId int
		declare @NewProductCategoryId int
		declare @CompanyId int


		select @CompanyId = SubjectId from CUST_Subjects where SubjectCode = 'ARUBA'
		select @NewProductCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @NewProductCategoryCode
		select @NewProductId = ProductID from COMM_Products where ProductCode = @NewProductCode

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
				   ,@NewProductName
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
			   set Name = @NewProductName
			where ProductID = @NewProductId
			print 'aggiornato COMM_products.Name: ' + CAST(@NewProductName AS NVARCHAR(128))
		end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------


		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--LE PRICELISTELEM VANNO INSERITE PER TUTTI I PRICELIST DEI SERVER DEDICATI (VD PRODUCTCATEGORY 331	DED-SRV)
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) + 'GESTIONE PRICELIST-ELEMENTS'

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
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--INSERIMENTO DELLE PRODUCT-FEATURES
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) + 'GESTIONE PRODUCT-FEATURES'

		declare @NewProductFeatureId int
		declare @UnitOfMeasurementId int 

		if @NewProductCategoryCode = 'BF' or @NewProductCategoryCode = 'BC'
		begin 
			select @UnitOfMeasurementId = UnitOfMeasurementID from COMM_UnitsOfMeasurement where Abbreviation = @NewProductFeatureAbbreviationMax

			select @NewProductFeatureId = ProductFeatureId from COMM_ProductFeatures where ProductID = @NewProductId and ProductFeatureCode = 'BAND_MAX'

			if @NewProductFeatureId is null
			begin 
				INSERT INTO [dbo].[COMM_ProductFeatures] ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
					 VALUES(@NewProductId, 'BAND_MAX', 'Bandwidth max', @NewProductFeatureValueMax, @UnitOfMeasurementId)
				print 'insert - product feature BAND_MAX: ' + @NewProductFeatureValueMax + ' ' + @NewProductFeatureAbbreviationMax + ' for product id: ' + CAST(@NewProductId AS NVARCHAR(30))
			end
			else
			begin
				UPDATE [dbo].[COMM_ProductFeatures]
				   SET [Value] = @NewProductFeatureValueMax,
						UnitOfMeasurementId = @UnitOfMeasurementId
				 WHERE ProductFeatureId = @NewProductFeatureId
				 print 'update - product feature BAND_MAX: ' + @NewProductFeatureValueMax + ' ' + @NewProductFeatureAbbreviationMax + ' for product id: ' + CAST(@NewProductId AS NVARCHAR(30))
			end
		
		end		 

		if @NewProductCategoryCode = 'BC' 
		begin

			select @UnitOfMeasurementId = UnitOfMeasurementID from COMM_UnitsOfMeasurement where Abbreviation = @NewProductFeatureAbbreviationLimit

			select @NewProductFeatureId = ProductFeatureId from COMM_ProductFeatures where ProductID = @NewProductId and ProductFeatureCode = 'BAND_LIMIT'

			if @NewProductFeatureId is null
			begin 
				INSERT INTO [dbo].[COMM_ProductFeatures] ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
					 VALUES(@NewProductId, 'BAND_LIMIT', 'Bandwidth limit', @NewProductFeatureValueLimit, @UnitOfMeasurementId)
				print 'insert - product feature BAND_LIMIT: ' + @NewProductFeatureValueLimit + ' ' + @NewProductFeatureAbbreviationLimit + ' for product id: ' + CAST(@NewProductId AS NVARCHAR(30))			 
			end
			else
			begin
				UPDATE [dbo].[COMM_ProductFeatures]
				   SET [Value] = @NewProductFeatureValueLimit, 
						UnitOfMeasurementId = @UnitOfMeasurementId
				 WHERE ProductFeatureId = @NewProductFeatureId
				 print 'update - product feature BAND_LIMIT: ' + @NewProductFeatureValueLimit + ' ' + @NewProductFeatureAbbreviationLimit + ' for product id: ' + CAST(@NewProductId AS NVARCHAR(30))			 
			end
		end
			 
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--INCOMPATIBILITÀ CON TUTTA LA CATEGORIA "SERVER" (CATEGORIE: BASIC, STANDARD, PROFESSIONAL, STORAGE + READY (OFFERTE))
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) + 'GESTIONE INCOMPATIBILITA'

		declare @ProductCategoryCodeServer varchar(50) = 'SERVER'
		declare @ProductCategoryCodeOfferte varchar(50) = 'OFFERTE' -->READY (?? TODO: verificare con Manuele)

		declare @BrandId int
		select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'

		declare @MaxIterator2 INT = 0
		declare @Iterator2 INT  = 0

		CREATE TABLE #TblProductCategories ( Iterator INT IDENTITY(1, 1), ProductCategoryID INT )

		INSERT INTO #TblProductCategories( ProductCategoryID )
		SELECT f.[ProductCategoryID]
		  FROM [ArubaCommSys].[dbo].[COMM_ProductCategories] p
		  inner join [ArubaCommSys].[dbo].[COMM_ProductCategories] f on f.ParentCategoryId = p.ProductCategoryId
		  where p.ProductCategoryCode = @ProductCategoryCodeServer or f.ProductCategoryCode = @ProductCategoryCodeOfferte
		print 'caricamento tabella temp @TblProductCategories'

		SELECT @MaxIterator2 = MAX(Iterator), @Iterator2 = 1
		FROM   #TblProductCategories

		WHILE @Iterator2 <= @MaxIterator2
		   BEGIN
						
				declare @CategoryServerId int
				select @CategoryServerId = ProductCategoryID from #TblProductCategories where Iterator = @Iterator2
						
				if not exists(select 1 from COMM_CatalogRules where ProductAID = @NewProductId and ProductCategoryBID = @CategoryServerId and CatalogRuleTypeID = 3)
				begin
					
					INSERT INTO [dbo].[COMM_CatalogRules]
						   ([ProductAID],[CatalogRuleTypeID],[BrandID],[ProductCategoryBID],[Locked])
					 VALUES
						   (@NewProductId,3,@BrandId,@CategoryServerId,0)
					 print 'insert incomp - prod: ' + CAST(@NewProductId AS NVARCHAR(30)) + ' cat: ' + CAST(@CategoryServerId AS NVARCHAR(30))
				end
				else
				begin
					print 'nessuna operazione eseguita'
				end

				SET @Iterator2 = @Iterator2 + 1;
		   END
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--MAPPINGS (SIA DI TIPO 1 CHE 2, RISPETT. VERSO IDTECHNORAIL E COD NUMERICO = 4)
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) + 'GESTIONE MAPPING TECHNORAIL'

		if @NewProductTechnorailID > 0 and not exists (select 1 from COMM_ProductTechnorailSingleMappings where MappingTypeID = 1 and ProductID = @NewProductId and TechnorailId = @NewProductTechnorailID)
			begin
				insert into COMM_ProductTechnorailSingleMappings (MappingTypeID,ProductId,TechnorailId)
				values(1, @NewProductId, @NewProductTechnorailID)			
			end
		else
			begin
				print 'nessuna operazione eseguita'
			end

		if @NewProductTechnorailID > 0 and not exists (select 1 from COMM_ProductTechnorailSingleMappings where MappingTypeID = 2 and ProductID = @NewProductId and TechnorailId = 4)
			begin		
				insert into COMM_ProductTechnorailSingleMappings (MappingTypeID,ProductId,TechnorailId)
				values(2, @NewProductId, 4)
			end
		else
			begin
				print 'nessuna operazione eseguita'
			end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

	DROP TABLE #TblPriceLists 
	DROP TABLE #TblProductCategories
