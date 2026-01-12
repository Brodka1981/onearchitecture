USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberAddressAvailibility_OF_FTTH')
    DROP PROCEDURE [dbo].[GetFiberAddressAvailibility_OF_FTTH]
GO

CREATE PROCEDURE [dbo].[GetFiberAddressAvailibility_OF_FTTH]
	@EGONAddressId BIGINT,
    @EGONAddressNumberId BIGINT,
    @AddressNumber varchar(50)
AS
BEGIN
	
	SELECT
		fcan.EGONAddressNumberId,
		fca.AddressPlaceName,
		fca.AddressName,
		fcan.AddressNumber,
		fcan.BuildingId,
		fcan.BuildingStateId,
		fbs.[Description] AS BuildingStateDescription,
		fbs.NumDaysSLA,
		FiberAreas.Code AS AreaCode,
		fcan.POP
	FROM FiberCityAddressNumbers fcan
	JOIN FiberCityAddresses fca ON fca.EGONAddressId = fcan.EGONAddressId	 
	LEFT JOIN FiberBuildingStates fbs ON fbs.AreaId = fcan.AreaId AND fbs.BuildingStateId = fcan.BuildingStateId 
	LEFT JOIN FiberAreas ON fcan.AreaId = FiberAreas.AreaId
	WHERE fcan.EGONAddressNumberId = @EGONAddressNumberId	

union
	SELECT
		fcan.EGONAddressNumberId,
		fca.AddressPlaceName,
		fca.AddressName,
		fcan.AddressNumber,
		fcan.BuildingId,
		fcan.BuildingStateId,
		fbs.[Description] AS BuildingStateDescription,
		fbs.NumDaysSLA,
		FiberAreas.Code AS AreaCode,
		fcan.POP
	FROM FiberCityAddressNumbers  fcan
	JOIN FiberCityAddresses  fca ON fca.EGONAddressId = fcan.EGONAddressId	 
	LEFT JOIN FiberBuildingStates fbs ON fbs.AreaId = fcan.AreaId AND fbs.BuildingStateId = fcan.BuildingStateId 
	LEFT JOIN FiberAreas ON fcan.AreaId = FiberAreas.AreaId
	WHERE fcan.EGONAddressId = @EGONAddressId	 
		AND (fcan.AddressNumber = @AddressNumber OR @AddressNumber IS NULL)
END