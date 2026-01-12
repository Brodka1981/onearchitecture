USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalServiceTypes WHERE FiberServiceAdditionalServiceTypeId = 7)
BEGIN
    INSERT INTO FiberServiceAdditionalServiceTypes (FiberServiceAdditionalServiceTypeId, [Description], ProductCode, IsExtraBandwidth)
    VALUES (7, 'Upload 1000Mbps', 'FIBER_ADDON_UPLOAD1000', 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalServiceTypes WHERE FiberServiceAdditionalServiceTypeId = 8)
BEGIN
    INSERT INTO FiberServiceAdditionalServiceTypes (FiberServiceAdditionalServiceTypeId, [Description], ProductCode, IsExtraBandwidth)
    VALUES (8, 'Bandwidth 2500/1000 Mbps', 'FIBER_ADDON_DOWNLOAD2500_UP1000', 1)
END