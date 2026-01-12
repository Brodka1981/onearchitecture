use ArubaCommSys

--Begin Transaction 
print '---------------------------------------------------------------------------'
print 'INSERIMENTO NUOVO LISTINO DCSERVICE_22C DEL CATALOGO DEI SERVER DEDICATI   '
print '---------------------------------------------------------------------------'

declare @CurrencyId int = NULL
declare @BrandId int = NULL
declare @CompanyId int = NULL
declare @ProductCategoryId int =  NULL 

select @CurrencyId = CurrencyId from [COMM_Currencies] where [CurrencyCode]='EUR'
select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'
select @CompanyId = SubjectId from [CUST_Subjects] where [SubjectCode]='ARUBA'
select @ProductCategoryId = ProductCategoryId from [COMM_ProductCategories] where [ProductCategoryCode]='DED-SRV'

if not exists (select 1 from COMM_PriceLists Where PriceListCode = 'DCSERVICE_22C')
begin
	INSERT INTO COMM_PriceLists (PriceListCode,	Name, CurrencyID,	BrandID,	CompanyID,	CreatedOnUtc,	CreatedBy,	ValidityBeginUtc,	ProductCategoryID)
	VALUES ('DCSERVICE_22C',	'DCSERVICE_22C',	@CurrencyId,	@BrandID,	@CompanyID,	GETUTCDATE(),	'system',	GETUTCDATE(), @ProductCategoryId)
end
else
begin
	print 'listino già inserito'
end


--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
--DUPLICAZIONE IN PRICELISTELEMENTS DEL LISTINO ATTUALE DCSERVICE_22B NEL NUOVO DCSERVICE_22C 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
print CHAR(13) + CHAR(13) + 'DUPLICAZIONE IN PRICELISTELEMENTS DEL LISTINO ATTUALE DCSERVICE_22B NEL NUOVO DCSERVICE_22C'
print '--------------------------------------------------------------------------------------------'


		declare @CurrentPriceListId INT = NULL 
		select @CurrentPriceListId  = PriceListId FRom COMM_PriceLists Where PriceListCode = 'DCSERVICE_22B'

		declare @NewPriceListId INT = NULL 
		select @NewPriceListId  = PriceListId From COMM_PriceLists Where PriceListCode = 'DCSERVICE_22C'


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
			[ValidityEndUtc] [datetime] NULL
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
		)
		SELECT 	ple.[Price],ple.[MaxDurationPeriods],ple.[DurationPeriods],ple.[PeriodTypeID],ple.[PricingTypeID],ple.[ProductID],ple.[StatusID],@NewPriceListID,ple.[CreatedOnUtc],ple.[CreatedBy],ple.[ModifyOnUtc]
			   ,ple.[ModifiedBy],ple.[ModifierCallback],ple.[ValidityBeginUtc],ple.[ValidityEndUtc] 
		  FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] ple
		  JOIN [ArubaCommSys].[dbo].[COMM_Products] p on p.ProductId = ple.ProductId
		 WHERE ple.PriceListId = @CurrentPriceListId
		   AND p.ProductCode not in ('HOUSING','HO2','HO3','HO2_15A','HO3_15A','HO2_19A','HO3_19A')
		print 'caricamento tabella temp #TblCurrentPriceListElements'

		SELECT @MaxIterator = MAX(Iterator), @Iterator = 1
		FROM   #TblCurrentPriceListElements

		--select @MaxIterator, @Iterator 
		declare @InsPLECounter int = 0
		WHILE @Iterator <= @MaxIterator 
		   BEGIN 

				declare @ProductId int = NULL
				declare @PricingTypeId int = NULL
				select @ProductId = ProductId, @PricingTypeId = PricingTypeId from #TblCurrentPriceListElements where Iterator = @Iterator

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
					print 'prodotto ' + CAST(@ProductId AS NVARCHAR(30)) + ' già presente nel nuovo listino'
				end

				SET @Iterator = @Iterator + 1;
		   END
		   
		   print 'prodotti inseriti: ' + CAST(@InsPLECounter AS NVARCHAR(30))

		DROP TABLE #TblCurrentPriceListElements
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------



--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
--DUPLICAZIONE SCONTI DEL LISTINO ATTUALE 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
print CHAR(13) + CHAR(13) + 'DUPLICAZIONE SCONTI DEL LISTINO ATTUALE'
print '--------------------------------------------------------------------------------------------'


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
				,[DiscountDescription],[BrandID],[PriceListID],[ProductID],[CategoryID],[PricingTypeID],[ProvisioningParameterName],[ProvisioningParameterValueExpression],[Context],[FromQuantity],[ToQuantity],[FromDuration],[ToDuration],[Discount],[DiscountRate]
				,[BehaviourType],[ProductIdDiscount],[ApplyDuration],[ApplyQuantity],[OrderIndex],[ValidityBeginUtc],[ValidityEndUtc],[AddDuration],[ApplyToOrder],[RecurringApplicabilityDuration]
		  FROM [ArubaCommSys].[dbo].[COMM_Discounts]
		  WHERE PriceListId = @CurrentPriceListId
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
print CHAR(13) + CHAR(13) + 'DUPLICAZIONE DELLE REGOLE DI MODIFICA DEL PREZZI DEL LISTINO ATTUALE'
print '--------------------------------------------------------------------------------------------'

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
			[BrandID],[CustomerID],[PriceListID],[ProductID],[CategoryID],[ParentProductID],[ParentCategoryID],[ProvisioningParameterName],[ProvisioningParameterValueExpression],[PricingTypeID],[DiscountRate],[Price],[CustomModifier],[FromQuantity]
		  FROM [ArubaCommSys].[dbo].[COMM_PriceModifierRules]
		 WHERE PriceListId = @CurrentPriceListId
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

--Rollback