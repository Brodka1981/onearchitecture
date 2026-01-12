use ArubaCommSys

--Begin Transaction 

--------------------------------------------------------------------------
--INSERIMENTO NUOVO LISTINO DCSERVICE_22D DEL CATALOGO DEI SERVER DEDICATI 
--------------------------------------------------------------------------
print '--------------------------------------------------------------------------------'
print '--------------------------------------------------------------------------------'
print '-- INSERIMENTO NUOVO LISTINO DEL CATALOGO DEI SERVER DEDICATI:  DCSERVICE_22D --'
print '--------------------------------------------------------------------------------'
print '--------------------------------------------------------------------------------'

declare @CurrencyId int = NULL
declare @BrandId int = NULL
declare @CompanyId int = NULL
declare @ProductCategoryId int =  NULL 

select @CurrencyId = CurrencyId from [COMM_Currencies] where [CurrencyCode]='EUR'
select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'
select @CompanyId = SubjectId from [CUST_Subjects] where [SubjectCode]='ARUBA'
select @ProductCategoryId = ProductCategoryId from [COMM_ProductCategories] where [ProductCategoryCode]='DED-SRV'

if not exists (select 1 from COMM_PriceLists Where PriceListCode = 'DCSERVICE_22D')
begin
	INSERT INTO COMM_PriceLists (PriceListCode,	Name, CurrencyID,	BrandID,	CompanyID,	CreatedOnUtc,	CreatedBy,	ValidityBeginUtc,	ProductCategoryID)
	VALUES ('DCSERVICE_22D',	'DCSERVICE_22D',	@CurrencyId,	@BrandID,	@CompanyID,	GETUTCDATE(),	'system',	GETUTCDATE(), @ProductCategoryId)
end
else
begin
	print 'listino già inserito'
end


--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
--DUPLICAZIONE IN PRICELISTELEMENTS DI ALCUNI PRODOTTI DEL LISTINO ATTUALE DCSERVICE_22C NEL NUOVO DCSERVICE_22D 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
print CHAR(13) + CHAR(13) 
print 'DUPLICAZIONE IN PRICELISTELEMENTS DI ALCUNI PRODOTTI DEL  '
print 'DEL LISTINO ATTUALE DCSERVICE_22C NEL NUOVO DCSERVICE_22D '
print '----------------------------------------------------------'


		declare @CurrentPriceListId INT = NULL 
		select @CurrentPriceListId  = PriceListId FRom COMM_PriceLists Where PriceListCode = 'DCSERVICE_22C'

		declare @NewPriceListId INT = NULL 
		select @NewPriceListId  = PriceListId From COMM_PriceLists Where PriceListCode = 'DCSERVICE_22D'


		declare @MaxIterator INT = 0
		declare @Iterator INT  = 0

		CREATE TABLE #TblCurrentPriceListElements( Iterator INT IDENTITY(1, 1), 
			[Price] [decimal](18, 2) NOT NULL,
			[MaxDurationPeriods] [int] NULL,
			[DurationPeriods] [int] NOT NULL,
			[PeriodTypeID] [int] NOT NULL,
			[PricingTypeID] [int] NOT NULL,
			[ProductID] [int] NOT NULL,
			[StatusID] [int] NOT NULL,
			[PriceListID] [int] NOT NULL,
			[CreatedOnUtc] [datetime] NULL,
			[CreatedBy] [varchar](64) NULL,
			[ModifyOnUtc] [datetime] NULL,
			[ModifiedBy] [varchar](64) NULL,
			[ModifierCallback] [varchar](256) NULL,
			[ValidityBeginUtc] [datetime] NULL,
			[ValidityEndUtc] [datetime] NULL,
			[ProductCode] [varchar](50) NULL,
		)

		INSERT INTO #TblCurrentPriceListElements( 
			[Price]
			,[MaxDurationPeriods]
			,[DurationPeriods]
			,[PeriodTypeID]
			,[PricingTypeID]
			,[ProductID]
			,[StatusID]
			,[PriceListID]
			,[CreatedOnUtc]
			,[CreatedBy]
			,[ModifyOnUtc]
			,[ModifiedBy]
			,[ModifierCallback]
			,[ValidityBeginUtc]
			,[ValidityEndUtc]
			,[ProductCode]
		)
		SELECT 	ple.[Price],ple.[MaxDurationPeriods],ple.[DurationPeriods],ple.[PeriodTypeID],ple.[PricingTypeID],ple.[ProductID],ple.[StatusID],@NewPriceListID,ple.[CreatedOnUtc],ple.[CreatedBy] /*GETUTCDATE() [CreatedOnUtc],'system' [CreatedBy] (bug fix con script 014)*/
			   ,ple.[ModifyOnUtc],ple.[ModifiedBy],ple.[ModifierCallback],ple.[ValidityBeginUtc],ple.[ValidityEndUtc], p.[ProductCode]
		  FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] ple
		  JOIN [ArubaCommSys].[dbo].[COMM_Products] p on p.ProductId = ple.ProductId
		 WHERE ple.PriceListId = @CurrentPriceListId
		   AND (ValidityEndUtc is null or ValidityEndUtc > GETUTCDATE())
		   AND PricingTypeID in (1,2)
