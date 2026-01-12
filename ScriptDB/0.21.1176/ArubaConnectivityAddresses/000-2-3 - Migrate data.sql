USE [ArubaConnectivityAddresses]
GO

-- FiberCityAddressNumbers

UPDATE FiberCityAddressNumbers_1
SET EGONAddressNumberId = NULL
WHERE EGONAddressNumberId = 0

UPDATE FiberCityAddressNumbers_2
SET EGONAddressNumberId = NULL
WHERE EGONAddressNumberId = 0