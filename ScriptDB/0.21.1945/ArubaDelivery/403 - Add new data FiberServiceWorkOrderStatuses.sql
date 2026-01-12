USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'YoloServiceActivationNotStarted')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (108, 'YoloServiceActivationNotStarted')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'YoloServiceActivationStarted')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (109, 'YoloServiceActivationStarted')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'YoloServiceActivationPerformed')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (110, 'YoloServiceActivationPerformed')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'YoloServiceActivationFailed')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (111, 'YoloServiceActivationFailed')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'YoloServiceDeactivationNotStarted')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (112, 'YoloServiceDeactivationNotStarted')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'YoloServiceDeactivationStarted')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (113, 'YoloServiceDeactivationStarted')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'YoloServiceDeactivationPerformed')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (114, 'YoloServiceDeactivationPerformed')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'YoloServiceDeactivationFailed')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (115, 'YoloServiceDeactivationFailed')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'YoloServiceActivationCompleted')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (116, 'YoloServiceActivationCompleted')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'YoloServiceDeactivationCompleted')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (117, 'YoloServiceDeactivationCompleted')
END