/*housing*/AND(p.ProductCode in ('HOUSING22C','HO2_22C','HO3_22C','BF2bis_H','BF4_H','BF3bis_H','BF5_H','BC10bis_H','BC11_H','BC12_H','BC13_H','BC14_H') --housing
/*srv ded*/ OR p.ProductCode in ('TS1', --prodotto che identifica tutti i server dedicati ed è sempre da duplicare per permettere l'esecuzione dell'ordine
								 'BF20','BC23','BF21','BC24','BF22','FW7_22C','FW2_22B','FW3_22B','FW4_22B','FW5_22B','OS1_22B','OS5_22B','OS51_22C','OS2_22B','OS21_22C','OS6_22C','OS3','OSW1_19A','OSW2_19A','OSW3_19A','OSW4_19A','OSW5_19A','OSW6_19A','OSW8','OSW9','DB0_19A','DB1_19A','DB4_19A' --server dedicati
								 ,'DB7_19A','DB10_22B','DB2_19A','DB5_19A','DB8_19A','DB11_22B','DB3_19A','DB6_19A','DB9_19A','DB12_22B','OSL1','OSL2','OSL3','OSL4','PSKN1','PSKN2','PSKN3','PSKNA5','PSKNA6','PSKNA1','PSKNA2','PSKNA3','PSKNA4','CLDBK-SD-50','CLDBK-SD-100'
								 ,'CLDBK-SD-250','CLDBK-SD-500','CLDBK-SD-1000','CLDBK-SD-2500','CLDBK-SD-5000','CLDBK-SD-10000','CLDBK-SD-15000','CLDBK-SD-20000','CLDBK-SD-25000','CLDBK-SD-30000','CLDBK-SD-40000','CLDBK-SD-50000'
								 ,'BC20','BC21','BC22' --bande di connessione per i server Ready/Offerte
								 /*,'RCI1','RCI2'*/--servizi aggiuntivi per upgrade (ricordarsi di aggiungerli anche nella collegamento articoli di technorail per ogni nuovo server) *(bug fix con script 013 e technorail 005)
								 ))

		print 'caricamento tabella temp #TblCurrentPriceListElements'

		SELECT @MaxIterator = MAX(Iterator), @Iterator = 1
		FROM   #TblCurrentPriceListElements

		--select @MaxIterator, @Iterator 
		declare @InsPLECounter int = 0
		WHILE @Iterator <= @MaxIterator 
		   BEGIN 

				declare @ProductId int = NULL
				declare @PricingTypeId int = NULL
				declare @ProductCode nvarchar(50) = NULL
				select @ProductId = ProductId, @ProductCode = ProductCode, @PricingTypeId = PricingTypeId from #TblCurrentPriceListElements where Iterator = @Iterator

				if not exists (select 1 from COMM_PriceListElements Where PriceListId = @NewPriceListId and ProductId=@ProductId and PricingTypeID=@PricingTypeID) 
				begin	
					INSERT INTO [dbo].[COMM_PriceListElements]
					   ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
					 SELECT [Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc]
					   FROM #TblCurrentPriceListElements where Iterator = @Iterator
					print 'inserito prodotto: ' + CAST(@ProductId AS NVARCHAR(30))
					SET @InsPLECounter = @InsPLECounter + 1
				end
				else
				begin	
					print 'prodotto ' + CAST(@ProductId AS NVARCHAR(30)) + '/' + @ProductCode + ' già presente nel nuovo listino'
				end

				SET @Iterator = @Iterator + 1;
		   END
		   
		   print 'prodotti inseriti: ' + CAST(@InsPLECounter AS NVARCHAR(30))

		DROP TABLE #TblCurrentPriceListElements
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------



