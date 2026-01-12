USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetADSLCompleteAddressByBuildingId')
DROP PROCEDURE GetADSLCompleteAddressByBuildingId
GO

CREATE PROCEDURE [dbo].[GetADSLCompleteAddressByBuildingId]
	@BuildingId varchar(200)
AS
BEGIN
	
	select ADSLCityAddresses.IstatCityId CityIstatCode,
		   ADSLCityAddresses.EGONAddressId AddressId,ADSLCityAddresses.AddressPlaceName, ADSLCityAddresses.AddressName,  ADSLCityAddresses.AddressPlaceName + ' ' + ADSLCityAddresses.AddressName AddressCompleteName,
		   ADSLCityAddressNumbers.AddressNumber
	  from ADSLCityAddressNumbers
	  inner join ADSLCityAddresses on ADSLCityAddresses.EGONAddressId = ADSLCityAddressNumbers.EGONAddressId	  
	 where BuildingId = @BuildingId	

END
GO


