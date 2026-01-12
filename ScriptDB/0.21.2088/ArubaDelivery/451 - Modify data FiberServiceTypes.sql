USE [ArubaDelivery]
GO


UPDATE FiberServiceTypes
SET EnableStopGo = 1
WHERE Code IN ('FIBER_PRO', 'FIBER_FTTC_PRO')