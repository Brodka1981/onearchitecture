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
(
	@EgonAddressNumberId BIGINT
)
AS
BEGIN

	SELECT
		FCAN.AddressCityName,
		FCAN.AddressProvince,
		FCAN.AddressPlaceName,
		FCAN.AddressName,
		FCAN.AddressNumber,
		FCAN.[Type],
		CONVERT(DECIMAL(5,2), (SELECT MIN(DownloadMbps) FROM (VALUES (ISNULL(TRY_CAST(FCAN.DownloadBW AS DECIMAL(5,2)), FCT.MaxDownloadMbps)), (FCT.MaxDownloadMbps)) AS VALUE(DownloadMbps))) AS EstDownloadMbps,
		CONVERT(DECIMAL(5,2), (SELECT MIN(UploadMbps) FROM (VALUES (ISNULL(TRY_CAST(FCAN.UploadBW AS DECIMAL(5,2)), FCT.MaxUploadMbps)), (FCT.MaxUploadMbps)) AS VALUE(UploadMbps))) AS EstUploadMbps
	FROM FW_FTTCVULA_CityAddressesNumbers FCAN
	JOIN FW_FTTCVULA_ConnectionTypes FCT ON FCT.Code = LTRIM(RTRIM(FCAN.[Type]))
	WHERE EGONAddressNumberId = @EgonAddressNumberId

END