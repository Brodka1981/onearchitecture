USE ArubaDelivery
GO


-- FIBER_2024_PRO

-- OFProfile = 79M / RadiusProfile = OF_79M
IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 89)
BEGIN

    INSERT INTO FiberServiceProfiles (
        FiberServiceProfileId,
        OFProfile,
        RadiusProfile,
        FiberServiceTypeId,
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    )
    SELECT
        89,
        OFProfile,
        RadiusProfile,
        (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2024_PRO'),
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 50

END

-- OFProfile = 221M / RadiusProfile = OF_221M
IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 90)
BEGIN

    INSERT INTO FiberServiceProfiles (
        FiberServiceProfileId,
        OFProfile,
        RadiusProfile,
        FiberServiceTypeId,
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    )
    SELECT
        90,
        OFProfile,
        RadiusProfile,
        (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2024_PRO'),
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 51

END

-- OFProfile = 2500/1000 MBps / RadiusProfile = FW_FTTH_GPON_2500M
IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 91)
BEGIN

    INSERT INTO FiberServiceProfiles (
        FiberServiceProfileId,
        OFProfile,
        RadiusProfile,
        FiberServiceTypeId,
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    )
    SELECT
        91,
        OFProfile,
        RadiusProfile,
        (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2024_PRO'),
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 60

END

-- OFProfile = 2500/1000 MBps / RadiusProfile = FW_FTTH_VULA_TI_2500M
IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 92)
BEGIN

    INSERT INTO FiberServiceProfiles (
        FiberServiceProfileId,
        OFProfile,
        RadiusProfile,
        FiberServiceTypeId,
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    )
    SELECT
        92,
        OFProfile,
        RadiusProfile,
        (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2024_PRO'),
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 61

END

-- OFProfile = 701M / RadiusProfile = OF_701M
IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 93)
BEGIN

    INSERT INTO FiberServiceProfiles (
        FiberServiceProfileId,
        OFProfile,
        RadiusProfile,
        FiberServiceTypeId,
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    )
    SELECT
        93,
        OFProfile,
        RadiusProfile,
        (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2024_PRO'),
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 73

END

-- OFProfile = 407M / RadiusProfile = OF_407M
IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 94)
BEGIN

    INSERT INTO FiberServiceProfiles (
        FiberServiceProfileId,
        OFProfile,
        RadiusProfile,
        FiberServiceTypeId,
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    )
    SELECT
        94,
        OFProfile,
        RadiusProfile,
        (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2024_PRO'),
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 83

END

-- OFProfile = 410M / RadiusProfile = OF_410M
IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 95)
BEGIN

    INSERT INTO FiberServiceProfiles (
        FiberServiceProfileId,
        OFProfile,
        RadiusProfile,
        FiberServiceTypeId,
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    )
    SELECT
        95,
        OFProfile,
        RadiusProfile,
        (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_2024_PRO'),
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 87

END


-- FIBER_FTTC_2024_PRO

-- OFProfile = 100/30 MBps / RadiusProfile = FW_VDSL_100M
IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 96)
BEGIN

    INSERT INTO FiberServiceProfiles (
        FiberServiceProfileId,
        OFProfile,
        RadiusProfile,
        FiberServiceTypeId,
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    )
    SELECT
        96,
        OFProfile,
        RadiusProfile,
        (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC_2024_PRO'),
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 38

END

-- OFProfile = 200/30 MBps / RadiusProfile = FW_VDSL_200M
IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 97)
BEGIN

    INSERT INTO FiberServiceProfiles (
        FiberServiceProfileId,
        OFProfile,
        RadiusProfile,
        FiberServiceTypeId,
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    )
    SELECT
        97,
        OFProfile,
        RadiusProfile,
        (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC_2024_PRO'),
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 39

END

-- OFProfile = 100/20 MBps / RadiusProfile = FW_VDSL_VULA_TI_100M
IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 98)
BEGIN

    INSERT INTO FiberServiceProfiles (
        FiberServiceProfileId,
        OFProfile,
        RadiusProfile,
        FiberServiceTypeId,
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    )
    SELECT
        98,
        OFProfile,
        RadiusProfile,
        (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC_2024_PRO'),
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 40

END

-- OFProfile = 200/20 MBps / RadiusProfile = FW_VDSL_VULA_TI_200M
IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 99)
BEGIN

    INSERT INTO FiberServiceProfiles (
        FiberServiceProfileId,
        OFProfile,
        RadiusProfile,
        FiberServiceTypeId,
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    )
    SELECT
        99,
        OFProfile,
        RadiusProfile,
        (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_FTTC_2024_PRO'),
        AreaCode,
        FiberServiceConnectionTypeId,
        UserVlan,
        MultiCos,
        IsActive,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        MaxDownloadMbps,
        MaxUploadMbps
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 41

END