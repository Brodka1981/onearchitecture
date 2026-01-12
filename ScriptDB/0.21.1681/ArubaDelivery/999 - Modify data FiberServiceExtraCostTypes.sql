USE [ArubaDelivery]
GO

-- FiberServiceExtraCostTypes

UPDATE FiberServiceExtraCostTypes
SET IsAccountable = 1
WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT'