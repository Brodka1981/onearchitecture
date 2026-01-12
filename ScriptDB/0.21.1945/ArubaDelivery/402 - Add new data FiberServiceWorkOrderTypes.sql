USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'YoloCyberSecurityActivation')
BEGIN
    INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
    VALUES (22, 'YoloCyberSecurityActivation')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'YoloCyberSecurityDeactivation')
BEGIN
    INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
    VALUES (23, 'YoloCyberSecurityDeactivation')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'YoloHomeAssistanceActivation')
BEGIN
    INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
    VALUES (24, 'YoloHomeAssistanceActivation')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'YoloHomeAssistanceDeactivation')
BEGIN
    INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
    VALUES (25, 'YoloHomeAssistanceDeactivation')
END