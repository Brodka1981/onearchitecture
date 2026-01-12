USE [ArubaCommSys]
GO

-- DECLARE PARAMETER
DECLARE @NameConvPriceList VARCHAR(50) = 'SPID-IMPCDRL22',
        @NameSTANDARDPriceList VARCHAR(50) = 'SPID-2017',
        @NewPriceListID INT = 0,   
        @STANDARDPriceListID INT = 0,   
        @ProductDevisuID INT = 0,
        @NowOnUtc DATETIME = GETUTCDATE()

-- CHECK EXISTS
SELECT @STANDARDPriceListID = PriceListID 
  FROM [COMM_PriceLists]
 WHERE [PriceListCode] = @NameSTANDARDPriceList

SELECT @NewPriceListID = PriceListID 
  FROM [COMM_PriceLists]
 WHERE [PriceListCode] = @NameConvPriceList

-- DEVISU
 SELECT @ProductDevisuID = ProductID 
  FROM [COMM_Products] 
 WHERE ProductCategoryID = 430
 
IF ( @STANDARDPriceListID IS NULL OR @STANDARDPriceListID <= 0 )
BEGIN     
    PRINT 'ERROR - SPID-2017 PRICELISTS NOT EXISTS'      
    RETURN
END

IF ( @NewPriceListID IS NULL OR @NewPriceListID <= 0 )
BEGIN     
    PRINT 'ERROR - SPID-IMPCDRL22 PRICELISTS NOT EXISTS'      
    RETURN
END  

IF ( @ProductDevisuID IS NULL OR @ProductDevisuID <= 0 )
BEGIN     
    PRINT 'ERROR - DEVISU Product NOT EXISTS'      
    RETURN
END     

/* FOR DEBUG
SELECT 
@ProductDevisuID ProductDevisuID, 
@STANDARDPriceListID STANDARDPriceListID, 
@NewPriceListID NewPriceListID,
@NameConvPriceList NameConvPriceList,
@NameSTANDARDPriceList NameSTANDARDPriceList,
@NowOnUtc NowOnUtc;
*/

-- CHECK IF ALREADY EXIST PRICELIST
BEGIN TRANSACTION

BEGIN TRY

 WITH GET_OFFERS_STANDARD (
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
        )  AS  (
        SELECT
             [Price]
            ,[MaxDurationPeriods]
            ,[DurationPeriods]
            ,[PeriodTypeID]
            ,[PricingTypeID]
            ,[ProductID]
            ,[StatusID]
            ,@NewPriceListID
            ,[CreatedOnUtc]
            ,[CreatedBy]
            ,[ModifyOnUtc]
            ,[ModifiedBy]
            ,[ModifierCallback]
            ,[ValidityBeginUtc]
            ,[ValidityEndUtc]
        FROM [COMM_PriceListElements]
       WHERE [PriceListID] = @STANDARDPriceListID
       AND ProductID <> @ProductDevisuID -- NOT IMPORT DEVISU PRODUCT
       )

       MERGE [COMM_PriceListElements]   TGT
       USING GET_OFFERS_STANDARD SRC
        ON  TGT.[Price]              = SRC.[Price]
        AND TGT.[MaxDurationPeriods] = SRC.[MaxDurationPeriods]
        AND TGT.[DurationPeriods]    = SRC.[DurationPeriods]
        AND TGT.[PeriodTypeID]       = SRC.[PeriodTypeID]
        AND TGT.[PricingTypeID]      = SRC.[PricingTypeID]
        AND TGT.[ProductID]          = SRC.[ProductID]
        AND TGT.[StatusID]           = SRC.[StatusID]
        AND TGT.[PriceListID]        = SRC.[PriceListID]
        /* 
        AND TGT.[CreatedBy]          = SRC.[CreatedBy]         
        AND TGT.[ValidityEndUtc]      =SRC.[ValidityEndUtc]               
        AND TGT.[ModifyOnUtc]        = SRC.[ModifyOnUtc]
        AND TGT.[ModifiedBy]         = SRC.[ModifiedBy]
        AND TGT.[ModifierCallback]   = SRC.[ModifierCallback]   
        */             
       WHEN NOT MATCHED THEN  INSERT
       (     [Price]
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
       VALUES (
             [Price]
            ,[MaxDurationPeriods]
            ,[DurationPeriods]
            ,[PeriodTypeID]
            ,[PricingTypeID]
            ,[ProductID]
            ,[StatusID]
            ,@NewPriceListID
            ,@NowOnUtc
            ,'ImportScript'
            ,NULL
            ,NULL
            ,NULL
            ,@NowOnUtc
            ,[ValidityEndUtc]
           );           
      
    /* FOR DEBUG
	SELECT * FROM [COMM_PriceListElements] WHERE [PriceListID] =  @NewPriceListID    
    */
    
    COMMIT TRANSACTION

    PRINT 'OK - COMMITTED'

END TRY
BEGIN CATCH

    PRINT 'ERROR - ROLLBACK'
    PRINT ERROR_MESSAGE()
    ROLLBACK TRANSACTION

END CATCH

