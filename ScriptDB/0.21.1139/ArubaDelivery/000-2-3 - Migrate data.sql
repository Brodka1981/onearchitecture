USE [ArubaDelivery]
GO

-- FiberServiceProfiles

UPDATE FiberServiceProfiles
SET MultiCos = '0;1;5'
WHERE FiberServiceConnectionTypeId = 1 AND MultiCos IS NULL

UPDATE FiberServiceProfiles
SET MultiCos = '1'
WHERE FiberServiceConnectionTypeId IN (2, 3) AND MultiCos IS NULL

UPDATE FiberServiceProfiles
SET IsActive = 0
WHERE OFProfile = '205M' AND FiberServiceTypeId IN (SELECT Id FROM FiberServiceTypes WHERE Code IN ('FIBER_2022_WHITEAREA', 'FIBER_2022_ALL_WHITEAREA', 'FIBER_MISE_ALL', 'FIBER_PRO')) AND IsActive = 1