--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
--DUPLICAZIONE SCONTI DEL LISTINO ATTUALE 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
print CHAR(13) + CHAR(13) 
print 'DUPLICAZIONE SCONTI DEL LISTINO ATTUALE'
print '---------------------------------------'


		declare @MaxIterator2 INT = 0
		declare @Iterator2 INT  = 0

		CREATE TABLE #TblCurrentDiscounts( Iterator INT IDENTITY(1, 1), 
			[DiscountCode] [varchar](50) NOT NULL,
			[DiscountDescription] [varchar](250) NULL,
			[BrandID] [int] NOT NULL,
			[PriceListID] [int] NOT NULL,
			[ProductID] [int] NULL,
			[CategoryID] [int] NULL,
			[PricingTypeID] [int] NULL,
			[ProvisioningParameterName] [nvarchar](50) NULL,
			[ProvisioningParameterValueExpression] [nvarchar](50) NULL,
			[Context] [nvarchar](50) NULL,
			[FromQuantity] [int] NULL,
			[ToQuantity] [int] NULL,
			[FromDuration] [int] NULL,
			[ToDuration] [int] NULL,
			[Discount] [decimal](18, 2) NULL,
			[DiscountRate] [decimal](18, 2) NULL,
			[BehaviourType] [int] NOT NULL,
			[ProductIdDiscount] [int] NULL,
			[ApplyDuration] [int] NULL,
			[ApplyQuantity] [int] NULL,
			[OrderIndex] [int] NULL,
			[ValidityBeginUtc] [datetime] NOT NULL,
			[ValidityEndUtc] [datetime] NULL,
			[AddDuration] [int] NULL,
			[ApplyToOrder] [bit] NOT NULL,
			[RecurringApplicabilityDuration] [int] NULL
		)

		INSERT INTO #TblCurrentDiscounts( 
			  [DiscountCode]
			  ,[DiscountDescription]
			  ,[BrandID]
			  ,[PriceListID]
			  ,[ProductID]
			  ,[CategoryID]
			  ,[PricingTypeID]
			  ,[ProvisioningParameterName]
			  ,[ProvisioningParameterValueExpression]
			  ,[Context]
			  ,[FromQuantity]
			  ,[ToQuantity]
			  ,[FromDuration]
			  ,[ToDuration]
			  ,[Discount]
			  ,[DiscountRate]
			  ,[BehaviourType]
			  ,[ProductIdDiscount]
			  ,[ApplyDuration]
			  ,[ApplyQuantity]
			  ,[OrderIndex]
			  ,[ValidityBeginUtc]
			  ,[ValidityEndUtc]
			  ,[AddDuration]
			  ,[ApplyToOrder]
			  ,[RecurringApplicabilityDuration]
		)
		SELECT 	CASE WHEN CHARINDEX('22B-FIRST', [DiscountCode]) > 0 THEN Replace([DiscountCode], '22B-FIRST', '22C-FIRST') ELSE Replace([DiscountCode], '22B-RENEW', '22C-RENEW') END
				,[DiscountDescription],[BrandID],[PriceListID],d.[ProductID],[CategoryID],[PricingTypeID],[ProvisioningParameterName],[ProvisioningParameterValueExpression],[Context],[FromQuantity],[ToQuantity],[FromDuration],[ToDuration],[Discount],[DiscountRate]
				,[BehaviourType],[ProductIdDiscount],[ApplyDuration],[ApplyQuantity],[OrderIndex],[ValidityBeginUtc],[ValidityEndUtc],[AddDuration],[ApplyToOrder],[RecurringApplicabilityDuration]
		  FROM [ArubaCommSys].[dbo].[COMM_Discounts] d
		  JOIN [ArubaCommSys].[dbo].[COMM_Products] p on p.productid = d.ProductID
		  WHERE PriceListId = @CurrentPriceListId
