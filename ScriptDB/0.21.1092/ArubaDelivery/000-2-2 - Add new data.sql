USE [ArubaDelivery]
GO

-- FiberServiceTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceTypes WHERE Code = 'FIBER_PRO')
BEGIN
	INSERT INTO FiberServiceTypes(Id, Code, [Description])
	VALUES (9, 'FIBER_PRO', 'Fibra Aruba PRO')
END


-- FiberServiceProfiles

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 18)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode)
	VALUES (18, '51M', 'OF_51M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_PRO'), 'AB')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 19)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode)
	VALUES (19, '205M', 'OF_205M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_PRO'), 'CD')
END