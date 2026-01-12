use ArubaConnectivityAddresses
GO
DROP VIEW IF EXISTS FiberCityAddresses
GO
CREATE VIEW FiberCityAddresses  
AS  
SELECT IstatCityId, EGONAddressId, AddressPlaceName, AddressName
FROM FiberCityAddresses_1
UNION   
SELECT IstatCityId, EGONAddressId, AddressPlaceName, AddressName  
FROM FiberCityAddresses_2
