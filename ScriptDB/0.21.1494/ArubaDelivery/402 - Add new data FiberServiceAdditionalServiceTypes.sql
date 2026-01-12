USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalServiceTypes WHERE FiberServiceAdditionalServiceTypeId = 9)
BEGIN
    INSERT INTO FiberServiceAdditionalServiceTypes (FiberServiceAdditionalServiceTypeId, [Description], ProductCode, IsExtraBandwidth)
    VALUES (9, 'Bandwidth 10/2.5 Gbps', 'FIBER_ADDON_DOWNLOAD10G_UP2500', 1)
END