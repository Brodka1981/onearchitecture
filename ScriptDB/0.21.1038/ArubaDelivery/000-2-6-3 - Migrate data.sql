USE [ArubaDelivery]
GO

-- FiberServiceProfiles

UPDATE FiberServiceProfiles
SET RadiusProfile = 'FW_FTTH_GPON_1000M'
WHERE RadiusProfile = '' AND FiberServiceConnectionTypeId = (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_GPON')

UPDATE FiberServiceProfiles
SET RadiusProfile = 'FW_FTTH_VULA_TI_1000M'
WHERE RadiusProfile = '' AND FiberServiceConnectionTypeId = (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_VULA_TI')