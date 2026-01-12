USE [ArubaDelivery]
GO

-- FiberServiceProfiles

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 10)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan)
	VALUES (10, 'FTTH GPON', '', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_GPON'), 100)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 11)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan)
	VALUES (11, 'FTTH GPON', '', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_GPON'), 100)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 12)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan)
	VALUES (12, 'FTTH VULA TI', '', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_VULA_TI'), 100)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 13)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan)
	VALUES (13, 'FTTH VULA TI', '', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_VULA_TI'), 100)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 16)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan)
	VALUES (16, 'FTTH GPON', '', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_GPON'), 100)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 17)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan)
	VALUES (17, 'FTTH VULA TI', '', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_VULA_TI'), 100)
END

-- profiles 18 and 19 were introduced in another release in the meantime

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 20)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan)
	VALUES (20, 'FTTH GPON', '', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_PRO'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_GPON'), 100)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 21)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan)
	VALUES (21, 'FTTH VULA TI', '', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_PRO'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_VULA_TI'), 100)
END


-- FiberServiceEventTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'ActivationRequestNotSent')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
    VALUES (82, 'ActivationRequestNotSent', 'OLO', 'FW Provisioning', 0)
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'ActivationRequestOperatorNotification')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
    VALUES (83, 'ActivationRequestOperatorNotification', 'OLO', 'FW Provisioning', 0)
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'DacModificationRequestOperatorNotification')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
    VALUES (84, 'DacModificationRequestOperatorNotification', 'OLO', 'FW Provisioning', 0)