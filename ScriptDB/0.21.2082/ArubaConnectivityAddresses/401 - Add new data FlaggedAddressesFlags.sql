USE [ArubaConnectivityAddresses]
GO


IF NOT EXISTS (SELECT 1 FROM FlaggedAddressesFlags WHERE FlagId = 1)
BEGIN
    INSERT INTO FlaggedAddressesFlags(FlagId, Code, [Description])
    VALUES (1, 'ExplicitlyExcluded', 'Address excluded from the coverage by Aruba on a specific, explicit request')
END