/*housing*/AND(p.ProductCode in ('HOUSING22C','HO2_22C','HO3_22C','BF2bis_H','BF4_H','BF3bis_H','BF5_H','BC10bis_H','BC11_H','BC12_H','BC13_H','BC14_H') --housing
/*srv ded*/ OR p.ProductCode in ('TS1', --prodotto che identifica tutti i server dedicati ed è sempre da duplicare per permettere l'esecuzione dell'ordine
								 'BF20','BC23','BF21','BC24','BF22','FW7_22C','FW2_22B','FW3_22B','FW4_22B','FW5_22B','OS1_22B','OS5_22B','OS51_22C','OS2_22B','OS21_22C','OS6_22C','OS3','OSW1_19A','OSW2_19A','OSW3_19A','OSW4_19A','OSW5_19A','OSW6_19A','OSW8','OSW9','DB0_19A','DB1_19A','DB4_19A' --server dedicati
								 ,'DB7_19A','DB10_22B','DB2_19A','DB5_19A','DB8_19A','DB11_22B','DB3_19A','DB6_19A','DB9_19A','DB12_22B','OSL1','OSL2','OSL3','OSL4','PSKN1','PSKN2','PSKN3','PSKNA5','PSKNA6','PSKNA1','PSKNA2','PSKNA3','PSKNA4','CLDBK-SD-50','CLDBK-SD-100'
								 ,'CLDBK-SD-250','CLDBK-SD-500','CLDBK-SD-1000','CLDBK-SD-2500','CLDBK-SD-5000','CLDBK-SD-10000','CLDBK-SD-15000','CLDBK-SD-20000','CLDBK-SD-25000','CLDBK-SD-30000','CLDBK-SD-40000','CLDBK-SD-50000'
								 ,'BC20','BC21','BC22' --bande di connessione per i server Ready/Offerte
								 /*,'RCI1','RCI2'*/--servizi aggiuntivi per upgrade (ricordarsi di aggiungerli anche nella collegamento articoli di technorail per ogni nuovo server) *(bug fix con script 013 e technorail 005)
								 ))
		print 'caricamento tabella temp #TblCurrentDiscounts'

		SELECT @MaxIterator2 = MAX(Iterator), @Iterator2 = 1
		FROM   #TblCurrentDiscounts

		--select @MaxIterator, @Iterator 

		declare @InsDiscountsCounter int = 0
		declare @InsDiscountCode nvarchar(200) = NULL

		WHILE @Iterator2 <= @MaxIterator2 
		   BEGIN 

				SET @ProductId = NULL
				SET @PricingTypeId = NULL
				SET @InsDiscountCode = NULL
				select @ProductId = ProductId, @PricingTypeId = PricingTypeId, @InsDiscountCode = DiscountCode from #TblCurrentDiscounts where Iterator = @Iterator2

				if not exists (select 1 from COMM_Discounts Where PriceListId = @NewPriceListId and ProductId=@ProductId and PricingTypeID=@PricingTypeID) 
				begin	
					INSERT INTO [dbo].[COMM_Discounts]
							([DiscountCode],[DiscountDescription],[BrandID],[PriceListID],[ProductID],[CategoryID],[PricingTypeID],[ProvisioningParameterName],[ProvisioningParameterValueExpression],[Context],[FromQuantity],[ToQuantity],[FromDuration],[ToDuration],[Discount],[DiscountRate]
							,[BehaviourType],[ProductIdDiscount],[ApplyDuration],[ApplyQuantity],[OrderIndex],[ValidityBeginUtc],[ValidityEndUtc],[AddDuration],[ApplyToOrder],[RecurringApplicabilityDuration])
					 SELECT 
							[DiscountCode],[DiscountDescription],[BrandID],@NewPriceListId,[ProductID],[CategoryID],[PricingTypeID],[ProvisioningParameterName],[ProvisioningParameterValueExpression],[Context],[FromQuantity],[ToQuantity],[FromDuration],[ToDuration],[Discount],[DiscountRate]
							,[BehaviourType],[ProductIdDiscount],[ApplyDuration],[ApplyQuantity],[OrderIndex],[ValidityBeginUtc],[ValidityEndUtc],[AddDuration],[ApplyToOrder],[RecurringApplicabilityDuration]
					   FROM #TblCurrentDiscounts where Iterator = @Iterator2
					print 'inserito sconto sul prodotto: ' + CAST(@ProductId AS NVARCHAR(30)) + ' - codice sconto: ' + @InsDiscountCode
					SET @InsDiscountsCounter = @InsDiscountsCounter + 1;
				end
				else
				begin	
					print 'sconto sul prodotto ' + CAST(@ProductId AS NVARCHAR(30)) + ' già presente nel nuovo listino'
				end

				SET @Iterator2 = @Iterator2 + 1;
		   END

		   print 'sconti inseriti: ' + CAST(@InsDiscountsCounter AS NVARCHAR(30))

		DROP TABLE #TblCurrentDiscounts
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
--DUPLICAZIONE DELLE REGOLE DI MODIFICA DEL PREZZI DEL LISTINO ATTUALE 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
print CHAR(13) + CHAR(13) 
print 'DUPLICAZIONE DELLE REGOLE DI MODIFICA DEL PREZZI DEL LISTINO ATTUALE'
print '--------------------------------------------------------------------'

		declare @MaxIterator3 INT = 0
		declare @Iterator3 INT = 0

		CREATE TABLE #TblCurrentPriceModifierRules( Iterator INT IDENTITY(1, 1), 
			[BrandID] [int] NOT NULL,
			[CustomerID] [int] NULL,
			[PriceListID] [int] NULL,
			[ProductID] [int] NULL,
			[CategoryID] [int] NULL,
			[ParentProductID] [int] NULL,
			[ParentCategoryID] [int] NULL,
			[ProvisioningParameterName] [nvarchar](50) NULL,
			[ProvisioningParameterValueExpression] [nvarchar](50) NULL,
			[PricingTypeID] [int] NULL,
			[DiscountRate] [decimal](18, 2) NULL,
			[Price] [decimal](18, 2) NULL,
			[CustomModifier] [nvarchar](256) NULL,
			[FromQuantity] [int] NULL
		)

		INSERT INTO #TblCurrentPriceModifierRules( 
			[BrandID]
			,[CustomerID]
			,[PriceListID]
			,[ProductID]
			,[CategoryID]
			,[ParentProductID]
			,[ParentCategoryID]
			,[ProvisioningParameterName]
			,[ProvisioningParameterValueExpression]
			,[PricingTypeID]
			,[DiscountRate]
			,[Price]
			,[CustomModifier]
			,[FromQuantity]
		)
		SELECT 	
			pmr.[BrandID],[CustomerID],pmr.[PriceListID],pmr.[ProductID],[CategoryID],[ParentProductID],[ParentCategoryID],[ProvisioningParameterName],[ProvisioningParameterValueExpression],pmr.[PricingTypeID],[DiscountRate],[Price],[CustomModifier],[FromQuantity]
		  FROM [ArubaCommSys].[dbo].[COMM_PriceModifierRules] pmr
		  JOIN comm_products p on p.productid = pmr.ProductID
		  JOIN comm_pricelists pl on pl.PriceListID = pmr.PriceListID
		  JOIN COMM_PricingTypes pt on pt.PricingTypeID = pmr.PricingTypeID
		 WHERE pmr.PriceListId = @CurrentPriceListId
