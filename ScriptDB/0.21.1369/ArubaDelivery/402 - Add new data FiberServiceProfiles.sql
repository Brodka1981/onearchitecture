USE [ArubaDelivery]
GO


-- ExtraBandwidthAdditionalServiceType = FIBER_ADDON_DOWNLOAD2500_UP1000

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 52)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (52, '2500/1000 MBps', 'FW_FTTH_GPON_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_GPON'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'), 'GPON G984', 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 53)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (53, '2500/1000 MBps', 'FW_FTTH_VULA_TI_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_VULA_TI'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'), '1000Base T', 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 54)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (54, '2500/1000 MBps', 'FW_FTTH_GPON_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_GPON'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'), 'GPON G984', 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 55)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (55, '2500/1000 MBps', 'FW_FTTH_VULA_TI_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_VULA_TI'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'), '1000Base T', 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 56)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (56, '2500/1000 MBps', 'FW_FTTH_GPON_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_GPON'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'), 'GPON G984', 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 57)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (57, '2500/1000 MBps', 'FW_FTTH_VULA_TI_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_VULA_TI'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'), '1000Base T', 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 58)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (58, '2500/1000 MBps', 'FW_FTTH_GPON_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_PRO'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_GPON'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'), 'GPON G984', 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 59)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (59, '2500/1000 MBps', 'FW_FTTH_VULA_TI_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_PRO'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_VULA_TI'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'), '1000Base T', 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 60)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (60, '2500/1000 MBps', 'FW_FTTH_GPON_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_XL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_GPON'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'), 'GPON G984', 2500, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 61)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (61, '2500/1000 MBps', 'FW_FTTH_VULA_TI_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_XL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_VULA_TI'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'), '1000Base T', 2500, 1000)
END


-- ExtraBandwidthAdditionalServiceType = FIBER_ADDON_UPLOAD1000

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 62)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (62, '2500/1000 MBps', 'FW_FTTH_GPON_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_GPON'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'), 'GPON G984', 1000, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 63)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (63, '2500/1000 MBps', 'FW_FTTH_VULA_TI_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_VULA_TI'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'), '1000Base T', 1000, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 64)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (64, '2500/1000 MBps', 'FW_FTTH_GPON_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_GPON'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'), 'GPON G984', 1000, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 65)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (65, '2500/1000 MBps', 'FW_FTTH_VULA_TI_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2022_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_VULA_TI'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'), '1000Base T', 1000, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 66)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (66, '2500/1000 MBps', 'FW_FTTH_GPON_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_GPON'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'), 'GPON G984', 1000, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 67)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (67, '2500/1000 MBps', 'FW_FTTH_VULA_TI_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_MISE_ALL'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_VULA_TI'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'), '1000Base T', 1000, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 68)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (68, '2500/1000 MBps', 'FW_FTTH_GPON_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_PRO'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_GPON'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'), 'GPON G984', 1000, 1000)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 69)
BEGIN
    INSERT INTO FiberServiceProfiles (FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode, FiberServiceConnectionTypeId, UserVlan, MultiCos, IsActive, FiberServiceConnectionTypeVariantId, ExtraBandwidthAdditionalServiceTypeId, ProviderInterfaceCode, MaxDownloadMbps, MaxUploadMbps)
    VALUES (69, '2500/1000 MBps', 'FW_FTTH_VULA_TI_2500M', (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_PRO'), 'AB', (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_VULA_TI'), 100, '1', 1, NULL, (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'), '1000Base T', 1000, 1000)
END