USE [ArubaDelivery]
GO


DECLARE @StandardBillingRateId INT = (SELECT RateId FROM FiberServiceBillingRates WHERE IsStandard = 1)

UPDATE FiberServices
SET BillingRateId = @StandardBillingRateId
WHERE BillingRateId IS NULL
