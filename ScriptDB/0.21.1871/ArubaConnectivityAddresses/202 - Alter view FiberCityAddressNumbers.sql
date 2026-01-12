USE ArubaConnectivityAddresses
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.views WHERE [name] = 'FiberCityAddressNumbers')
    DROP VIEW [dbo].[FiberCityAddressNumbers]
GO

CREATE VIEW [dbo].[FiberCityAddressNumbers]
AS

SELECT EGONAddressId, EGONAddressNumberId, AddressNumber, BuildingId, BuildingStateId, POP, AreaId
FROM FiberCityAddressNumbers_1
UNION
SELECT EGONAddressId, EGONAddressNumberId, AddressNumber, BuildingId, BuildingStateId, POP, AreaId
FROM FiberCityAddressNumbers_2
UNION
SELECT EGONAddressId, EGONAddressNumberId, AddressNumber, BuildingId, BuildingStateId, POP, AreaId
FROM FiberCityAddressNumbers_3