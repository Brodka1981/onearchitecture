USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetADSLCompleteAddressByEGONAddressId')
DROP PROCEDURE GetADSLCompleteAddressByEGONAddressId
GO

CREATE PROCEDURE [dbo].[GetADSLCompleteAddressByEGONAddressId]
	@EGONAddressId bigint
AS
BEGIN
	
	select ADSLCityAddresses.IstatCityId CityIstatCode,
		   ADSLCityAddresses.EGONAddressId AddressId,ADSLCityAddresses.AddressPlaceName, ADSLCityAddresses.AddressName,  ADSLCityAddresses.AddressPlaceName + ' ' + ADSLCityAddresses.AddressName AddressCompleteName,
		   ADSLCityAddressNumbers.AddressNumber, ADSLCityAddressNumbers.BuildingId BuildingId
	  from ADSLCityAddressNumbers
	  inner join ADSLCityAddresses on ADSLCityAddresses.EGONAddressId = ADSLCityAddressNumbers.EGONAddressId	  
	 where ADSLCityAddressNumbers.EGONAddressNumberId = @EGONAddressId	

END
GO


