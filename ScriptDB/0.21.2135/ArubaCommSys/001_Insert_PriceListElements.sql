USE [ArubaCommSys]
GO

SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

declare @PriceListName nvarchar(50) = 'SPID-2017',
@CieIdentificationProductCode nvarchar(50) = 'SPID_IDENTIFICATION_CIE',
@CnsIdentitficationProductCode NVARCHAR(50) = 'SPID_IDENTIFICATION_TS_CNS',
@CiePriceListElementId INT,
@CnsPriceListElementId INT,
@PRICELISTID INT = NULL

BEGIN TRANSACTION

SELECT @PRICELISTID = [PriceListID] FROM [dbo].[COMM_PriceLists] WHERE [PriceListCode] = @PriceListName

SELECT @CiePriceListElementId = PriceListElementID 
FROM Comm_pricelistelements
WHERE PriceListID = @PRICELISTID
AND ProductID = (
    SELECT ProductID FROM COMM_Products WHERE ProductCode = @CieIdentificationProductCode 
)
AND CreatedBy = 'import'
AND ValidityEndUtc IS NULL

SELECT @CnsPriceListElementId = PriceListElementID 
from Comm_pricelistelements
WHERE PriceListID = @PRICELISTID
AND ProductID = (
    SELECT ProductID FROM COMM_Products WHERE ProductCode = @CnsIdentitficationProductCode 
)
AND CreatedBy = 'import'
AND ValidityEndUtc IS NULL

-- SELECT * from COMM_PriceListElements WHERE PriceListElementID in (@CiePriceListElementId, @CnsPriceListElementId)

UPDATE COMM_PriceListElements
SET ValidityEndUtc = GetUtcDate()
WHERE PriceListElementId IN (@CiePriceListElementId, @CnsPriceListElementId)

-- SELECT * from COMM_PriceListElements WHERE PriceListElementID in (@CiePriceListElementId, @CnsPriceListElementId)

DECLARE
    @INSERTDATE DATETIME = GETUTCDATE(),
    @PRICELISTELEMENTSTATUSID INT = 1,
    @PRICINGTYPE_PURCHASE INT = 1,
    @PERIODTYPEID INT = 10,
    
    @DurationPeriods int = 1,
    @MaxDurationPeriods INT = 0,
    @ValidityBeginsUtc Datetime = GETUTCDATE(),
    @CieIdentificationProductId int,
    @CnsIdentificationProductId int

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


SELECT @CieIdentificationProductId = ProductID from COMM_Products where ProductCode = @CieIdentificationProductCode
-- INSERIMENTO RICONOSCIMENTO CON CIE
INSERT INTO @TEMPPRICELIST
VALUES (9.90, @MaxDurationPeriods, @DurationPeriods, @PRICINGTYPE_PURCHASE, @CieIdentificationProductId, @PriceListID, @ValidityBeginsUtc, null)


SELECT @CnsIdentificationProductId = ProductID from COMM_Products where ProductCode = @CnsIdentitficationProductCode
-- INSERIMENTO RICONOSCIMENTO CON CNS
INSERT INTO @TEMPPRICELIST
VALUES (0.00, @MaxDurationPeriods, @DurationPeriods, @PRICINGTYPE_PURCHASE, @CnsIdentificationProductId, @PriceListID, @ValidityBeginsUtc, null)

-- select * from @TEMPPRICELIST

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
			'SWMP-6971', 
			NULL,
			NULL,
			NULL, 
			@ValidityBeginsUtc, 
			S.[ValidityEndUtc])
	WHEN MATCHED THEN
		UPDATE SET T.[Price] = S.[Price], T.[DurationPeriods] = S.[DurationPeriods], T.[ValidityEndUtc] = S.[ValidityEndUtc];

-- SELECT * 
-- from COMM_PriceListElements 
-- WHERE ProductID in (@CieIdentificationProductId, @CnsIdentificationProductId) 
-- and PriceListID = @PriceListID

COMMIT TRANSACTION

