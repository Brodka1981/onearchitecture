USE [ArubaDelivery]
GO


UPDATE FiberServiceProfiles
SET MaxDownloadMbps = 1000,
    MaxUploadMbps = 500
WHERE RadiusProfile = 'OF_49M' AND MaxDownloadMbps IS NULL

UPDATE FiberServiceProfiles
SET MaxDownloadMbps = 1000,
    MaxUploadMbps = 300
WHERE RadiusProfile = 'OF_51M' AND MaxDownloadMbps IS NULL

UPDATE FiberServiceProfiles
SET MaxDownloadMbps = 1000,
    MaxUploadMbps = 500
WHERE RadiusProfile = 'OF_77M' AND MaxDownloadMbps IS NULL

UPDATE FiberServiceProfiles
SET MaxDownloadMbps = 2500,
    MaxUploadMbps = 500
WHERE RadiusProfile = 'OF_79M' AND MaxDownloadMbps IS NULL

UPDATE FiberServiceProfiles
SET MaxDownloadMbps = 1000,
    MaxUploadMbps = 300
WHERE RadiusProfile = 'OF_205M' AND MaxDownloadMbps IS NULL

UPDATE FiberServiceProfiles
SET MaxDownloadMbps = 1000,
    MaxUploadMbps = 500
WHERE RadiusProfile = 'OF_219M' AND MaxDownloadMbps IS NULL

UPDATE FiberServiceProfiles
SET MaxDownloadMbps = 2500,
    MaxUploadMbps = 500
WHERE RadiusProfile = 'OF_221M' AND MaxDownloadMbps IS NULL


UPDATE FiberServiceProfiles
SET OFProfile = '1000/300 MBps',
    ProviderInterfaceCode = '1000Base T',
    MaxDownloadMbps = 1000,
    MaxUploadMbps = 300
WHERE RadiusProfile = 'FW_FTTH_GPON_1000M' AND MaxDownloadMbps IS NULL

UPDATE FiberServiceProfiles
SET OFProfile = '1000/300 MBps',
    ProviderInterfaceCode = '1000Base T',
    MaxDownloadMbps = 1000,
    MaxUploadMbps = 300
WHERE RadiusProfile = 'FW_FTTH_VULA_TI_1000M' AND MaxDownloadMbps IS NULL

UPDATE FiberServiceProfiles
SET OFProfile = '100/30 MBps',
    ProviderInterfaceCode = '1 cp (G993.2)',
    MaxDownloadMbps = 100,
    MaxUploadMbps = 30
WHERE RadiusProfile = 'FW_VDSL_100M' AND MaxDownloadMbps IS NULL

UPDATE FiberServiceProfiles
SET OFProfile = '200/30 MBps',
    ProviderInterfaceCode = '1 cp (G993.2)',
    MaxDownloadMbps = 200,
    MaxUploadMbps = 30
WHERE RadiusProfile = 'FW_VDSL_200M' AND MaxDownloadMbps IS NULL

UPDATE FiberServiceProfiles
SET OFProfile = '100/20 MBps',
    ProviderInterfaceCode = '1 cp (G993.2)',
    MaxDownloadMbps = 100,
    MaxUploadMbps = 20
WHERE RadiusProfile = 'FW_VDSL_VULA_TI_100M' AND MaxDownloadMbps IS NULL

UPDATE FiberServiceProfiles
SET OFProfile = '200/20 MBps',
    ProviderInterfaceCode = '1 cp (G993.2)',
    MaxDownloadMbps = 200,
    MaxUploadMbps = 20
WHERE RadiusProfile = 'FW_VDSL_VULA_TI_200M' AND MaxDownloadMbps IS NULL