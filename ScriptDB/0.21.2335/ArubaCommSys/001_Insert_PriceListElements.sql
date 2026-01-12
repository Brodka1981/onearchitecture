USE [ArubaCommSys]
GO

SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

declare @PriceListName nvarchar(50) = 'SPID-2017',
@DvoIdentificationProductCode nvarchar(50) = 'SPID_IDENTIFICATION_DEVISU_ONLINE',
@DvoPriceListElementId INT,
@PRICELISTID INT = NULL

BEGIN TRANSACTION

	SELECT @PRICELISTID = [PriceListID] FROM [dbo].[COMM_PriceLists] WHERE [PriceListCode] = @PriceListName

	SELECT @DvoPriceListElementId = PriceListElementID 
	FROM Comm_pricelistelements
	WHERE PriceListID = @PRICELISTID
	AND ProductID = (
		SELECT ProductID FROM COMM_Products WHERE ProductCode = @DvoIdentificationProductCode 
	)
	AND CreatedBy = 'import'
	AND ValidityEndUtc IS NULL

	UPDATE COMM_PriceListElements
	SET ValidityEndUtc = GetUtcDate()
	WHERE PriceListElementId = @DvoPriceListElementId

	DECLARE
		@INSERTDATE DATETIME = GETUTCDATE(),
		@PRICELISTELEMENTSTATUSID INT = 1,
		@PRICINGTYPE_PURCHASE INT = 1,
		@PERIODTYPEID INT = 10,
    
		@DurationPeriods int = 1,
		@MaxDurationPeriods INT = 1,
		@ValidityBeginsUtc Datetime = GETUTCDATE(),
		@DvoIdentificationProductId int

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


	SELECT @DvoIdentificationProductId = ProductID from COMM_Products where ProductCode = @DvoIdentificationProductCode
	-- INSERIMENTO RICONOSCIMENTO CON DVO
	INSERT INTO @TEMPPRICELIST
	VALUES (29.90, @MaxDurationPeriods, @DurationPeriods, @PRICINGTYPE_PURCHASE, @DvoIdentificationProductId, @PriceListID, @ValidityBeginsUtc, null)
	
	MERGE [dbo].[COMM_PriceListElements] AS T
		USING  @TEMPPRICELIST AS S
		ON S.[PricingTypeID] = T.[PricingTypeID]
		AND S.[ProductID] = T.[ProductID]
		AND S.[PriceListID] = T.[PriceListID]
		AND S.[Price] = T.[Price]
		And T.[ValidityEndUtc] is null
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
				'SWMP-7492', 
				NULL,
				NULL,
				NULL, 
				@ValidityBeginsUtc, 
				S.[ValidityEndUtc])
		WHEN MATCHED THEN
			UPDATE SET T.[Price] = S.[Price], T.[DurationPeriods] = S.[DurationPeriods], T.[ValidityEndUtc] = S.[ValidityEndUtc];

 --SELECT * 
 --from COMM_PriceListElements 
 --WHERE ProductID = @DvoIdentificationProductId
 --and PriceListID = @PriceListID

--ROLLBACK TRANSACTION
COMMIT TRANSACTION

