USE [ArubaCommSys]
GO

DECLARE 
@_INSERTDate DATETIME = GETUTCDATE(),
@_PRICELISTNAME NVARCHAR(30) = 'SPID-2017',
@_PRICELISTELEMENTSTATUSID INT = 1,
@_PRICINGTYPE_FIRST INT = 2,
@_PERIODTYPEID INT = 10,
@_PRICELISTID INT = NULL,
@_PRODUCTID_SPIDIDENTITYMINORI INT = NULL,
@_MaxDurationPeriod INT = 2,
@_DurationPeriod INT = 2,
@_Price decimal(5,2) = 0

SELECT @_PRICELISTID = [PriceListID]
FROM [dbo].[COMM_PriceLists]
WHERE [PriceListCode] = @_PRICELISTNAME

SELECT @_PRODUCTID_SPIDIDENTITYMINORI = [ProductID]
FROM [dbo].[COMM_Products]
WHERE [ProductCode] = 'SPID_IDENTITY_UNDERAGE'

BEGIN TRAN

---//////--- Recupero offerte vendita ---//////--- 

CREATE TABLE #_TEMPPRICELIST
(
	[Price] decimal(5,2),
	[MaxDurationPeriods] INT,
	[DurationPeriods] INT,
	[PricingTypeID] INT,
	[ProductID] INT,
	[PriceListID] INT,
	[ValidityEndUtc] Datetime Null
)

-- SPID_IDENTITY_UNDERAGE
INSERT INTO #_TEMPPRICELIST
VALUES	(@_Price, @_MaxDurationPeriod, @_DurationPeriod, @_PRICINGTYPE_FIRST, @_PRODUCTID_SPIDIDENTITYMINORI, @_PRICELISTID, null)

---//////--- Inserimento offerte vendita ---//////--- 
MERGE [dbo].[COMM_PriceListElements] AS T
	USING  #_TEMPPRICELIST AS S
	ON S.[PricingTypeID] = T.[PricingTypeID]
	AND S.[ProductID] = T.[ProductID]
	AND S.[PriceListID] = T.[PriceListID]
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
			@_PERIODTYPEID, 
			S.[PricingTypeID],
			S.[ProductID], 
			@_PRICELISTELEMENTSTATUSID,
			S.[PriceListID],
			@_INSERTDate,
			'import', 
			NULL,
			NULL,
			NULL, 
			NULL, 
			S.[ValidityEndUtc])
	WHEN MATCHED THEN
		UPDATE SET T.[Price] = S.[Price], T.[DurationPeriods] = S.[DurationPeriods], T.[ValidityEndUtc] = S.[ValidityEndUtc];

DROP TABLE #_TEMPPRICELIST

COMMIT TRAN