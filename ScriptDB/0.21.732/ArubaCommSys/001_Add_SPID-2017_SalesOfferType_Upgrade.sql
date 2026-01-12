USE [ArubaCommSys]
GO

DECLARE @Today DATETIME = GETDATE(), 
        @PriceListName VARCHAR(20) = 'SPID-2017', 
        @PriceIdFP INT = 2, 
        @PriceIdUP INT = 4,   
        @PriceListID INT,     
	    @ProductID_SPID_OTP_DISPLAY INT = 1903,
	    @ProductID_SPID_OTP_USB INT = 1904,
        @ProductID_SPID_OTP_DISPLAY_CARD INT = 1905,
	    @ProductID_SPID_L3_ASSOCIATION INT = 1924;

  SELECT @PriceListID = [PriceListID]     
    FROM [ArubaCommSys].[dbo].[COMM_PriceLists]
   WHERE PriceListCode  = @PriceListName

     SELECT Price, 
            MaxDurationPeriods, 
            DurationPeriods, 
            PeriodTypeID,
            ProductID, 
            StatusID,
            ValidityBeginUtc,
            ValidityEndUtc
     INTO #_TEMPPRICELIST
     FROM [COMM_PriceListElements]
    WHERE PriceListID = @PriceListID
     AND PricingTypeID = @PriceIdFP
     AND ProductID in ( @ProductID_SPID_OTP_DISPLAY,
                        @ProductID_SPID_OTP_USB,
                        @ProductID_SPID_OTP_DISPLAY_CARD,
                        @ProductID_SPID_L3_ASSOCIATION ) 

BEGIN TRAN

BEGIN TRY

--//////--- Inserimento offerte vendita --//////--- 
    MERGE [ArubaCommSys].[dbo].[COMM_PriceListElements] AS T
	USING #_TEMPPRICELIST AS S
	   ON T.[PriceListID] = @PriceListID 
      AND T.[PricingTypeID] = @PriceIdUP 
	  AND T.[ProductID]	= S.[ProductID] 
	 WHEN NOT MATCHED THEN
		INSERT (
			[Price],
			[MaxDurationPeriods],
			[DurationPeriods],
			[PeriodTypeID],
			[PricingTypeID],
			[ProductID],
			[StatusID],
			[PriceListID],
			[CreatedOnUtc],
			[CreatedBy],
			[ModifyOnUtc],
			[ModifiedBy],
			[ModifierCallback],
			[ValidityBeginUtc],
			[ValidityEndUtc])
		VALUES (
			S.[Price],
			S.[MaxDurationPeriods], 
			S.[DurationPeriods],
			S.PeriodTypeID, 
			@PriceIdUP,
			S.[ProductID], 
			S.StatusID,
			@PriceListID,
			@Today,
			'admin', 
			NULL,
			NULL,
			NULL, 
			NULL, 
			S.[ValidityEndUtc])            
	WHEN MATCHED THEN
	UPDATE SET 
      T.[Price]  = S.[Price],
      T.[MaxDurationPeriods]  =  S.[MaxDurationPeriods], 
      T.[DurationPeriods]  =  S.[DurationPeriods],
      T.[PeriodTypeID]   =	S.[PeriodTypeID], 
      T.[StatusID]  = S.[StatusID],
      T.[ValidityEndUtc]  =  S.[ValidityEndUtc],
      T.[CreatedOnUtc]  = @Today,
      T.[CreatedBy]  =	'admin';
      
COMMIT TRAN

END TRY

BEGIN CATCH

ROLLBACK TRAN

END CATCH

DROP TABLE #_TEMPPRICELIST

/* result of insert/update
 query for check insert or update
select *
  from COMM_PriceListElements
   where  PriceListID  = (SELECT [PriceListID]     
  FROM [ArubaCommSys].[dbo].[COMM_PriceLists]
  where pricelistcode  = 'SPID-2017')
   and ProductID in (1903,1904,1905,1924)
   order by ProductID

( Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID, CreatedOnUtc, CreatedBy ,             ValidityEndUtc)
( 10.00,                  1,               1,           10,             4,      1903,        1,          12,    GETDATE(),   'admin' ,                       NULL),
( 15.00,                  1,               1,           10,             4,      1904,        1,          12,    GETDATE(),   'admin' ,                       NULL),
( 10.00,                  1,               1,           10,             4,      1905,        1,          12,    GETDATE(),   'admin' ,  '2020-09-08 00:00:00.000'),
( 14.90,                  1,               1,           10,             4,      1924,        1,          12,    GETDATE(),   'admin' ,                       NULL)
*/