USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberCompleteAddress_FW_FTTCVULA')
	DROP PROCEDURE [dbo].[GetFiberCompleteAddress_FW_FTTCVULA]
GO

CREATE PROCEDURE [dbo].[GetFiberCompleteAddress_FW_FTTCVULA]
	@EgonAddressNumberId BIGINT
AS
BEGIN

	SELECT
		AddressCityName,
		AddressProvince,
		AddressPlaceName,
		AddressName,
		AddressNumber,
		DownloadBW,
		UploadBW,
		[Type]
	FROM FW_FTTCVULA_CityAddressesNumbers
	WHERE EGONAddressNumberId = @EgonAddressNumberId

END