USE [ArubaDelivery]
GO

-- FiberServiceAdditionalServiceTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalServiceTypes WHERE FiberServiceAdditionalServiceTypeId = 5)
BEGIN
	INSERT INTO FiberServiceAdditionalServiceTypes(FiberServiceAdditionalServiceTypeId, [Description], ProductCode, IsExtraBandwidth)
	VALUES (5, 'Bandwidth 2500/500 Mbps', 'FIBER_ADDON_DOWNLOAD2500', 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalServiceTypes WHERE FiberServiceAdditionalServiceTypeId = 6)
BEGIN
	INSERT INTO FiberServiceAdditionalServiceTypes(FiberServiceAdditionalServiceTypeId, [Description], ProductCode, IsExtraBandwidth)
	VALUES (6, 'Bandwidth 2500/500 Mbps in white area', 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA', 1)
END


-- FiberServiceProfiles

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 42)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, ExtraBandwidthAdditionalServiceTypeId)
	VALUES (42, '79M', 'OF_79M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 43)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, ExtraBandwidthAdditionalServiceTypeId)
	VALUES (43, '79M', 'OF_79M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 44)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, ExtraBandwidthAdditionalServiceTypeId)
	VALUES (44, '79M', 'OF_79M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 45)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, ExtraBandwidthAdditionalServiceTypeId)
	VALUES (45, '79M', 'OF_79M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_PRO'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 46)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, ExtraBandwidthAdditionalServiceTypeId)
	VALUES (46, '221M', 'OF_221M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_WHITEAREA'), 'CD', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 47)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, ExtraBandwidthAdditionalServiceTypeId)
	VALUES (47, '221M', 'OF_221M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL_WHITEAREA'), 'CD', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 48)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, ExtraBandwidthAdditionalServiceTypeId)
	VALUES (48, '221M', 'OF_221M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_ALL'), 'CD', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 49)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, ExtraBandwidthAdditionalServiceTypeId)
	VALUES (49, '221M', 'OF_221M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_PRO'), 'CD', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_WHITEAREA'))
END


-- FiberServiceRouterTypes

SET IDENTITY_INSERT FiberServiceRouterTypes ON

IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTypes WHERE FiberServiceRouterTypeId = 4)
BEGIN
	INSERT INTO FiberServiceRouterTypes(FiberServiceRouterTypeId, Code, [Description], OFDeviceType)
	VALUES (4, 'FIBER_ROUTER_FRITZ_5530', 'Router FritzBox 5530 Fiber', 'CPE_2.5')
END

SET IDENTITY_INSERT FiberServiceRouterTypes OFF
