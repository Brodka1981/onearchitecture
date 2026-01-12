USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberAddressAvailibility_FW_FTTHGPON')
    DROP PROCEDURE [dbo].[GetFiberAddressAvailibility_FW_FTTHGPON]
GO

CREATE PROCEDURE [dbo].[GetFiberAddressAvailibility_FW_FTTHGPON]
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
		fcan.AddressNumber
	FROM FW_FTTHGPON_CityAddressesNumbers fcan
	JOIN FW_FTTHGPON_CityAddresses fca ON fca.EGONAddressId = fcan.EGONAddressId
	WHERE fcan.EGONAddressNumberId = @EGONAddressNumberId	
union
	SELECT
		fcan.EGONAddressNumberId,
		fca.AddressPlaceName,
		fca.AddressName,
		fcan.AddressNumber
	FROM FW_FTTHGPON_CityAddressesNumbers  fcan
	JOIN FW_FTTHGPON_CityAddresses fca ON fca.EGONAddressId = fcan.EGONAddressId
	WHERE fcan.EGONAddressId = @EGONAddressId	 
		AND (fcan.AddressNumber = @AddressNumber OR @AddressNumber IS NULL)
END
GO