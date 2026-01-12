USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 100)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (100, 'N/A', 'OF_PACPAL_1000M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_PACPAL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_PACPAL'), 0, 'N/A', 1, NULL, NULL, NULL, 1000, 1000)
END


UPDATE FiberServiceProfiles
SET RadiusProfile = 'OF_PACPAL_1000M'
WHERE FiberServiceProfileId = 100
