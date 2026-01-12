USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAddressesSearches') AND [name] = 'PianetaFibraCovered')
BEGIN
    ALTER TABLE FiberServiceAddressesSearches ADD PianetaFibraCovered BIT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAddressesSearches') AND [name] = 'PianetaFibraRedirected')
BEGIN
    ALTER TABLE FiberServiceAddressesSearches ADD PianetaFibraRedirected BIT NULL
END