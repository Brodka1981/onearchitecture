USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RouterDeliveryNeeded')
BEGIN
    INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (161, 'RouterDeliveryNeeded', 'ARU', 'Router Delivery', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RouterDeliverySdoNotify')
BEGIN
    INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (162, 'RouterDeliverySdoNotify', 'ARU', 'Router Delivery', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RouterDeliveryRequestSent')
BEGIN
    INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (163, 'RouterDeliveryRequestSent', 'ARU', 'Router Delivery', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RouterDeliveryCompleted')
BEGIN
    INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (164, 'RouterDeliveryCompleted', 'ARU', 'Router Delivery', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RouterDeliveryCanceled')
BEGIN
    INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (165, 'RouterDeliveryCanceled', 'ARU', 'Router Delivery', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RouterReturnNeeded')
BEGIN
    INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (166, 'RouterReturnNeeded', 'ARU', 'Router Return', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RouterReturnSdoNotify')
BEGIN
    INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (167, 'RouterReturnSdoNotify', 'ARU', 'Router Return', 0)
END