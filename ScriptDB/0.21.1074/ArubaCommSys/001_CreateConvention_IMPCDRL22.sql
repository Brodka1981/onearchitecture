USE [ArubaCommSys]
GO

-- DECLARE PARAMETER
DECLARE @CurrencyCode VARCHAR(4) = 'EUR',
        @ProductCategoryName VARCHAR(10) = 'SPID',
        @ConventionType VARCHAR(10) = 'Import',
        @BrandCode VARCHAR(10) = 'Aruba',
        @NameConv VARCHAR(20) = 'IMPCDRL22',
        @NameConvPriceList VARCHAR(50) = 'SPID-IMPCDRL22',
        @DescConv VARCHAR(50) = 'SPID: Importazione IMPCDRL22',
        @CurrencyID INT = 0,
        @BrandId INT = 0,
        @NewConventionID INT = 0,
        @NewPriceListID INT = 0,
        @CompanyID INT = 0,
        @ProductCategoryID INT = 0,        
        @ConventionTypeID INT = 0,
        @CorrelationID INT = 0,
        @ExpiresOnUtc DATETIME = '2099-12-31 00:00:00.000',
        @NowOnUtc DATE = DATEADD(DAY,-1,GETUTCDATE());

-- GET Company ID
SELECT @CompanyID = [SubjectId]
    FROM [ArubaCommSys].[dbo].[CUST_Subjects]
    WHERE SubjectCode = @BrandCode

-- GET ProductCategory SPID
SELECT @ProductCategoryID = [ProductCategoryID]
    FROM [COMM_ProductCategories]
    WHERE ProductCategoryCode = @ProductCategoryName

-- GET BrandId Aruba
SELECT @BrandId = [BrandId]
    FROM [COMM_Brands]
    WHERE [BrandCode] = @BrandCode

-- GET CURRENCYID EUR
SELECT @CurrencyID =  [CurrencyID]
    FROM [COMM_Currencies]
    WHERE [CurrencyCode] = @CurrencyCode

-- GET TYPE IMPORT CONVENTION
SELECT @ConventionTypeID = [ConventionTypeID]
    FROM [COMM_ConventionTypes]
    WHERE Description = @ConventionType

-- CHECK EXISTS CONV
SELECT @NewConventionID = ConventionID
    FROM [COMM_Conventions]
    WHERE [ConventionCode] = @NameConv

BEGIN TRANSACTION

BEGIN TRY

        IF ( @NewConventionID IS NULL OR @NewConventionID <= 0)
        BEGIN
            INSERT INTO [COMM_Conventions] (
                 [ConventionCode]
                ,[Description]
                ,[ActivatedOnUtc]
                ,[ExpiresOnUtc]
                ,[ConventionTypeID]
                )
            VALUES (
              @NameConv
            , @DescConv 
            , @NowOnUtc
            , @ExpiresOnUtc
            , @ConventionTypeID
            )

			PRINT 'INSERTED CONVENTION'

            -- GET NEW ID
            SELECT @NewConventionID = ConventionID
              FROM [COMM_Conventions]
             WHERE [ConventionCode] = @NameConv
        END
        ELSE
        BEGIN

            UPDATE [COMM_Conventions] SET
              [ConventionCode] = @NameConv
            , [Description] = @DescConv 
            , [ActivatedOnUtc] = @NowOnUtc
            , [ExpiresOnUtc] =  @ExpiresOnUtc
            , [ConventionTypeID] = @ConventionTypeID
            WHERE ConventionID = @NewConventionID

			PRINT 'UPDATED CONVENTION'

        END

        -- CHECK IF ALREADY EXIST PRICELIST
        SELECT @NewPriceListID = PriceListID
          FROM [COMM_PriceLists]
         WHERE [PriceListCode] = @NameConvPriceList

        IF ( @NewPriceListID IS NULL OR @NewPriceListID <= 0)
        BEGIN
            INSERT INTO [COMM_PriceLists]
                (
                  [PriceListCode]
                , [Name]
                , [CurrencyID]
                , [BrandID]
                , [CompanyID]
                , [CreatedOnUtc]
                , [CreatedBy]
                , [ModifyOnUtc]
                , [ModifiedBy]
                , [ValidityBeginUtc]
                , [ProductCategoryID]
                )
            VALUES
                (
                  @NameConvPriceList
                , @DescConv
                , @CurrencyID
                , @BrandID
                , @CompanyID
                , @NowOnUtc
                , @ConventionType
                , NULL
                , NULL
                , @NowOnUtc
                , @ProductCategoryID
            )

               -- GET NEW ID
            SELECT @NewPriceListID = PriceListID
              FROM [COMM_PriceLists]
             WHERE [PriceListCode] = @NameConvPriceList

			PRINT 'INSERTED PriceLists'
        END
        ELSE
        BEGIN
            UPDATE  [COMM_PriceLists]
                SET
                  [PriceListCode] = @NameConvPriceList
                , [Name] = @DescConv
                , [CurrencyID] = @CurrencyID
                , [BrandID] = @BrandID
                , [CompanyID] = @CompanyID
                , [CreatedOnUtc] = @NowOnUtc
                , [CreatedBy] = @ConventionType
                , [ModifyOnUtc] = NULL 
                , [ModifiedBy] = NULL
                , [ValidityBeginUtc] = @NowOnUtc
                , [ProductCategoryID] = @ProductCategoryID
                WHERE PriceListID = @NewPriceListID

				PRINT 'UPDATED PriceLists'
        END

  SELECT @NewConventionID NewConventionID , @NewPriceListID NewPriceListID
            
        -- relation from list and convention
          SELECT @CorrelationID = ConventionPriceListID
              FROM [COMM_ConventionPriceList] 
             WHERE [ConventionID] = @NewConventionID
               AND [PriceListID] = @NewPriceListID 

         IF ( @CorrelationID IS NULL OR @CorrelationID <= 0)
        BEGIN
            INSERT INTO [COMM_ConventionPriceList] (ConventionID , PriceListID)
                 VALUES (@NewConventionID, @NewPriceListID )

            -- GET CorrelationID
            SELECT @CorrelationID = ConventionPriceListID
              FROM [COMM_ConventionPriceList] 
             WHERE [ConventionID] = @NewConventionID
               AND [PriceListID] = @NewPriceListID

			PRINT 'INSERTED ConventionPriceList'
        END
		ELSE
		BEGIN
			PRINT 'EXISTS ConventionPriceList'
		END
       
	   SELECT
	     @ProductCategoryName ProductCategoryName ,
		 @ConventionType      ConventionType,
		 @BrandCode           BrandCode ,
		 @NameConv            NameConv ,
		 @NameConvPriceList   NameConvPriceList ,
         @CorrelationID       CorrelationID,
		 @DescConv            DescConv ,
		 @CurrencyID          CurrencyID ,
		 @BrandId             BrandId ,
		 @NewConventionID     NewConventionID,
		 @NewPriceListID      NewPriceListID,
		 @CompanyID           CompanyID,
		 @ProductCategoryID   ProductCategoryID ,      
		 @ConventionTypeID    ConventionTypeID,
		 @ExpiresOnUtc        ExpiresOnUtc,
		 @NowOnUtc            NowOnUtc 

    COMMIT TRANSACTION
    PRINT 'OK - COMMITTED'
END TRY
BEGIN CATCH
    PRINT 'ERROR - ROLLBACK'
    PRINT ERROR_MESSAGE()
    ROLLBACK TRANSACTION
END CATCH