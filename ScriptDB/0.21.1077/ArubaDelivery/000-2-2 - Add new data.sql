USE [ArubaDelivery]
GO

-- FiberServiceTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_ALL')
BEGIN
	INSERT INTO FiberServiceTypes(Id, Code, [Description])
	VALUES (8, 'FIBER_MISE_ALL', 'Fibra Aruba PRO')
END

UPDATE FiberServiceTypes SET [Description] = 'Fibra Aruba PRO' WHERE Code = 'FIBER_MISE_ALL'


-- FiberServiceProfiles

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 14)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode)
	VALUES (14, '51M', 'OF_51M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_ALL'), 'AB')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 15)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode)
	VALUES (15, '205M', 'OF_205M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_ALL'), 'CD')
END