USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetFiberCompleteAddressByBuildingId')
DROP PROCEDURE GetFiberCompleteAddressByBuildingId
GO

CREATE PROCEDURE [dbo].[GetFiberCompleteAddressByBuildingId]
	@BuildingId varchar(200)
AS
BEGIN
	
	select FiberCityAddresses.IstatCityId CityIstatCode,
		   FiberCityAddresses.EGONAddressId AddressId,FiberCityAddresses.AddressPlaceName, FiberCityAddresses.AddressName,  FiberCityAddresses.AddressPlaceName + ' ' + FiberCityAddresses.AddressName AddressCompleteName,
		   FiberCityAddressNumbers.AddressNumber,FiberCityAddressNumbers.POP
	  from FiberCityAddressNumbers
	  inner join FiberCityAddresses on FiberCityAddresses.EGONAddressId = FiberCityAddressNumbers.EGONAddressId	  
	 where BuildingId = @BuildingId	

END
GO


