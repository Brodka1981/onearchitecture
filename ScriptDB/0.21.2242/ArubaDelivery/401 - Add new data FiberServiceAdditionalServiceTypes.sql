USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalServiceTypes WHERE FiberServiceAdditionalServiceTypeId = 13)
BEGIN
    INSERT INTO FiberServiceAdditionalServiceTypes (FiberServiceAdditionalServiceTypeId, [Description], ProductCode, IsExtraBandwidth)
    VALUES (13, 'Bandwidth 2500/1000 Mbps in white area', 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA', 1)
END