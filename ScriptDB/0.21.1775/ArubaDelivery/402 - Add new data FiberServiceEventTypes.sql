USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RouterReturnCreateOrder')
BEGIN
    INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (173, 'RouterReturnCreateOrder', 'ARU', 'Router Return', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RouterReturnReservedPickup')
BEGIN
    INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (174, 'RouterReturnReservedPickup', 'ARU', 'Router Return', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RouterReturnDelivered')
BEGIN
    INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (175, 'RouterReturnDelivered', 'ARU', 'Router Return', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RouterReturnCustomerUnreachable')
BEGIN
    INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (176, 'RouterReturnCustomerUnreachable', 'ARU', 'Router Return', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RouterReturnPurchased')
BEGIN
    INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (177, 'RouterReturnPurchased', 'ARU', 'Router Return', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RouterDeliveryReverseNeeded')
BEGIN
    INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (178, 'RouterDeliveryReverseNeeded', 'ARU', 'Router Delivery', 0)
END