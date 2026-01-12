USE ArubaConnectivityAddresses
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.views WHERE [name] = 'FiberCityAddresses')
    DROP VIEW [dbo].[FiberCityAddresses]
GO

CREATE VIEW [dbo].[FiberCityAddresses]
AS

SELECT IstatCityId, EGONAddressId, AddressPlaceName, AddressName
FROM FiberCityAddresses_1
UNION
SELECT IstatCityId, EGONAddressId, AddressPlaceName, AddressName
FROM FiberCityAddresses_2
UNION
SELECT IstatCityId, EGONAddressId, AddressPlaceName, AddressName
FROM FiberCityAddresses_3