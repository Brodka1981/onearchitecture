--************************************************************************
-- 1. Inserimento nuovi prodotti: DB10_22B, DB11_22B, DB12_22B 			**
-- 2. Aggiungere gli articoli technorail nella articoli_tiposervizi con 8 **
--************************************************************************

use ArubaCommSys

print '---------------------------------'
print 'CREAZIONE LICENZE SQL SERVER 1019'
print '---------------------------------'

DECLARE @TblNewProducts TABLE ( 
			Iterator INT IDENTITY(1, 1), 
			ProductCode varchar(50), 
			ProductName nvarchar(128), 
			ProductCategoryCode nvarchar(128), 
			ProductPrice decimal(18,2), 
			ProductTechnorailID int
			)

			
	INSERT INTO @TblNewProducts
	--	     prod-code 	| product name                | cat-code   |   price | technorail-id
	----------------------------------------------------------------------------------------------
	VALUES 	('DB10_22B'	,'SQL Server 2019 Web'        ,	'DB-MSSQL' ,    5.50 ,	5865			), 
			('DB11_22B'	,'SQL Server 2019 Standard'   ,	'DB-MSSQL' ,   86.00 ,	5866			),
			('DB12_22B'	,'SQL Server 2019 Enterprise' ,	'DB-MSSQL' ,  300.00 ,	5867			)
	print 'inzializzata tabella temporanea dei nuovi prodotti da inserire in ArubaCommSys'			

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
			@NewProductPrice=ProductPrice,
			@NewProductTechnorailID =ProductTechnorailID
		FROM 
			@TblNewProducts 
		WHERE Iterator = @GlobalIterator
	
		print CHAR(13) + CHAR(13)
		print '-------------------------------------------------------------------------------'
		print 'GESTIONE INSERIMENTO NUOVO PRODOTTO  ' +  @NewProductCode
		print '-------------------------------------------------------------------------------'

		declare @BrandId int
		declare @CompanyId int
		declare @NewProductId int
		declare @NewProductCategoryId int

		SET @BrandId = NULL
		SET @CompanyId = NULL
		SET @NewProductId = NULL
		SET @NewProductCategoryId = NULL
		

		select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'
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
		----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------


		----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--GESTIONE PRICELISTITEMS E PRICE-MODIFIER-RULES LE (I REC VANNO INSERITI PER I PRICELIST SEGUENTI (DCSERVICE_19A DCSERVICE_20A DCSERVICE_21A DCSERVICE_21B DCSERVICE_22A DCSERVICE_22B)
		----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) + 'GESTIONE PRICELIST-ELEMENTS e PRICE-MODIFIER-RULES'
		print '--------------------------------------------------'

		declare @PeriodTypeId int
		select @PeriodTypeId = PeriodTypeId from COMM_PeriodTypes where Description = 'mese/i'
		   
		declare @MaxIterator INT
		declare @Iterator INT

		SET @MaxIterator = 0
		SET @Iterator = 0


		CREATE TABLE #TblPriceLists( Iterator INT IDENTITY(1, 1), PriceListID INT )

		INSERT INTO #TblPriceLists( PriceListID )
		SELECT [PriceListID]
		  FROM [ArubaCommSys].[dbo].[COMM_PriceLists]
		  WHERE PriceListCode IN ('DCSERVICE_19A', 'DCSERVICE_20A', 'DCSERVICE_21A', 'DCSERVICE_21B', 'DCSERVICE_22A', 'DCSERVICE_22B')
		print 'caricamento tabella temp @TblPriceLists'

		SELECT @MaxIterator = MAX(Iterator), @Iterator = 1
		FROM   #TblPriceLists

		--select @MaxIterator, @Iterator 

		WHILE @Iterator <= @MaxIterator 
		   BEGIN 
				--------------------------
				--Gestione PriceListItems
			    --------------------------
				declare @PriceListId int
				select @PriceListId = PriceListId from #TblPriceLists where Iterator = @Iterator

				declare @NewPriceListElementId int 
				SET @NewPriceListElementId = NULL
				select @NewPriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListID = @PriceListId and ProductID = @NewProductId and PricingTypeID = 2

				if @NewPriceListElementId is null 
				begin	
					INSERT INTO [dbo].[COMM_PriceListElements]
					   ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy])
					VALUES (@NewProductPrice,12,1,@PeriodTypeId,2,@NewProductId,1,@PriceListId,GETUTCDATE(),'system')
					print 'pricelistitem: eseguita insert - prod: ' + CAST(@NewProductId AS NVARCHAR(30)) + ' plist: ' + CAST(@PriceListId AS NVARCHAR(30)) + ' price: ' + CAST(@NewProductPrice AS NVARCHAR(30))
				end
				else
				begin	
					update [COMM_PriceListElements]  
					   set Price = @NewProductPrice
					 where PriceListElementID = @NewPriceListElementId
					print 'pricelistitem: eseguito update - prod: ' + CAST(@NewProductId AS NVARCHAR(30)) + ' plist: ' + CAST(@PriceListId AS NVARCHAR(30)) + ' price: ' + CAST(@NewProductPrice AS NVARCHAR(30))
				end

				-----------------------------
				--Gestione PriceModifierRules
			    -----------------------------
				declare @NewPriceModifierRuleId int 
				SET @NewPriceModifierRuleId = NULL
				select @NewPriceModifierRuleId = PriceModifierRuleId from COMM_PriceModifierRules where PriceListID = @PriceListId and ProductID = @NewProductId and PricingTypeID = 2 

				if @NewPriceModifierRuleId is null 
				begin	
					INSERT INTO [dbo].[COMM_PriceModifierRules]
					   ([BrandID],[PriceListID],[ProductID],[PricingTypeID],[Price],[CustomModifier])
					VALUES (@BrandId, @PriceListId, @NewProductId, 2, 0.0,'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.MinCoreSqlServerModifier')

					print 'pricelist modifier rule: eseguita insert - prod: ' + CAST(@NewProductId AS NVARCHAR(30)) + ' plist: ' + CAST(@PriceListId AS NVARCHAR(30)) + ' price: ' + CAST(@NewProductPrice AS NVARCHAR(30))
				end
				else
				begin	
					print 'pricelist modifier rule: nessuna operazione eseguita'
				end

				SET @Iterator = @Iterator + 1;
		   END
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--ADDON DEL PRODOTTO SULLA CATEGORIA OFFERTE DEI SERVER DEDICATI
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) + 'GESTIONE ADDON'
		print '--------------------------------------------------'

		declare @CategoryServerId int
		SELECT @CategoryServerId = [ProductCategoryID] 
			FROM [ArubaCommSys].[dbo].[COMM_ProductCategories] where ProductCategoryCode = 'OFFERTE' 

		
		if not exists(select 1 from COMM_CatalogRules where ProductAID = @NewProductId and ProductCategoryBID = @CategoryServerId and CatalogRuleTypeID = 2)
		begin
			INSERT INTO [dbo].[COMM_CatalogRules]
				   ([ProductAID],[CatalogRuleTypeID],[BrandID],[ProductCategoryBID],[Locked])
			VALUES
				   (@NewProductId,2,@BrandId,@CategoryServerId,0)
			print 'addon: eseguita insert - prod: ' + CAST(@NewProductId AS NVARCHAR(30)) + ' cat: ' + CAST(@CategoryServerId AS NVARCHAR(30))
		end
		else
		begin
			print 'addon: nessuna operazione eseguita'
		end
		


		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--INCOMPATIBILITÀ CON GLI HOUSING e i BASIC 1.5 e 2.5
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) + 'GESTIONE INCOMPATIBILITA'
		print '--------------------------------------------------'

		declare @MaxIterator2 INT
		declare @Iterator2 INT
		
		SET @MaxIterator2 = 0
		SET @Iterator2 = 0

		CREATE TABLE #TblIncompatibleProducts ( Iterator INT IDENTITY(1, 1), ProductID INT )

		INSERT INTO #TblIncompatibleProducts( ProductID )
		SELECT [ProductID]
		  FROM [ArubaCommSys].[dbo].[COMM_Products]
		  WHERE ProductCode = 'HOUSING' 
			 or ProductCode = (CASE WHEN @NewProductCode = 'DB10_22B' THEN 'HOUSING' ELSE 'BASIC1_5_19A' END)
			 or ProductCode = (CASE WHEN @NewProductCode = 'DB10_22B' THEN 'HOUSING' ELSE 'BASIC2_5_19A' END)
		print 'caricamento tabella temp @TblIncompatibleProducts'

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
					print 'incompatibilità: eseguita insert - prod: ' + CAST(@NewProductId AS NVARCHAR(30)) + ' incompatible product: ' + CAST(@IncompatibleProductId AS NVARCHAR(30))
				end
				else
				begin
					print 'incompatibilità: nessuna operazione eseguita'
				end

				SET @Iterator2 = @Iterator2 + 1;
			END
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--MAPPINGS (DI TIPO 1 VERSO TECHNORAIL-ID)
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) + 'GESTIONE MAPPING TECHNORAIL'
		print '--------------------------------------------------'

		if @NewProductTechnorailID > 0 and not exists (select 1 from COMM_ProductTechnorailSingleMappings where MappingTypeID = 1 and ProductID = @NewProductId and TechnorailId = @NewProductTechnorailID)
			begin
				insert into COMM_ProductTechnorailSingleMappings (MappingTypeID,ProductId,TechnorailId)
				values(1, @NewProductId, @NewProductTechnorailID)			
			end
		else
			begin
				print 'nessuna operazione eseguita'
			end

		--if @NewProductTechnorailID > 0 and not exists (select 1 from COMM_ProductTechnorailSingleMappings where MappingTypeID = 2 and ProductID = @NewProductId and TechnorailId = 4)
		--	begin		
		--		insert into COMM_ProductTechnorailSingleMappings (MappingTypeID,ProductId,TechnorailId)
		--		values(2, @NewProductId, 4)
		--	end
		--else
		--	begin
		--		print 'nessuna operazione eseguita'
		--	end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

	DROP TABLE #TblPriceLists 
	DROP TABLE #TblIncompatibleProducts
	SET @GlobalIterator = @GlobalIterator + 1
END
