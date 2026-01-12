USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'RouterDeliveryNotAllowed')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (89, 'RouterDeliveryNotAllowed')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'RouterDeliveryAllowed')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (90, 'RouterDeliveryAllowed')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'RouterDeliveryRequestSent')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (91, 'RouterDeliveryRequestSent')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'RouterDeliveryCompleted')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (92, 'RouterDeliveryCompleted')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'RouterDeliveryCanceled')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (93, 'RouterDeliveryCanceled')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'RouterReturnPending')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (94, 'RouterReturnPending')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'RouterReturnNotified')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (95, 'RouterReturnNotified')
END