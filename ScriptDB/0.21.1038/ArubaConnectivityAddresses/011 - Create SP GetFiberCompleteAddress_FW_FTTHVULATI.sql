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
		FCA.AddressCityName,
		FCA.AddressProvince,
		FCA.AddressPlaceName,
		FCA.AddressName,
		FCAN.AddressNumber
	FROM FW_FTTHVULATI_CityAddressesNumbers FCAN
	JOIN FW_FTTHVULATI_CityAddresses FCA ON FCA.EGONAddressId = FCAN.EGONAddressId	  
	WHERE FCAN.EGONAddressNumberId = @EgonAddressNumberId

END
GO