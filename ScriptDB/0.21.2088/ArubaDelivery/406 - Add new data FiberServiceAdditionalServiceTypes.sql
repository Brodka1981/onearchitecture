USE [ArubaDelivery]
GO


-- FiberServiceAdditionalServiceTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalServiceTypes WHERE FiberServiceAdditionalServiceTypeId = 12)
BEGIN
    INSERT INTO FiberServiceAdditionalServiceTypes (FiberServiceAdditionalServiceTypeId, [Description], ProductCode, IsExtraBandwidth)
    VALUES (12, 'Voice 4 channel extension', 'FIBER_ADDON_VOICE_4CH', 0)
END