/*housing*/AND(p.ProductCode in ('HOUSING22C','HO2_22C','HO3_22C','BF2bis_H','BF4_H','BF3bis_H','BF5_H','BC10bis_H','BC11_H','BC12_H','BC13_H','BC14_H') --housing
/*srv ded*/ OR p.ProductCode in ('TS1', --prodotto che identifica tutti i server dedicati ed è sempre da duplicare per permettere l'esecuzione dell'ordine
								 'BF20','BC23','BF21','BC24','BF22','FW7_22C','FW2_22B','FW3_22B','FW4_22B','FW5_22B','OS1_22B','OS5_22B','OS51_22C','OS2_22B','OS21_22C','OS6_22C','OS3','OSW1_19A','OSW2_19A','OSW3_19A','OSW4_19A','OSW5_19A','OSW6_19A','OSW8','OSW9','DB0_19A','DB1_19A','DB4_19A' --server dedicati
								 ,'DB7_19A','DB10_22B','DB2_19A','DB5_19A','DB8_19A','DB11_22B','DB3_19A','DB6_19A','DB9_19A','DB12_22B','OSL1','OSL2','OSL3','OSL4','PSKN1','PSKN2','PSKN3','PSKNA5','PSKNA6','PSKNA1','PSKNA2','PSKNA3','PSKNA4','CLDBK-SD-50','CLDBK-SD-100'
								 ,'CLDBK-SD-250','CLDBK-SD-500','CLDBK-SD-1000','CLDBK-SD-2500','CLDBK-SD-5000','CLDBK-SD-10000','CLDBK-SD-15000','CLDBK-SD-20000','CLDBK-SD-25000','CLDBK-SD-30000','CLDBK-SD-40000','CLDBK-SD-50000'
								 ,'BC20','BC21','BC22' --bande di connessione per i server Ready/Offerte
								 /*,'RCI1','RCI2'*/--servizi aggiuntivi per upgrade (ricordarsi di aggiungerli anche nella collegamento articoli di technorail per ogni nuovo server) *(bug fix con script 013 e technorail 005)
								 ))
		 
		print 'caricamento tabella temp #TblCurrentPriceModifierRules'

		SELECT @MaxIterator3 = MAX(Iterator), @Iterator3 = 1
		FROM   #TblCurrentPriceModifierRules

		--select @MaxIterator, @Iterator 

		declare @InsPMRCounter int = 0
		WHILE @Iterator3 <= @MaxIterator3 
		   BEGIN 

				declare @ParentProductId int

				SET @ProductId = NULL
				SET @PricingTypeId = NULL
				SET @ParentProductId = NULL
				select @ProductId = ProductId, @PricingTypeId = PricingTypeId, @ParentProductId = ParentProductID from #TblCurrentPriceModifierRules where Iterator = @Iterator3

				if not exists (select 1 from COMM_PriceModifierRules Where PriceListId = @NewPriceListId and ProductId=@ProductId and PricingTypeID=@PricingTypeID and (@ParentProductId = ParentProductID or ParentProductID is NULL)) 
				begin	
					INSERT INTO [dbo].[COMM_PriceModifierRules]
					   ([BrandID],[CustomerID],[PriceListID],[ProductID],[CategoryID],[ParentProductID],[ParentCategoryID],[ProvisioningParameterName],[ProvisioningParameterValueExpression],[PricingTypeID],[DiscountRate],[Price],[CustomModifier],[FromQuantity])
					 SELECT [BrandID],[CustomerID],@NewPriceListId,[ProductID],[CategoryID],[ParentProductID],[ParentCategoryID],[ProvisioningParameterName],[ProvisioningParameterValueExpression],[PricingTypeID],[DiscountRate],[Price],[CustomModifier],[FromQuantity]
					   FROM #TblCurrentPriceModifierRules where Iterator = @Iterator3
					print 'inserita regola sul prodotto: ' + CAST(@ProductId AS NVARCHAR(30)) --+ ' - ParentProductId: ' + CAST(@ParentProductId AS NVARCHAR(30))
					SET @InsPMRCounter = @InsPMRCounter + 1;
				end
				else
				begin	
					print 'regola per il prodotto ' + CAST(@ProductId AS NVARCHAR(30)) + ' già presente nel nuovo listino ' + CAST(@NewPriceListId AS NVARCHAR(30))
				end

				SET @Iterator3 = @Iterator3 + 1;
		   END

		   print 'regole modifica prezzi inserite: ' + CAST(@InsPMRCounter AS NVARCHAR(30))

		DROP TABLE #TblCurrentPriceModifierRules
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------


