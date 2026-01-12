USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'CgnatActivated')
BEGIN
	INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
	VALUES (168, 'CgnatActivated', 'ARU', 'CGNAT Provisioning', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'CgnatActivationFailed')
BEGIN
	INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
	VALUES (169, 'CgnatActivationFailed', 'ARU', 'CGNAT Provisioning', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'CgnatDeactivated')
BEGIN
	INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
	VALUES (170, 'CgnatDeactivated', 'ARU', 'CGNAT Provisioning', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'CgnatDeactivationFailed')
BEGIN
	INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
	VALUES (171, 'CgnatDeactivationFailed', 'ARU', 'CGNAT Provisioning', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'CgnatProcessingFailed')
BEGIN
	INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
	VALUES (172, 'CgnatProcessingFailed', 'ARU', 'CGNAT Provisioning', 0)
END