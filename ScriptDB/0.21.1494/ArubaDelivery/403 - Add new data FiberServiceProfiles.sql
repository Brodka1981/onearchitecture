USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 70)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (70, '701M', 'OF_701M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'XGSPON_OF_FTTH'), (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'), NULL, 10000, 2500)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 71)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (71, '701M', 'OF_701M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'XGSPON_OF_FTTH'), (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'), NULL, 10000, 2500)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 72)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (72, '701M', 'OF_701M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'XGSPON_OF_FTTH'), (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'), NULL, 10000, 2500)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 73)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (73, '701M', 'OF_701M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_XL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'XGSPON_OF_FTTH'), (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'), NULL, 10000, 2500)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 74)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (74, '701M', 'OF_701M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_PRO'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, (SELECT FiberServiceConnectionTypeVariantId FROM FiberServiceConnectionTypeVariants WHERE Code = 'XGSPON_OF_FTTH'), (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'), NULL, 10000, 2500)
END