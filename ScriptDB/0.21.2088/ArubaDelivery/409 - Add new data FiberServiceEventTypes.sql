USE [ArubaDelivery]
GO


-- FiberServiceEventTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'Voice4ChannelsEnabled')
BEGIN
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
    VALUES (187, 'Voice4ChannelsEnabled', 'ARU', 'Voice Provisioning', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'Voice4ChannelsDisabled')
BEGIN
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation, IsExternalSource)
    VALUES (188, 'Voice4ChannelsDisabled', 'ARU', 'Voice Provisioning', 0)
END