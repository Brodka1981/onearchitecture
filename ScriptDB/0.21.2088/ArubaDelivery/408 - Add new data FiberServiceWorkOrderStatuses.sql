USE [ArubaDelivery]
GO


-- FiberServiceWorkOrderStatuses

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'VoiceModificationCompleted')
BEGIN
    INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, [Name])
    VALUES (118, 'VoiceModificationCompleted')
END