--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
--INSERIMENTO NUOVA CATEGORIA SERVER 'ADVANCED'
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
print CHAR(13) + CHAR(13) 
print 'INSERIMENTO NUOVA CATEGORIA SERVER ''ADVANCED'''
print '-----------------------------------------------'

declare @ProductCategoryIdServer int
select @ProductCategoryIdServer = ProductCategoryId from COMM_productCategories where productCategoryCode = 'SERVER'

if not exists(select 1 from COMM_ProductCategories where ProductCategoryCode = 'ADVANCED')
begin

	INSERT INTO [dbo].[COMM_ProductCategories]
           ([ProductCategoryCode],[Name],[ParentCategoryID],[SellerSubjectID])
		 VALUES
		   ('ADVANCED','Server Advanced',@ProductCategoryIdServer,@CompanyId)
end



print CHAR(13) + CHAR(13) 
print 'INSERIMENTO CATEGORIE DI PRODOTTI COME ADDON DELLA NUOVA FAMIGLIA ''ADVANCED'''
print '------------------------------------------------------------------------------'


declare @StorageCategoryId int
select @StorageCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'ADVANCED'

INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID]
           ,[ProductBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[ProductCategoryAID]
           ,[ProductCategoryBID]
           ,[MinQuantity]
           ,[MaxQuantity]
           ,[ApplicabilityVerifier]
           ,[Locked])
select [ProductAID]
        ,[ProductBID]
        ,[CatalogRuleTypeID]
        ,[BrandID]
        ,[ProductCategoryAID]
        ,@StorageCategoryId [ProductCategoryBID]
        ,[MinQuantity]
        ,[MaxQuantity]
        ,[ApplicabilityVerifier]
        ,[Locked] 
  from COMM_CatalogRules 
  inner join COMM_ProductCategories on COMM_ProductCategories.ProductCategoryID = COMM_CatalogRules.ProductCategoryAID
 where ProductCategoryBID = (select ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'STANDARD')
   and not exists (select 1 from COMM_CatalogRules a where a.ProductCategoryBId = @StorageCategoryId and a.ProductCategoryAId = COMM_CatalogRules.ProductCategoryAId)
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

--Rollback