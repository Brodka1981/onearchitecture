USE [ArubaConnectivityAddresses]
GO

--FW_FTTS_CityAddresses
DECLARE @FW_FTTS_CityAddressesTable NVARCHAR(50)
SET @FW_FTTS_CityAddressesTable = (SELECT base_object_name FROM SYS.SYNONYMS WHERE NAME = N'FW_FTTS_CityAddresses')

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'AddressPlaceName'
          AND Object_ID = Object_ID(N''+ @FW_FTTS_CityAddressesTable +''))
BEGIN
   exec ('ALTER TABLE ' + @FW_FTTS_CityAddressesTable + ' ADD AddressPlaceName NVARCHAR(50)')
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'AddressName'
          AND Object_ID = Object_ID(N''+@FW_FTTS_CityAddressesTable+''))
BEGIN
   exec ('ALTER TABLE ' + @FW_FTTS_CityAddressesTable + ' ADD AddressName NVARCHAR(50)')
END

--FW_FTTS_CityAddressesNumbers
DECLARE @FW_FTTS_CityAddressesNumbersTable NVARCHAR(50)
SET @FW_FTTS_CityAddressesNumbersTable = (SELECT base_object_name FROM SYS.SYNONYMS WHERE NAME = N'FW_FTTS_CityAddressesNumbers')

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'AddressNumber'
          AND Object_ID = Object_ID(N''+@FW_FTTS_CityAddressesNumbersTable+''))
BEGIN
   exec ('ALTER TABLE ' + @FW_FTTS_CityAddressesNumbersTable + ' ADD AddressNumber NVARCHAR(50)')
END

--FW_FTTCVULA_CityAddressesNumbers
DECLARE @FW_FTTCVULA_CityAddressesNumbersTable NVARCHAR(50)
SET @FW_FTTCVULA_CityAddressesNumbersTable = (SELECT base_object_name FROM SYS.SYNONYMS WHERE NAME = N'FW_FTTCVULA_CityAddressesNumbers')

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'EGONAddressId'
          AND Object_ID = Object_ID(N''+@FW_FTTCVULA_CityAddressesNumbersTable+''))
BEGIN
   exec ('ALTER TABLE ' + @FW_FTTCVULA_CityAddressesNumbersTable + ' ADD EGONAddressId NVARCHAR(50)')
END