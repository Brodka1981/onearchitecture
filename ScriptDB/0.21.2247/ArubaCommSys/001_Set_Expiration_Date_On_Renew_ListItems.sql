USE [ArubaCommSys]
GO

SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

DECLARE 
    @CONVENTION_CODE NVARCHAR(50) = 'SPID-SPIDARUBAINTESA',
    @CURRENT_UTC_DATETIME DATETIME = GETUTCDATE(),
    @MODIFIED_BY NVARCHAR(50) = 'SCRIPT DEV-30716',
    @PRICELISTID INT,
    @PRICE_TYPE_RENEW INT = 3

BEGIN TRAN

select @PRICELISTID = PriceListID from COMM_PriceLists where PriceListCode = @CONVENTION_CODE

-- SELECT p.ProductCode, e.Price, e.MaxDurationPeriods, e.PricingTypeID, e.ValidityBeginUtc, e.ValidityEndUtc
-- from COMM_PriceListElements e join COMM_Products p on e.ProductID = p.ProductID
-- where e.PriceListID = @PRICELISTID
-- AND e.PricingTypeID = @PRICE_TYPE_RENEW

UPDATE COMM_PriceListElements
SET ValidityEndUtc = @CURRENT_UTC_DATETIME, ModifyOnUtc = @CURRENT_UTC_DATETIME, ModifiedBy = @MODIFIED_BY
WHERE PriceListID = @PRICELISTID
AND PricingTypeID = @PRICE_TYPE_RENEW

-- SELECT p.ProductCode, e.Price, e.MaxDurationPeriods, e.PricingTypeID, e.ValidityBeginUtc, e.ValidityEndUtc
-- from COMM_PriceListElements e join COMM_Products p on e.ProductID = p.ProductID
-- where e.PriceListID = @PRICELISTID
-- AND e.PricingTypeID = @PRICE_TYPE_RENEW

COMMIT TRAN