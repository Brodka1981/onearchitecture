USE [ArubaDelivery]
GO


UPDATE FiberServiceKitParameters SET Kit = 'SFW_BG_011' WHERE Kit = 'PACPAL-TEST-KIT'

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitParameters WHERE Kit = 'SFW_BG_011')
BEGIN
    INSERT INTO FiberServiceKitParameters(Kit, PrimaryNasIdentifier, SecondaryNasIdentifier, UserPort, ProvisioningPort, IsPacPalEnabled)
    VALUES ('SFW_BG_011', 'IT3-DCA-MDAB-BNG-2', 'IT3-DCA-MDAY-BNG-2', '0/0/301', '301', 1)
END


UPDATE FiberServiceKitParameters
SET PrimaryNasIdentifier = 'IT3-DCA-MDAB-BNG-2',
    SecondaryNasIdentifier = 'IT3-DCA-MDAY-BNG-2',
    UserPort = '0/0/301',
    ProvisioningPort = '301'
WHERE Kit = 'SFW_BG_011'
