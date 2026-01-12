USE [ArubaConnectivityAddresses]
GO


DECLARE @ExplicityExlucedEgonStreetId BIGINT = 38000830874  -- Blocked street for the fraud customer ANTONIO FATICATO

DELETE FROM FiberCityAddresses_1 WHERE EGONAddressId = @ExplicityExlucedEgonStreetId
DELETE FROM FiberCityAddressNumbers_1 WHERE EGONAddressId = @ExplicityExlucedEgonStreetId

DELETE FROM FiberCityAddresses_2 WHERE EGONAddressId = @ExplicityExlucedEgonStreetId
DELETE FROM FiberCityAddressNumbers_2 WHERE EGONAddressId = @ExplicityExlucedEgonStreetId

DELETE FROM FiberCityAddresses_3 WHERE EGONAddressId = @ExplicityExlucedEgonStreetId
DELETE FROM FiberCityAddressNumbers_3 WHERE EGONAddressId = @ExplicityExlucedEgonStreetId

DELETE FROM FW_FTTCVULA_CityAddressesNumbers WHERE EGONAddressId = @ExplicityExlucedEgonStreetId

DELETE FROM FW_FTTHGPON_CityAddresses WHERE EGONAddressId = @ExplicityExlucedEgonStreetId
DELETE FROM FW_FTTHGPON_CityAddressesNumbers WHERE EGONAddressId = @ExplicityExlucedEgonStreetId

DELETE FROM FW_FTTHVULATI_CityAddressesNumbers WHERE EgonStreetId = @ExplicityExlucedEgonStreetId

DELETE FROM FW_FTTS_CityAddresses WHERE EGONAddressId = @ExplicityExlucedEgonStreetId
DELETE FROM FW_FTTS_CityAddressesNumbers WHERE EGONAddressId = @ExplicityExlucedEgonStreetId