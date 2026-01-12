USE ArubaCommSys
GO

-- DECLARE VARIABLES
DECLARE @NewConventionCode VARCHAR(25) = 'SPID-UNDERAGETOPERSONAL',
        @DescriptionNewConvention VARCHAR(50) = 'SPID: Conversione da Minorenne a Personale',
        @NewConvTypeDescription VARCHAR(15) = 'Conversion',
        @CodePriceListConsumer VARCHAR(10) = 'SPID-2017',
        @Today DATETIME = GETUTCDATE(),
        @ExpireDateNewConv DATETIME = '2099-12-31 00:00:00.000',
        @IDNewConv INT = 0,
        @IDNewConvType INT = 0,
        @IDPriceListConsumer INT = 0,
        @ConventionPriceListID INT = 0;


-- GET PriceListID 'SPID-2017'
SELECT @IDPriceListConsumer = PriceListID
  FROM [ArubaCommSys].[dbo].[COMM_PriceLists]
 WHERE PriceListCode = @CodePriceListConsumer

-- IF NOT FOUND PriceListID 'SPID-2017'
IF(@IDPriceListConsumer IS NULL)
BEGIN
    PRINT 'PriceListID SPID-2017 NOT FOUNDED'
    RETURN
END
ELSE
BEGIN
    PRINT 'IDPriceListConsumer: ' + CAST(@IDPriceListConsumer AS VARCHAR(20))
END

-- INIT TRANSACTION
BEGIN TRANSACTION

BEGIN TRY

    -- CHECK New Convention Type ALREADY EXISTS
    SELECT @IDNewConvType = ConventionTypeID
      FROM [ArubaCommSys].[dbo].[COMM_ConventionTypes]
     WHERE [Description] = @NewConvTypeDescription

    -- IF NOT EXISTS New Convention Type
    IF(@IDNewConvType IS NULL)
    BEGIN
	
       RAISERROR('COMM_ConventionTypes - Conversion Not Exists' , 0 , 0 )
	   
    END

    PRINT 'IDNewConvType: ' + CAST(@IDNewConvType AS VARCHAR(20))
    

    -- CHECK New Convention ALREADY EXISTS
    SELECT @IDNewConv = ConventionTypeID
      FROM [ArubaCommSys].[dbo].[COMM_Conventions]
     WHERE [ConventionCode] = @NewConventionCode
       AND [ConventionTypeID] = @IDNewConvType

    -- IF NOT EXISTS New Convention
    IF(@IDNewConv IS NULL)
    BEGIN

        PRINT 'INSERT INTO COMM_Conventions ''' + @NewConventionCode + ''''
        INSERT INTO [ArubaCommSys].[dbo].[COMM_Conventions] (  
             [ConventionCode]
            ,[Description]
            ,[ActivatedOnUtc]
            ,[ExpiresOnUtc]
            ,[ConventionTypeID]  
        ) VALUES (
             @NewConventionCode
            ,@DescriptionNewConvention
            ,@Today
            ,@ExpireDateNewConv
            ,@IDNewConvType
            )

        -- GET ID New Convention Type
        SELECT @IDNewConv = ConventionID
          FROM [ArubaCommSys].[dbo].[COMM_Conventions]
         WHERE [ConventionCode] = @NewConventionCode
           AND [ConventionTypeID] = @IDNewConvType
    END

    PRINT 'IDNewConv: ' + CAST(@IDNewConv AS VARCHAR(20))

    -- VERIFY LINK ConventionPrice With PriceList
    SELECT @ConventionPriceListID = ConventionPriceListID
      FROM [ArubaCommSys].[dbo].[COMM_ConventionPriceList]
     WHERE [PriceListID] = @IDPriceListConsumer
       AND [ConventionID] = @IDNewConv

    -- IF NOT EXISTS New Convention
    IF(@ConventionPriceListID IS NULL)
    BEGIN

        PRINT 'INSERT COMM_ConventionPriceList ''' + @NewConventionCode + ''''
        INSERT INTO [ArubaCommSys].[dbo].[COMM_ConventionPriceList] (  
             [PriceListID]
            ,[ConventionID]
        ) VALUES (
             @IDPriceListConsumer
            ,@IDNewConv
            )

        -- GET ID New Convention Type
        SELECT @ConventionPriceListID = ConventionPriceListID
          FROM [ArubaCommSys].[dbo].[COMM_ConventionPriceList]
         WHERE [PriceListID] = @IDPriceListConsumer
           AND [ConventionID] = @IDNewConv
    END

    PRINT 'ConventionPriceListID:' + CAST(@ConventionPriceListID AS VARCHAR(20))

    -- COMMIT
    IF(@@TRANCOUNT > 0)
    BEGIN
       
        PRINT 'COMMIT'
        COMMIT TRANSACTION

    END
   

END TRY
BEGIN CATCH

  -- ROLLBACK
  IF(@@TRANCOUNT > 0)
  BEGIN
      PRINT 'ROLLBACK'
      ROLLBACK TRANSACTION
  END

	PRINT 'ERROR_SEVERITY:' + ERROR_SEVERITY()
  PRINT 'ERROR_NUMBER: ' + ERROR_NUMBER()
  PRINT 'ERROR_MESSAGE:' + ERROR_MESSAGE()
	PRINT 'ERROR_STATE:' + ERROR_STATE()
	PRINT 'ERROR_LINE:' + ERROR_LINE()
	PRINT 'ERROR_PROCEDURE:' + ERROR_PROCEDURE()
    

END CATCH

