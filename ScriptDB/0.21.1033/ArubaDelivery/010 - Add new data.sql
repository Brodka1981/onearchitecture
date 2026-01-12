USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM FiberServiceTypes WHERE Code = 'FIBER_2022')
BEGIN
	INSERT INTO FiberServiceTypes(Id, Code, [Description])
	VALUES (4, 'FIBER_2022', 'Fibra Aruba')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceTypes WHERE Code = 'FIBER_2022_WHITEAREA')
BEGIN
	INSERT INTO FiberServiceTypes(Id, Code, [Description])
	VALUES (5, 'FIBER_2022_WHITEAREA', 'Fibra Aruba Aree Bianche')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL')
BEGIN
	INSERT INTO FiberServiceTypes(Id, Code, [Description])
	VALUES (6, 'FIBER_2022_ALL', 'Fibra All In')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL_WHITEAREA')
BEGIN
	INSERT INTO FiberServiceTypes(Id, Code, [Description])
	VALUES (7, 'FIBER_2022_ALL_WHITEAREA', 'Fibra All In Aree Bianche')
END

-- update entires if where already deployed...
UPDATE FiberServiceTypes SET [Description] = 'Fibra Aruba' WHERE Code = 'FIBER_2022'
UPDATE FiberServiceTypes SET [Description] = 'Fibra Aruba Aree Bianche' WHERE Code = 'FIBER_2022_WHITEAREA'
UPDATE FiberServiceTypes SET [Description] = 'Fibra All In' WHERE Code = 'FIBER_2022_ALL'
UPDATE FiberServiceTypes SET [Description] = 'Fibra All In Aree Bianche' WHERE Code = 'FIBER_2022_ALL_WHITEAREA'



IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceTypeId = (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022'))
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode)
	VALUES (6, '51M', 'OF_51M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022'), 'AB')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceTypeId = (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_WHITEAREA'))
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode)
	VALUES (7, '205M', 'OF_205M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_WHITEAREA'), 'CD')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceTypeId = (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL'))
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode)
	VALUES (8, '51M', 'OF_51M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL'), 'AB')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceTypeId = (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL_WHITEAREA'))
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode)
	VALUES (9, '205M', 'OF_205M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL_WHITEAREA'), 'CD')
END



IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalServiceTypes WHERE [Description] = 'Voice')
BEGIN
	INSERT INTO FiberServiceAdditionalServiceTypes(FiberServiceAdditionalServiceTypeId, [Description], ProductCode)
	VALUES (3, 'Voice', 'FIBER_ADDON_VOICE')
END



IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'VoiceServiceDeactivationRequested')
BEGIN
	INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
	VALUES (81, 'VoiceServiceDeactivationRequested', 'OLO', 'Voice Provisioning', 0)
END
