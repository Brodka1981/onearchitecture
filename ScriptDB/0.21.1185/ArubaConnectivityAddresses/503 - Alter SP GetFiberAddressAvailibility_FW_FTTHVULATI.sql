USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberAddressAvailibility_FW_FTTHVULATI')
    DROP PROCEDURE [dbo].[GetFiberAddressAvailibility_FW_FTTHVULATI]
GO

CREATE PROCEDURE [dbo].[GetFiberAddressAvailibility_FW_FTTHVULATI]
(
	@EGONAddressId BIGINT,
	@EGONAddressNumberId BIGINT,
	@AddressNumber VARCHAR(50)
)
AS
BEGIN

	SELECT
		EgonNumberId AS EGONAddressNumberId,
		PlaceName AS AddressPlaceName,
		StreetName AS AddressName,
		HouseNumber AS AddressNumber
	FROM FW_FTTHVULATI_CityAddressesNumbers
	WHERE EgonNumberId = @EGONAddressNumberId
		OR (EgonStreetId = @EGONAddressId AND (@AddressNumber IS NULL OR HouseNumber = @AddressNumber))

END