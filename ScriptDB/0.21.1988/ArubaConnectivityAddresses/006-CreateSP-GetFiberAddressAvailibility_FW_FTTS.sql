USE [ArubaConnectivityAddresses]
GO
/****** Object:  StoredProcedure [dbo].[GetFiberAddressAvailibility_FW_FTTHGPON]    Script Date: 05/08/2024 16:33:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[GetFiberAddressAvailibility_FW_FTTS]
(
	@EGONAddressId BIGINT,
	@EGONAddressNumberId BIGINT,
	@AddressNumber VARCHAR(50)
)
AS
BEGIN
	SELECT
		fcan.EGONAddressNumberId,
		fca.AddressPlaceName,
		fca.AddressName,
		fcan.AddressNumber,
		fcan.Type,
		CONVERT(DECIMAL(5,2), (SELECT MIN(DownloadMbps) FROM (VALUES (ISNULL(TRY_CAST(fcan.DownloadBW AS DECIMAL(5,2)), FCT.MaxDownloadMbps)), (FCT.MaxDownloadMbps)) AS VALUE(DownloadMbps))) AS EstDownloadMbps,
		CONVERT(DECIMAL(5,2), (SELECT MIN(UploadMbps) FROM (VALUES (ISNULL(TRY_CAST(fcan.UploadBW AS DECIMAL(5,2)), FCT.MaxUploadMbps)), (FCT.MaxUploadMbps)) AS VALUE(UploadMbps))) AS EstUploadMbps
	FROM FW_FTTS_CityAddressesNumbers fcan
	JOIN FW_FTTS_CityAddresses fca ON fca.EGONAddressId = fcan.EGONAddressId
	JOIN FW_FTTS_ConnectionTypes FCT ON FCT.Code = LTRIM(RTRIM(fcan.[Type]))
	WHERE fcan.EGONAddressNumberId = @EGONAddressNumberId	
union
	SELECT
		fcan.EGONAddressNumberId,
		fca.AddressPlaceName,
		fca.AddressName,
		fcan.AddressNumber,
		fcan.Type,
		CONVERT(DECIMAL(5,2), (SELECT MIN(DownloadMbps) FROM (VALUES (ISNULL(TRY_CAST(fcan.DownloadBW AS DECIMAL(5,2)), FCT.MaxDownloadMbps)), (FCT.MaxDownloadMbps)) AS VALUE(DownloadMbps))) AS EstDownloadMbps,
		CONVERT(DECIMAL(5,2), (SELECT MIN(UploadMbps) FROM (VALUES (ISNULL(TRY_CAST(fcan.UploadBW AS DECIMAL(5,2)), FCT.MaxUploadMbps)), (FCT.MaxUploadMbps)) AS VALUE(UploadMbps))) AS EstUploadMbps
	FROM FW_FTTS_CityAddressesNumbers  fcan
	JOIN FW_FTTS_CityAddresses fca ON fca.EGONAddressId = fcan.EGONAddressId
	JOIN FW_FTTS_ConnectionTypes FCT ON FCT.Code = LTRIM(RTRIM(fcan.[Type]))
	WHERE fcan.EGONAddressId = @EGONAddressId	 
		AND (fcan.AddressNumber = @AddressNumber OR @AddressNumber IS NULL)
END
