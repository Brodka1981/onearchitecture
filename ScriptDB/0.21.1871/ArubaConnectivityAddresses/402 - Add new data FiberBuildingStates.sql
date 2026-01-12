USE ArubaConnectivityAddresses
GO


-- FiberAreaCode = CD

DECLARE @CDAreaId INT = (SELECT AreaId FROM FiberAreas WHERE Code = 'CD')

IF NOT EXISTS (SELECT 1 FROM FiberBuildingStates WHERE AreaId = @CDAreaId AND BuildingStateId = 80)
BEGIN
    INSERT INTO FiberBuildingStates (AreaId, BuildingStateId, [Description], NumDaysSLA)
    VALUES (@CDAreaId, 80, 'La linea non è vendibile', NULL)
END

IF NOT EXISTS (SELECT 1 FROM FiberBuildingStates WHERE AreaId = @CDAreaId AND BuildingStateId = 205)
BEGIN
    INSERT INTO FiberBuildingStates (AreaId, BuildingStateId, [Description], NumDaysSLA)
    VALUES (@CDAreaId, 205, 'FWA - La linea non è vendibile', NULL)
END


-- FiberAreaCode = I1G

DECLARE @I1GAreaId INT = (SELECT AreaId FROM FiberAreas WHERE Code = 'I1G')

IF NOT EXISTS (SELECT 1 FROM FiberBuildingStates WHERE AreaId = @I1GAreaId AND BuildingStateId = 101)
BEGIN
    INSERT INTO FiberBuildingStates (AreaId, BuildingStateId, [Description], NumDaysSLA)
    VALUES (@I1GAreaId, 101, 'FTTH - La linea non è vendibile la verifica copertura da esito negativo', NULL)
END

IF NOT EXISTS (SELECT 1 FROM FiberBuildingStates WHERE AreaId = @I1GAreaId AND BuildingStateId = 102)
BEGIN
    INSERT INTO FiberBuildingStates (AreaId, BuildingStateId, [Description], NumDaysSLA)
    VALUES (@I1GAreaId, 102, 'FTTH - La linea è vendibile, si garantisce l''attivazione in 10 gg', 10)
END

IF NOT EXISTS (SELECT 1 FROM FiberBuildingStates WHERE AreaId = @I1GAreaId AND BuildingStateId = 104)
BEGIN
    INSERT INTO FiberBuildingStates (AreaId, BuildingStateId, [Description], NumDaysSLA)
    VALUES (@I1GAreaId, 104, 'FTTH - La linea è vendibile, si garantisce l''attivazione in 10 gg', 10)
END

IF NOT EXISTS (SELECT 1 FROM FiberBuildingStates WHERE AreaId = @I1GAreaId AND BuildingStateId = 105)
BEGIN
    INSERT INTO FiberBuildingStates (AreaId, BuildingStateId, [Description], NumDaysSLA)
    VALUES (@I1GAreaId, 105, 'FTTH - La linea è vendibile, si garantisce l''attivazione in 10 gg', 10)
END

IF NOT EXISTS (SELECT 1 FROM FiberBuildingStates WHERE AreaId = @I1GAreaId AND BuildingStateId = 106)
BEGIN
    INSERT INTO FiberBuildingStates (AreaId, BuildingStateId, [Description], NumDaysSLA)
    VALUES (@I1GAreaId, 106, 'FTTH - La linea non è vendibile la verifica copertura da esito negativo', NULL)
END

IF NOT EXISTS (SELECT 1 FROM FiberBuildingStates WHERE AreaId = @I1GAreaId AND BuildingStateId = 110)
BEGIN
    INSERT INTO FiberBuildingStates (AreaId, BuildingStateId, [Description], NumDaysSLA)
    VALUES (@I1GAreaId, 110, 'FTTH - La linea non è vendibile la verifica copertura da esito negativo', NULL)
END

IF NOT EXISTS (SELECT 1 FROM FiberBuildingStates WHERE AreaId = @I1GAreaId AND BuildingStateId = 202)
BEGIN
    INSERT INTO FiberBuildingStates (AreaId, BuildingStateId, [Description], NumDaysSLA)
    VALUES (@I1GAreaId, 202, 'FWA - La linea non è vendibile', NULL)
END