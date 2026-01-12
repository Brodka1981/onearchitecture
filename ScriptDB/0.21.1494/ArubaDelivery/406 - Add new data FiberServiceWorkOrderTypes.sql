USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'RouterDelivery')
BEGIN
    INSERT INTO FiberServiceWorkOrderTypes (FiberServiceWorkOrderTypeId, [Name])
    VALUES (17, 'RouterDelivery')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'RouterReturn')
BEGIN
    INSERT INTO FiberServiceWorkOrderTypes (FiberServiceWorkOrderTypeId, [Name])
    VALUES (18, 'RouterReturn')
END