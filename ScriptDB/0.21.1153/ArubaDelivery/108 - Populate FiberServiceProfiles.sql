USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 30)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId)
	VALUES (30, 'VDSL', 'FW_VDSL_100M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_VDSL'), 100, 1, 1, (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'VDSL_FW_FTTS'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 31)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId)
	VALUES (31, 'VDSL', 'FW_VDSL_200M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_VDSL'), 100, 1, 1, (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'EVDSL_FW_FTTS'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 32)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId)
	VALUES (32, 'VDSL VULA TI', 'FW_VDSL_VULA_TI_100M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_VDSL_VULA_TI'), 100, 1, 1, (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'VDSL_FW_VULA'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 33)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId)
	VALUES (33, 'VDSL VULA TI', 'FW_VDSL_VULA_TI_200M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_VDSL_VULA_TI'), 100, 1, 1, (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'EVDSL_FW_VULA'))
END



IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 34)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId)
	VALUES (34, 'VDSL', 'FW_VDSL_100M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_VDSL'), 100, 1, 1, (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'VDSL_FW_FTTS'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 35)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId)
	VALUES (35, 'VDSL', 'FW_VDSL_200M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_VDSL'), 100, 1, 1, (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'EVDSL_FW_FTTS'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 36)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId)
	VALUES (36, 'VDSL VULA TI', 'FW_VDSL_VULA_TI_100M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_VDSL_VULA_TI'), 100, 1, 1, (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'VDSL_FW_VULA'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 37)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId)
	VALUES (37, 'VDSL VULA TI', 'FW_VDSL_VULA_TI_200M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_VDSL_VULA_TI'), 100, 1, 1, (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'EVDSL_FW_VULA'))
END



IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 38)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId)
	VALUES (38, 'VDSL', 'FW_VDSL_100M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC_PRO'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_VDSL'), 100, 1, 1, (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'VDSL_FW_FTTS'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 39)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId)
	VALUES (39, 'VDSL', 'FW_VDSL_200M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC_PRO'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_VDSL'), 100, 1, 1, (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'EVDSL_FW_FTTS'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 40)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId)
	VALUES (40, 'VDSL VULA TI', 'FW_VDSL_VULA_TI_100M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC_PRO'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_VDSL_VULA_TI'), 100, 1, 1, (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'VDSL_FW_VULA'))
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 41)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId)
	VALUES (41, 'VDSL VULA TI', 'FW_VDSL_VULA_TI_200M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC_PRO'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_VDSL_VULA_TI'), 100, 1, 1, (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'EVDSL_FW_VULA'))
END
