USE [ArubaDelivery]
GO

-- FiberServiceExtraCostTypes

UPDATE FiberServiceExtraCostTypes
SET IsAccountable = 0
WHERE ProductCode = 'FIBER_EXTRA_MISE_VAT' AND IsAccountable = 1


-- FiberServiceTypes

UPDATE FiberServiceTypes
SET IsMise = 1
WHERE Code = 'FIBER_MISE_ALL' AND IsMise = 0