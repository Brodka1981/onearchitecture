USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberCompleteAddress_FW_FTTHVULATI')
    DROP PROCEDURE [dbo].[GetFiberCompleteAddress_FW_FTTHVULATI]
GO

CREATE PROCEDURE [dbo].[GetFiberCompleteAddress_FW_FTTHVULATI]
	@EgonAddressNumberId BIGINT
AS
BEGIN

	SELECT 
		CityName AS AddressCityName,
		ProvinceCode AS AddressProvince,
		PlaceName AS AddressPlaceName,
		StreetName AS AddressName,
		HouseNumber AS AddressNumber
	FROM FW_FTTHVULATI_CityAddressesNumbers
	WHERE EgonNumberId = @EgonAddressNumberId

END