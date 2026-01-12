USE [ArubaDelivery]
GO


-- FiberServiceWorkOrderTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'VoiceModification')
BEGIN
    INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
    VALUES (26, 'VoiceModification')
END