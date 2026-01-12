USE ArubaConnectivityAddresses
GO


-- FiberAreaCode = AB

DECLARE @ABAreaId INT = (SELECT AreaId FROM FiberAreas WHERE Code = 'AB')

UPDATE FiberBuildingStates
SET BuildingStateId = 101
WHERE AreaId = @ABAreaId AND BuildingStateId = 103

UPDATE FiberBuildingStates
SET BuildingStateId = 80
WHERE AreaId = @ABAreaId AND BuildingStateId = 108

UPDATE FiberBuildingStates
SET BuildingStateId = 99
WHERE AreaId = @ABAreaId AND BuildingStateId = 109