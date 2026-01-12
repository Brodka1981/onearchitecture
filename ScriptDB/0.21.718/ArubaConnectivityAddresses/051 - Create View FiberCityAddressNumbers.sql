use ArubaConnectivityAddresses
GO
DROP VIEW IF EXISTS FiberCityAddressNumbers
GO
CREATE VIEW FiberCityAddressNumbers  
AS  
SELECT EGONAddressId, EGONAddressNumberId, AddressNumber, BuildingId, BuildingStateId, POP, AreaId
FROM FiberCityAddressNumbers_1
UNION   
SELECT EGONAddressId, EGONAddressNumberId, AddressNumber, BuildingId, BuildingStateId, POP, AreaId
FROM FiberCityAddressNumbers_2
