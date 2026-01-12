USE [ArubaCommSys]
GO

DECLARE 
@_INSERTDATE DATETIME = GETUTCDATE(),
@_PRICELISTNAME NVARCHAR(30) = 'SPID-2017',
@_PRICELISTELEMENTSTATUSID INT = 1,
@_PRICINGTYPE_FIRST INT = 1,
@_PRICINGTYPE_RENEW INT = 3,
@_PRICINGTYPE_UPGRADE INT = 4,
@_PERIODTYPEID INT = 10,
@_PRICELISTID INT = NULL,
@_MaxDurationPeriod INT = 0

BEGIN TRAN

SELECT @_PRICELISTID = [PriceListID]
FROM [dbo].[COMM_PriceLists]
WHERE [PriceListCode] = @_PRICELISTNAME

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

-- Prezzi CIE
DECLARE @_PRODUCTID_SPID_IDENTIFICATION_CIE INT

SELECT @_PRODUCTID_SPID_IDENTIFICATION_CIE = [ProductID]
FROM [dbo].[COMM_Products]
WHERE [ProductCode] = 'SPID_IDENTIFICATION_CIE'

INSERT INTO #_TEMPPRICELIST
VALUES	(0.00, @_MaxDurationPeriod, 1, @_PRICINGTYPE_FIRST, @_PRODUCTID_SPID_IDENTIFICATION_CIE, @_PRICELISTID, null)

----------------------------------------------------------------------------------------------------------------------------------------------------
-- Prezzi CNS

DECLARE @_PRODUCTID_SPID_IDENTIFICATION_CNS INT

SELECT @_PRODUCTID_SPID_IDENTIFICATION_CNS = [ProductID]
FROM [dbo].[COMM_Products]
WHERE [ProductCode] = 'SPID_IDENTIFICATION_TS_CNS'

INSERT INTO #_TEMPPRICELIST
VALUES	(9.90, @_MaxDurationPeriod, 1, @_PRICINGTYPE_FIRST, @_PRODUCTID_SPID_IDENTIFICATION_CNS, @_PRICELISTID, null)

----------------------------------------------------------------------------------------------------------------------------------------------------
-- Prezzi Firma Digitale

DECLARE @_PRODUCTID_SPID_IDENTIFICATION_FD INT

SELECT @_PRODUCTID_SPID_IDENTIFICATION_FD = [ProductID]
FROM [dbo].[COMM_Products]
WHERE [ProductCode] = 'SPID_IDENTIFICATION_SIGNATURE'

INSERT INTO #_TEMPPRICELIST
VALUES	(9.90, @_MaxDurationPeriod, 1, @_PRICINGTYPE_FIRST, @_PRODUCTID_SPID_IDENTIFICATION_FD, @_PRICELISTID, null)

--------------------------------------------------------------------------------------------------------------------------------------------------
-- Prezzi Firma Remota

DECLARE @_PRODUCTID_SPID_IDENTIFICATION_FR INT

SELECT @_PRODUCTID_SPID_IDENTIFICATION_FR = [ProductID]
FROM [dbo].[COMM_Products]
WHERE [ProductCode] = 'SPID_IDENTIFICATION_REMOTE_SIGNATURE'

INSERT INTO #_TEMPPRICELIST
VALUES	(9.90, @_MaxDurationPeriod, 1, @_PRICINGTYPE_FIRST, @_PRODUCTID_SPID_IDENTIFICATION_FR, @_PRICELISTID, null)

--------------------------------------------------------------------------------------------------------------------------------------------------
-- Prezzi Spid

DECLARE @_PRODUCTID_SPID_IDENTIFICATION_SPID INT

SELECT @_PRODUCTID_SPID_IDENTIFICATION_SPID = [ProductID]
FROM [dbo].[COMM_Products]
WHERE [ProductCode] = 'SPID_IDENTIFICATION_SPID_IDENTITY_PERSONAL'

INSERT INTO #_TEMPPRICELIST
VALUES	(0, @_MaxDurationPeriod, 1, @_PRICINGTYPE_FIRST, @_PRODUCTID_SPID_IDENTIFICATION_SPID, @_PRICELISTID, null)

--------------------------------------------------------------------------------------------------------------------------------------------------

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
			@_INSERTDATE,
			'import', 
			NULL,
			NULL,
			NULL, 
			NULL, 
			S.[ValidityEndUtc])
	WHEN MATCHED THEN
		UPDATE SET T.[Price] = S.[Price], T.[DurationPeriods] = S.[DurationPeriods], T.[ValidityEndUtc] = S.[ValidityEndUtc];

DROP TABLE #_TEMPPRICELIST

select * from COMM_PriceListElements where pricelistid=12 

COMMIT TRAN

