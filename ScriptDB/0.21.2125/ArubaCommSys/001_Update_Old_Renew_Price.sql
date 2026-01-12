USE [ArubaCommSys]
GO

UPDATE COMM_PriceListElements
SET ValidityEndUtc = GETUTCDATE()
WHERE PriceListID = (select PriceListID from COMM_PriceLists where Name = 'SPID-2017')
AND ProductID = (select ProductID from COMM_Products where ProductCode = 'SPID_IDENTITY_INDIVIDUAL')
AND PricingTypeID = 3 -- rinnovo
AND DurationPeriods = 1
AND PeriodTypeID = 10 -- anni