USE [ArubaDelivery]
GO

-- FiberServiceAdditionalServiceTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalServiceTypes WHERE [Description] = 'Upload 500Mbps')
BEGIN
	INSERT INTO FiberServiceAdditionalServiceTypes(FiberServiceAdditionalServiceTypeId, [Description], ProductCode, IsExtraUpload)
	VALUES (4, 'Upload 500Mbps', 'FIBER_ADDON_UPLOAD500', 1)
END


-- FiberServiceProfiles

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 22)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, ExtraUploadAdditionalServiceTypeId)
	VALUES (22, '77M', 'OF_77M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 23)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, ExtraUploadAdditionalServiceTypeId)
	VALUES (23, '77M', 'OF_77M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 24)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, ExtraUploadAdditionalServiceTypeId)
	VALUES (24, '77M', 'OF_77M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 25)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, ExtraUploadAdditionalServiceTypeId)
	VALUES (25, '77M', 'OF_77M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_PRO'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 26)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, ExtraUploadAdditionalServiceTypeId)
	VALUES (26, '219M', 'OF_219M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_WHITEAREA'), 'CD', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', NULL)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 27)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, ExtraUploadAdditionalServiceTypeId)
	VALUES (27, '219M', 'OF_219M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL_WHITEAREA'), 'CD', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', NULL)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 28)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, ExtraUploadAdditionalServiceTypeId)
	VALUES (28, '219M', 'OF_219M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_ALL'), 'CD', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', NULL)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 29)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, ExtraUploadAdditionalServiceTypeId)
	VALUES (29, '219M', 'OF_219M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_PRO'), 'CD', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', NULL)
END