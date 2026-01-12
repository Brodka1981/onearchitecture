USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetFiberCompleteAddressByEGONAddressId')
DROP PROCEDURE GetFiberCompleteAddressByEGONAddressId
GO

CREATE PROCEDURE [dbo].[GetFiberCompleteAddressByEGONAddressId]
	@EGONAddressId bigint
AS
BEGIN
	
	select FiberCityAddresses.IstatCityId CityIstatCode,
		   FiberCityAddresses.EGONAddressId AddressId,FiberCityAddresses.AddressPlaceName, FiberCityAddresses.AddressName,  FiberCityAddresses.AddressPlaceName + ' ' + FiberCityAddresses.AddressName AddressCompleteName,
		   FiberCityAddressNumbers.AddressNumber, FiberCityAddressNumbers.BuildingId BuildingId
	  from FiberCityAddressNumbers
	  inner join FiberCityAddresses on FiberCityAddresses.EGONAddressId = FiberCityAddressNumbers.EGONAddressId	  
	 where FiberCityAddressNumbers.EGONAddressNumberId = @EGONAddressId	

END
GO


