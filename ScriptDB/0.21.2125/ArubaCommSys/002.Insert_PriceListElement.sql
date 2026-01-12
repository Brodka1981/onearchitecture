USE [ArubaCommSys]
GO

begin TRAN

DECLARE 
@INSERTDATE DATETIME = GETUTCDATE(),
@PRICELISTNAME NVARCHAR(30) = 'SPID-2017',
@PRICELISTELEMENTSTATUSID INT = 1,
@PRICINGTYPE_RENEW INT = 3,
@PERIODTYPEID INT = 10,
@PRICELISTID INT = NULL,
@DurationPeriods int = 1,
@MaxDurationPeriods INT = 1,
@ProductIdIdentityIndividual int,
@ValidityBeginsUtc Datetime = GETUTCDATE()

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

SELECT @PRICELISTID = [PriceListID] FROM [dbo].[COMM_PriceLists] WHERE [PriceListCode] = @PRICELISTNAME
SELECT @ProductIdIdentityIndividual = ProductID from COMM_Products where ProductCode = 'SPID_IDENTITY_INDIVIDUAL'

INSERT INTO @TEMPPRICELIST
VALUES (4.99, @MaxDurationPeriods, @DurationPeriods, @PRICINGTYPE_RENEW, @ProductIdIdentityIndividual, @PriceListID, @ValidityBeginsUtc, null)

MERGE [dbo].[COMM_PriceListElements] AS T
	USING  @TEMPPRICELIST AS S
	ON S.[PricingTypeID] = T.[PricingTypeID]
	AND S.[ProductID] = T.[ProductID]
	AND S.[PriceListID] = T.[PriceListID]
    AND S.[Price] = T.[Price]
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

-- select * from COMM_PriceListElements
-- where PriceListID = @PRICELISTID
-- and ProductID = @ProductIdIdentityIndividual
-- And PricingTypeID = 3 -- rinnovo
-- AND DurationPeriods = 1
-- and PeriodTypeID = 10 -- anni

COMMIT TRAN