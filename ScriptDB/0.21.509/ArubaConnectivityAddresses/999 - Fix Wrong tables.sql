use ArubaConnectivityAddresses

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME LIKE 'CityAddresses_Initial' )
BEGIN
	DROP TABLE CityAddresses_Initial
END

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME LIKE 'CityAddressNumbers_Initial' )
BEGIN
	DROP TABLE CityAddressNumbers_Initial	
END

IF EXISTS (SELECT * FROM sys.synonyms WHERE NAME = 'CityAddresses')
begin
	DROP SYNONYM CityAddresses
end

IF EXISTS (SELECT * FROM sys.synonyms WHERE NAME = 'CityAddressNumbers')
begin
	DROP SYNONYM CityAddressNumbers
end

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME LIKE 'Cities' )
BEGIN
	DROP TABLE Cities
END

IF EXISTS (SELECT 1 FROM sys.synonyms WHERE NAME = 'ADSLCityAddresses')
BEGIN
	DROP SYNONYM ADSLCityAddresses
END

IF EXISTS (SELECT 1 FROM sys.synonyms WHERE NAME = 'ADSLCityAddressNumbers')
BEGIN
	DROP SYNONYM ADSLCityAddressNumbers
END