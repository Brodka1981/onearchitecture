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
(
    @EgonAddressNumberId BIGINT
)
AS
BEGIN

    SELECT
        FCA.AddressCityName,
        FCA.AddressProvince,
        FCA.AddressPlaceName,
        FCA.AddressName,
        FCAN.AddressNumber,
        FCAN.[Type],
        CONVERT(DECIMAL(5,2), (SELECT MIN(DownloadMbps) FROM (VALUES (ISNULL(TRY_CAST(FCAN.DownloadBW AS DECIMAL(5,2)), FCT.MaxDownloadMbps)), (FCT.MaxDownloadMbps)) AS VALUE(DownloadMbps))) AS EstDownloadMbps,
        CONVERT(DECIMAL(5,2), (SELECT MIN(UploadMbps) FROM (VALUES (ISNULL(TRY_CAST(FCAN.UploadBW AS DECIMAL(5,2)), FCT.MaxUploadMbps)), (FCT.MaxUploadMbps)) AS VALUE(UploadMbps))) AS EstUploadMbps
    FROM FW_FTTS_CityAddressesNumbers FCAN
    JOIN FW_FTTS_CityAddresses FCA ON FCA.EGONAddressId = FCAN.EGONAddressId
    JOIN FW_FTTS_ConnectionTypes FCT ON FCT.Code = LTRIM(RTRIM(FCAN.[Type]))
    WHERE FCAN.EGONAddressNumberId = @EgonAddressNumberId

END
