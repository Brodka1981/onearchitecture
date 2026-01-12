USE [ArubaDelivery]
GO


UPDATE FiberServiceTypes
SET DefaultContractDurationMonths = 24
WHERE Code = 'FIBER_BASE' AND DefaultContractDurationMonths IS NULL

UPDATE FiberServiceTypes
SET DefaultContractDurationMonths = 24
WHERE Code = 'FIBER_SUPER' AND DefaultContractDurationMonths IS NULL

UPDATE FiberServiceTypes
SET DefaultContractDurationMonths = 24
WHERE Code = 'FIBER_EXT' AND DefaultContractDurationMonths IS NULL

UPDATE FiberServiceTypes
SET DefaultContractDurationMonths = 12
WHERE Code = 'FIBER_2022' AND DefaultContractDurationMonths IS NULL

UPDATE FiberServiceTypes
SET DefaultContractDurationMonths = 12
WHERE Code = 'FIBER_2022_WHITEAREA' AND DefaultContractDurationMonths IS NULL

UPDATE FiberServiceTypes
SET DefaultContractDurationMonths = 12
WHERE Code = 'FIBER_2022_ALL' AND DefaultContractDurationMonths IS NULL

UPDATE FiberServiceTypes
SET DefaultContractDurationMonths = 12
WHERE Code = 'FIBER_2022_ALL_WHITEAREA' AND DefaultContractDurationMonths IS NULL

UPDATE FiberServiceTypes
SET DefaultContractDurationMonths = 18
WHERE Code = 'FIBER_MISE_ALL' AND DefaultContractDurationMonths IS NULL

UPDATE FiberServiceTypes
SET DefaultContractDurationMonths = 18
WHERE Code = 'FIBER_PRO' AND DefaultContractDurationMonths IS NULL

UPDATE FiberServiceTypes
SET DefaultContractDurationMonths = 12
WHERE Code = 'FIBER_FTTC' AND DefaultContractDurationMonths IS NULL

UPDATE FiberServiceTypes
SET DefaultContractDurationMonths = 12
WHERE Code = 'FIBER_FTTC_ALL' AND DefaultContractDurationMonths IS NULL

UPDATE FiberServiceTypes
SET DefaultContractDurationMonths = 18
WHERE Code = 'FIBER_FTTC_PRO' AND DefaultContractDurationMonths IS NULL

UPDATE FiberServiceTypes
SET DefaultContractDurationMonths = 36
WHERE Code = 'FIBER_MISE_XL' AND DefaultContractDurationMonths IS NULL