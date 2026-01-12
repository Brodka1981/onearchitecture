USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'YoloServiceActivationScheduled')
BEGIN
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
    VALUES (179, 'YoloServiceActivationScheduled', 'ARU', 'Yolo Service Provisioning', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'YoloServiceActivationRequestSent')
BEGIN
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
    VALUES (180, 'YoloServiceActivationRequestSent', 'ARU', 'Yolo Service Provisioning', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'YoloServiceActivationFailed')
BEGIN
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
    VALUES (181, 'YoloServiceActivationFailed', 'ARU', 'Yolo Service Provisioning', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'YoloServiceDeactivationScheduled')
BEGIN
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
    VALUES (182, 'YoloServiceDeactivationScheduled', 'ARU', 'Yolo Service Provisioning', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'YoloServiceDeactivationRequestSent')
BEGIN
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
    VALUES (183, 'YoloServiceDeactivationRequestSent', 'ARU', 'Yolo Service Provisioning', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'YoloServiceDeactivationFailed')
BEGIN
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
    VALUES (184, 'YoloServiceDeactivationFailed', 'ARU', 'Yolo Service Provisioning', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'YoloServiceActivated')
BEGIN
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
    VALUES (185, 'YoloServiceActivated', 'ARU', 'Yolo Service Provisioning', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'YoloServiceDeactivated')
BEGIN
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
    VALUES (186, 'YoloServiceDeactivated', 'ARU', 'Yolo Service Provisioning', 0)
END