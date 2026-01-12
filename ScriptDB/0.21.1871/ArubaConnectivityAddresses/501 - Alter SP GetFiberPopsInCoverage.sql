USE ArubaConnectivityAddresses
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberPopsInCoverage')
    DROP PROCEDURE [dbo].[GetFiberPopsInCoverage]
GO

CREATE PROCEDURE [dbo].[GetFiberPopsInCoverage]
AS
BEGIN

    SELECT Pop FROM FiberCityAddressNumbers_1 FCAN JOIN FiberBuildingStates FBS ON FBS.BuildingStateId = FCAN.BuildingStateId AND FBS.AreaId = FCAN.AreaId WHERE FBS.NumDaysSLA IS NOT NULL
    UNION
    SELECT Pop FROM FiberCityAddressNumbers_2 FCAN JOIN FiberBuildingStates FBS ON FBS.BuildingStateId = FCAN.BuildingStateId AND FBS.AreaId = FCAN.AreaId WHERE FBS.NumDaysSLA IS NOT NULL
    UNION
    SELECT Pop FROM FiberCityAddressNumbers_3 FCAN JOIN FiberBuildingStates FBS ON FBS.BuildingStateId = FCAN.BuildingStateId AND FBS.AreaId = FCAN.AreaId WHERE FBS.NumDaysSLA IS NOT NULL

END