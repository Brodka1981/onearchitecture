use ArubaCommSys

--Begin Transaction 
print '----------------------------------------------------------------'
print 'AGGIUNTA DEI NUOVI FIREWALL AL CATALOGO DEI SERVER DEDICATI	   '
print '----------------------------------------------------------------'


	
DECLARE @TblNewProducts TABLE ( 
			Iterator INT IDENTITY(1, 1), 
			ProductCode varchar(50), 
			ProductName nvarchar(128), 
			ProductCategoryCode nvarchar(128), 
			ProductPrice decimal(18,2), 
			ProductTechnorailID int
			)


	INSERT INTO @TblNewProducts
	--		ProductCode | ProductName								|  PCCode | Price | TechnorailID
	VALUES 	('FW1_22B'	, 'Firewall Hw Basic (interfacce 100 Mbps)'	,	'FW'  , 15.00 ,		5885	), 
			('FW2_22B'	, 'Firewall Hw Fortinet Fortigate 40F'		,	'FW'  , 45.00 ,		5886	),
			('FW3_22B'	, 'Firewall Hw Fortinet Fortigate 40F UTP'	,	'FW'  , 70.00 ,		5887	),
			('FW4_22B'	, 'Firewall Hw Fortinet Fortigate 60F'		,	'FW'  , 55.00 ,		5888	),
			('FW5_22B'	, 'Firewall Hw Fortinet Fortigate 60F UTP'	,	'FW'  , 80.00 ,		5889	)
			
 	print 'inzializzata tabella temporanea dei nuovi prodotti FW'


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

		DROP TABLE #TblPriceLists 
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--INCOMPATIBILITÀ CON I PRODOTTI BASIC da 1.2 a 2.5 e HOUSING
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) + 'GESTIONE INCOMPATIBILITA'

		declare @BrandId int
		select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'

		declare @MaxIterator2 INT = 0
		declare @Iterator2 INT  = 0

		CREATE TABLE #TblIncompatibleProducts ( Iterator INT IDENTITY(1, 1), ProductID INT )

		INSERT INTO #TblIncompatibleProducts( ProductID )
		SELECT p.ProductID
		  FROM [ArubaCommSys].[dbo].[COMM_Products] p
		  where p.ProductCode in (
		   'HOUSING'
		  ,'BASIC1_2'
		  ,'BASIC2_2'
		  ,'BASIC1_3_15B'
		  ,'BASIC2_3_15B'
		  ,'BASIC1_4_16A'
		  ,'BASIC2_4_16A'
		  ,'BASIC1_5_19A'
		  ,'BASIC2_5_19A'
		  )
		print 'caricamento tabella temp #TblIncompatibleProducts'

		SELECT @MaxIterator2 = MAX(Iterator), @Iterator2 = 1
		FROM   #TblIncompatibleProducts

		WHILE @Iterator2 <= @MaxIterator2
		   BEGIN
						
				declare @IncompatibleProductId int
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
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--MAPPINGS (SIA DI TIPO 1 CHE 2, RISPETT. VERSO IDTECHNORAIL E COD NUMERICO = 5)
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
	
	SET @GlobalIterator = @GlobalIterator + 1
END                                                          		
--Rollback