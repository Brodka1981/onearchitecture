USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberCompleteAddress_FW_FTTS')
	DROP PROCEDURE [dbo].[GetFiberCompleteAddress_FW_FTTS]
GO

CREATE PROCEDURE [dbo].[GetFiberCompleteAddress_FW_FTTS]
	@EgonAddressNumberId BIGINT
AS
BEGIN

	SELECT
		FCA.AddressCityName,
		FCA.AddressProvince,
		FCAN.DownloadBW,
		FCAN.UploadBW,
		FCAN.[Type]
	FROM FW_FTTS_CityAddressesNumbers FCAN
	JOIN FW_FTTS_CityAddresses FCA ON FCA.EGONAddressId = FCAN.EGONAddressId
	WHERE FCAN.EGONAddressNumberId = @EgonAddressNumberId

END