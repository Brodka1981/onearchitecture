use ArubaCommSys

--Variables
declare @CompanyId int
declare @VatRateId int
declare @CurrencyId int
declare @BrandId int
declare @PeriodTypeID int
declare @CategoryId int
declare @ProductMasterId int
declare @ProductCode varchar(200)
declare @ProductDes varchar(500)
declare @Price decimal(18,2)
declare @ProductId int

SELECT @CompanyId = SubjectId FROM CUST_Subjects where SubjectCode = 'ARUBA'
SELECT @BrandId = BrandId FROM COMM_Brands where BrandCode = 'ARUBA'
SELECT @CurrencyId = CurrencyID FROM COMM_Currencies where CurrencyCode = 'EUR'
select @PeriodTypeID = PeriodTypeID from COMM_PeriodTypes where Description = 'mese/i'
select @VatRateId = VatRateId from COMM_VatRate where Rate=0.22
select @ProductMasterId  = ProductId from COMM_Products where ProductCode='BK_1'
select @CategoryId = ProductCategoryId from COMM_Products where ProductCode='BK_1'

begin tran

	set @ProductCode = 'BK_10'
	set @ProductDes = 'Bare Metal Backup Pacchetti aggiuntivi da 1000 GB'
	set @Price = 100
	if not exists(select 1 from COMM_Products where ProductCode = @ProductCode)
	begin
	
		INSERT INTO [dbo].[COMM_Products]
			   ([ProductCode]
			   ,[Name]
			   ,[VatRateID]
			   ,[SellerSubjectID]
			   ,[ProductCategoryID]
			   ,[DisplayName])
		 VALUES
			   (@ProductCode
			   ,@ProductDes
			   ,@VatRateId
			   ,@CompanyId
			   ,@CategoryId
			   ,@ProductDes)

		set @ProductId = SCOPE_IDENTITY()

		INSERT INTO [dbo].[COMM_PriceListElements]
			([Price]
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
			,[ValidityEndUtc])     

		SELECT @Price [Price]
				,[MaxDurationPeriods]
				,[DurationPeriods]
				,[PeriodTypeID]
				,[PricingTypeID]
				,@ProductId [ProductID]
				,[StatusID]
				,[PriceListID]
				,GETUTCDATE() [CreatedOnUtc]
				,[CreatedBy]
				,[ModifyOnUtc]
				,[ModifiedBy]
				,[ModifierCallback]
				,[ValidityBeginUtc]
				,[ValidityEndUtc]
			FROM [dbo].[COMM_PriceListElements]
		where ProductID = @ProductMasterId

		INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
				   ([MappingTypeID]
				   ,[ProductID]
				   ,[TechnorailID]
				   ,[IDVarianteArticolo_Technorail])			
		SELECT [MappingTypeID]
			  ,@ProductId [ProductID]
			  ,[TechnorailID]
			  ,[IDVarianteArticolo_Technorail]
		  FROM [dbo].[COMM_ProductTechnorailSingleMappings]
		  where [ProductID] = @ProductMasterId	



	end




commit
go