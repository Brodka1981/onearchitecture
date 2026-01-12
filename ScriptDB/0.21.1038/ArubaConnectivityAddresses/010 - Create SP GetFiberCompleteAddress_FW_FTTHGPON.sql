USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberCompleteAddress_FW_FTTHGPON')
    DROP PROCEDURE [dbo].[GetFiberCompleteAddress_FW_FTTHGPON]
GO

CREATE PROCEDURE [dbo].[GetFiberCompleteAddress_FW_FTTHGPON]
	@EgonAddressNumberId BIGINT
AS
BEGIN

	SELECT 
		FCA.AddressCityName,
		FCA.AddressProvince,
		FCA.AddressPlaceName,
		FCA.AddressName,
		FCAN.AddressNumber
	FROM FW_FTTHGPON_CityAddressesNumbers FCAN
	JOIN FW_FTTHGPON_CityAddresses FCA ON FCA.EGONAddressId = FCAN.EGONAddressId	  
	WHERE FCAN.EGONAddressNumberId = @EgonAddressNumberId

END
GO