USE ArubaDelivery
GO


-- OFProfile = 401M

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 75)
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
        75,
        '401M',
        'OF_401M',
        FiberServiceTypeId,
        'I1G',
        FiberServiceConnectionTypeId,
        UserVlan,
        '0;5',
        1,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        1000,
        300
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 6
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 76)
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
        76,
        '401M',
        'OF_401M',
        FiberServiceTypeId,
        'I1G',
        FiberServiceConnectionTypeId,
        UserVlan,
        '0;5',
        1,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        1000,
        300
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 8
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 77)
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
        77,
        '401M',
        'OF_401M',
        FiberServiceTypeId,
        'I1G',
        FiberServiceConnectionTypeId,
        UserVlan,
        '0;5',
        1,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        1000,
        300
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 14
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 78)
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
        78,
        '401M',
        'OF_401M',
        FiberServiceTypeId,
        'I1G',
        FiberServiceConnectionTypeId,
        UserVlan,
        '0;5',
        1,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        1000,
        300
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 18
END


-- OFProfile = 407M

DECLARE @ExtraBandwidthAdditionalServiceTypeId INT = (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000')

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 79)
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
        79,
        '407M',
        'OF_407M',
        FiberServiceTypeId,
        'I1G',
        FiberServiceConnectionTypeId,
        UserVlan,
        '0;5',
        1,
        FiberServiceConnectionTypeVariantId,
        @ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        2500,
        1000
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 42
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 80)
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
        80,
        '407M',
        'OF_407M',
        FiberServiceTypeId,
        'I1G',
        FiberServiceConnectionTypeId,
        UserVlan,
        '0;5',
        1,
        FiberServiceConnectionTypeVariantId,
        @ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        2500,
        1000
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 43
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 81)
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
        81,
        '407M',
        'OF_407M',
        FiberServiceTypeId,
        'I1G',
        FiberServiceConnectionTypeId,
        UserVlan,
        '0;5',
        1,
        FiberServiceConnectionTypeVariantId,
        @ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        2500,
        1000
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 44
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 82)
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
        82,
        '407M',
        'OF_407M',
        FiberServiceTypeId,
        'I1G',
        FiberServiceConnectionTypeId,
        UserVlan,
        '0;5',
        1,
        FiberServiceConnectionTypeVariantId,
        @ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        2500,
        1000
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 45
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 83)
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
        83,
        '407M',
        'OF_407M',
        FiberServiceTypeId,
        'I1G',
        FiberServiceConnectionTypeId,
        UserVlan,
        '0;5',
        1,
        FiberServiceConnectionTypeVariantId,
        @ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        2500,
        1000
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 50
END


-- OFProfile = 410M

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 84)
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
        84,
        '410M',
        'OF_410M',
        FiberServiceTypeId,
        'I1G',
        FiberServiceConnectionTypeId,
        UserVlan,
        '0;5',
        1,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        10000,
        2500
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 70
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 85)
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
        85,
        '410M',
        'OF_410M',
        FiberServiceTypeId,
        'I1G',
        FiberServiceConnectionTypeId,
        UserVlan,
        '0;5',
        1,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        10000,
        2500
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 71
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 86)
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
        86,
        '410M',
        'OF_410M',
        FiberServiceTypeId,
        'I1G',
        FiberServiceConnectionTypeId,
        UserVlan,
        '0;5',
        1,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        10000,
        2500
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 72
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 87)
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
        87,
        '410M',
        'OF_410M',
        FiberServiceTypeId,
        'I1G',
        FiberServiceConnectionTypeId,
        UserVlan,
        '0;5',
        1,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        10000,
        2500
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 73
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 88)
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
        88,
        '410M',
        'OF_410M',
        FiberServiceTypeId,
        'I1G',
        FiberServiceConnectionTypeId,
        UserVlan,
        '0;5',
        1,
        FiberServiceConnectionTypeVariantId,
        ExtraBandwidthAdditionalServiceTypeId,
        ProviderInterfaceCode,
        10000,
        2500
    FROM FiberServiceProfiles
    WHERE FiberServiceProfileId = 74
END