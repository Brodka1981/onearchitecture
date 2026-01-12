USE [ArubaConnectivityAddresses]
GO


DECLARE @ExplicitlyExcludedFlagId INT = (SELECT FlagId FROM FlaggedAddressesFlags WHERE Code = 'ExplicitlyExcluded')

IF NOT EXISTS (SELECT 1 FROM FlaggedAddresses WHERE FlagId = @ExplicitlyExcludedFlagId AND EgonStreetId = 38000830874)
BEGIN
    INSERT INTO FlaggedAddresses(FlagId, Reason, EgonStreetId, EgonAddressId)
    VALUES (@ExplicitlyExcludedFlagId, 'Blocked street for the fraud customer ANTONIO FATICATO', 38000830874, NULL)
END