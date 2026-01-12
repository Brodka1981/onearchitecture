USE [ArubaCommSys]
GO

SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

DECLARE
@INSERTDATE DATETIME = GETUTCDATE(),
@PRICELISTCODE NVARCHAR(30) = 'SPID-2017',
@PRODUCTTOUPDATECODE NVARCHAR(100) = 'SPID_IDENTITY_INDIVIDUAL',
@PRICELISTELEMENTSTATUSID INT = 1,
@PRICINGTYPE_RENEW INT = 3,
@PERIODTYPEID INT = 10,
@PRICELISTID INT = NULL,
@DURATIONPERIODS int = 1,
@MaxDurationPeriods INT = 1,
@IdProductIdentityIndividual int,
@ValidityBeginsUtc Datetime = GETUTCDATE(),
@CurrentScriptName NVARCHAR(200) = 'SCRIPT DEV-35573',
@NewPrice DECIMAL(5, 2) = 4.90

BEGIN TRAN
    SELECT @PRICELISTID = [PriceListID] FROM [dbo].[COMM_PriceLists] WHERE [PriceListCode] = @PRICELISTCODE
    IF(@PRICELISTID IS NULL OR @PRICELISTID <= 0)
	BEGIN
		PRINT @PRICELISTCODE +' PriceList NOT FOUND'
		RETURN
	END

    SELECT @IdProductIdentityIndividual = ProductID from COMM_Products where ProductCode = @PRODUCTTOUPDATECODE
    IF(@IdProductIdentityIndividual IS NULL OR @IdProductIdentityIndividual <= 0)
	BEGIN
		PRINT @PRODUCTTOUPDATECODE +' ProductCode NOT FOUND'
		RETURN
	END
    
    --select top 100 * from COMM_PriceListElements where ProductID = @IdProductIdentityIndividual and pricingtypeid = @PRICINGTYPE_RENEW order by PriceListElementID

    UPDATE COMM_PriceListElements
    SET ValidityEndUtc = GETUTCDATE(), ModifiedBy = @CurrentScriptName
    WHERE PriceListID = @PRICELISTID
    AND ProductID = @IdProductIdentityIndividual
    AND PricingTypeID = @PRICINGTYPE_RENEW
    AND DurationPeriods = @DURATIONPERIODS
    AND PeriodTypeID = @PERIODTYPEID -- anni
    AND ValidityEndUtc is NULL
	AND CreatedBy <> @CurrentScriptName

    DECLARE @TEMPPRICELIST TABLE
    (
        [Price] decimal(5,2),
        [MaxDurationPeriods] INT,
        [DurationPeriods] INT,
        [PricingTypeID] INT,
        [ProductID] INT,
        [PriceListID] INT,
        [ValidityBeginUtc] DATETIME NULL,
        [ValidityEndUtc] Datetime Null
    )

    INSERT INTO @TEMPPRICELIST
    VALUES (@NewPrice, @MaxDurationPeriods, @DurationPeriods, @PRICINGTYPE_RENEW, @IdProductIdentityIndividual, @PriceListID, @ValidityBeginsUtc, null)

    MERGE [dbo].[COMM_PriceListElements] AS T
	USING  @TEMPPRICELIST AS S
	ON S.[PricingTypeID] = T.[PricingTypeID]
	AND S.[ProductID] = T.[ProductID]
	AND S.[PriceListID] = T.[PriceListID]
    AND S.[Price] = T.[Price]
    AND T.[CreatedBy] = @CurrentScriptName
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
			@PERIODTYPEID, 
			S.[PricingTypeID],
			S.[ProductID], 
			@PRICELISTELEMENTSTATUSID,
			S.[PriceListID],
			@INSERTDATE,
			@CurrentScriptName, 
			NULL,
			NULL,
			NULL, 
			@ValidityBeginsUtc, 
			S.[ValidityEndUtc])
	WHEN MATCHED THEN
		UPDATE SET T.[Price] = S.[Price], T.[DurationPeriods] = S.[DurationPeriods], T.[ValidityEndUtc] = S.[ValidityEndUtc];

    
    --select top 100 * from COMM_PriceListElements where ProductID = @IdProductIdentityIndividual and pricingtypeid = @PRICINGTYPE_RENEW order by PriceListElementID

COMMIT TRAN