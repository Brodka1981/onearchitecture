USE [ArubaCommSys]
GO

SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

DECLARE
@INSERTDATE DATETIME = GETUTCDATE(),
@ProductToUpdateCode NVARCHAR(100) = 'STORAGE-GB',
@PriceListCode NVARCHAR(100) = 'SUB-CONSERVATION-2016',
@PriceListId int,
@ProductId int,
@PRICELISTELEMENTSTATUSID INT = 1,
--@OldPrice DECIMAL(18, 2) = 49.90,
@NewPrice DECIMAL(5, 2) = 25.00,
@CurrentScriptName NVARCHAR(200) = 'SCRIPT DEV-34548',
@FirstPurchasePricingTypeId int = 2,
@RenewPricingTypeId int = 3, 
@UpgradePricingTypeId int = 4,
@DurationPeriods int = 1,
@MaxDurationPeriods INT = 1,
@PeriodTypeId INT = 10,
@ValidityBeginsUtc Datetime = GETUTCDATE()

BEGIN TRAN

    -- select top 100 * from COMM_PriceListElements where ProductID = 1900 and pricingtypeid = 4 order by PriceListElementID

    select @PriceListId = PriceListID from COMM_PriceLists where PriceListCode = @PriceListCode
	IF(@PriceListID IS NULL OR @PriceListID <= 0)
	BEGIN
		PRINT @PriceListCode +' PriceList NOT FOUND'
		RETURN
	END

    select @ProductID = ProductID from COMM_Products where ProductCode = @ProductToUpdateCode
	IF(@ProductID IS NULL OR @ProductID <= 0)
	BEGIN
		PRINT @ProductToUpdateCode +' ProductCode NOT FOUND'
		RETURN
	END

    UPDATE COMM_PriceListElements
    SET ValidityEndUtc = GETUTCDATE(), ModifiedBy = @CurrentScriptName
    WHERE PriceListID = PriceListId
    AND ProductID = @ProductId
    AND PricingTypeID in (@FirstPurchasePricingTypeId, @RenewPricingTypeId, @UpgradePricingTypeId)
    AND DurationPeriods = @DurationPeriods
    AND PeriodTypeID = @PeriodTypeId -- anni
    AND ValidityEndUtc is NULL
	AND CreatedBy <> @CurrentScriptName

    -- select top 100 * from COMM_PriceListElements where ProductID = 1900 and pricingtypeid = 4 order by PriceListElementID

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
    VALUES 
	(@NewPrice, @MaxDurationPeriods, @DurationPeriods, @FirstPurchasePricingTypeId, @ProductID, @PriceListID, @ValidityBeginsUtc, null),
	(@NewPrice, @MaxDurationPeriods, @DurationPeriods, @RenewPricingTypeId, @ProductID, @PriceListID, @ValidityBeginsUtc, null),
	(@NewPrice, @MaxDurationPeriods, @DurationPeriods, @UpgradePricingTypeId, @ProductID, @PriceListID, @ValidityBeginsUtc, null);

	-- select * from @TEMPPRICELIST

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

   select top 100 * from COMM_PriceListElements where ProductID = 1900 and pricingtypeid in (2, 3, 4) order by PriceListElementID

COMMIT TRAN
