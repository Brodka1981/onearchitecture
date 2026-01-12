USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 101)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (101, '79M', 'OF_79M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'), NULL, 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 102)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (102, '221M', 'OF_221M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_WHITEAREA'), 'CD', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'), NULL, 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 103)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (103, '79M', 'OF_79M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'), NULL, 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 104)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (104, '221M', 'OF_221M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL_WHITEAREA'), 'CD', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'), NULL, 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 105)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (105, '79M', 'OF_79M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'), NULL, 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 106)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (106, '221M', 'OF_221M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_ALL'), 'CD', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'), NULL, 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 107)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (107, '79M', 'OF_79M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_PRO'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'), NULL, 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 108)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (108, '221M', 'OF_221M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_PRO'), 'CD', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'), NULL, 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 109)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (109, '79M', 'OF_79M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_XL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'), NULL, 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 110)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (110, '221M', 'OF_221M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_XL'), 'CD', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'), NULL, 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 111)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (111, '79M', 'OF_79M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2024_PRO'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'), NULL, 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 112)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (112, '221M', 'OF_221M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2024_PRO'), 'CD', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH'), 835, '0;5', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'), NULL, 2500, 1000)
END