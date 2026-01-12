USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberCompleteAddressByEGONAddressId')
	DROP PROCEDURE [dbo].[GetFiberCompleteAddressByEGONAddressId]
GO

CREATE PROCEDURE [dbo].[GetFiberCompleteAddressByEGONAddressId]
	@EGONAddressId BIGINT
AS
BEGIN
	
	SELECT FiberCityAddresses.IstatCityId CityIstatCode,
		   FiberCityAddresses.EGONAddressId AddressId,
		   FiberCityAddresses.AddressPlaceName,
		   FiberCityAddresses.AddressName,
		   FiberCityAddresses.AddressPlaceName + ' ' + FiberCityAddresses.AddressName AddressCompleteName,
		   FiberCityAddressNumbers.AddressNumber,
		   FiberCityAddressNumbers.BuildingId,
		   FiberCityAddressNumbers.BuildingStateId,
		   FiberBuildingStates.NumDaysSLA,
		   FiberBuildingStates.Description BuildingStateDescription,
		   FiberCityAddressNumbers.AreaId,
		   FiberAreas.Code AreaCode,
		   FiberCityAddressNumbers.POP
	FROM FiberCityAddressNumbers
	JOIN FiberCityAddresses ON FiberCityAddresses.EGONAddressId = FiberCityAddressNumbers.EGONAddressId	 
	LEFT JOIN FiberBuildingStates ON FiberBuildingStates.AreaId = FiberCityAddressNumbers.AreaId AND FiberBuildingStates.BuildingStateId = FiberCityAddressNumbers.BuildingStateId 
	LEFT JOIN FiberAreas ON FiberCityAddressNumbers.AreaId = FiberAreas.AreaId
	WHERE FiberCityAddressNumbers.EGONAddressNumberId = @EGONAddressId	

END