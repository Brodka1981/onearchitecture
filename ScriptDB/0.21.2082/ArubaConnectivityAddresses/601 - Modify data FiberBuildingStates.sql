USE [ArubaConnectivityAddresses]
GO


UPDATE FiberBuildingStates
SET [Description] = (SELECT [Description] FROM FiberBuildingStates WHERE BuildingStateId = 110 AND AreaId = 1),
    NumDaysSLA = 5
WHERE BuildingStateId = 110 AND AreaId = 3